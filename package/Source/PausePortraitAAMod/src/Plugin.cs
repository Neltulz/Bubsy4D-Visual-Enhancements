using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Fabraz;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace BubsyPausePortraitAA;

[BepInPlugin("local.bubsy4d.pauseportraitaa", "Bubsy Pause Portrait AA", "1.0.0")]
[BepInProcess("Bubsy 4D.exe")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;
    internal static ConfigFile Settings;
    internal static ConfigEntry<bool> Enabled;
    internal static ConfigEntry<int> Scale, DumpRequest;
    internal static ConfigEntry<string> TextureName;
    public override void Load()
    {
        Logger = Log;
        Settings = Config;
        Enabled = Config.Bind("General", "Enabled", true, "Enable diagnostics and selected overrides. Settings reload during play.");
        Scale = Config.Bind("Quality", "ResolutionMultiplier", 3,
            new ConfigDescription("Multiplier for the explicitly selected texture; blank target changes no textures.", new AcceptableValueRange<int>(1, 3)));
        TextureName = Config.Bind("Targets", "RenderTextureName", "UI Bubsy", "Exact portrait texture name. Blank means no texture override.");
        DumpRequest = Config.Bind("Diagnostics", "DumpRequest", 0, "Increase to print another camera/texture snapshot without restarting.");
        AddComponent<Controller>();
        Log.LogInfo("Portrait supersampling ready. Camera AA, post-processing, and alpha-output settings are left to the game. Config reloads every second.");
    }
}

public sealed class Controller : MonoBehaviour
{
    private double nextScan;
    private int lastDump = -1;
    private bool wasPaused;
    private double menuDumpAt = double.MaxValue;
    private readonly Dictionary<int, (RenderTexture Texture, int Width, int Height, FilterMode Filter)> originals = new();
    private string selection = "";
    public Controller(IntPtr pointer) : base(pointer) { }
    public static string PathOf(Transform item)
    {
        string path = item.name;
        for (var parent = item.parent; parent; parent = parent.parent) path = parent.name + "/" + path;
        return path;
    }
    private static string TextureInfo(Texture texture)
    {
        if (!texture) return "none";
        var rt = texture.TryCast<RenderTexture>();
        return $"{texture.name} ({texture.width}x{texture.height}, filter={texture.filterMode}" +
            (rt ? $", samples={rt.antiAliasing}, format={rt.graphicsFormat}" : "") + ")";
    }
    public void LateUpdate()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        if (now < nextScan) return;
        nextScan = now + 1;
        try
        {
            Plugin.Settings.Reload();
            bool paused = Resources.FindObjectsOfTypeAll<Fabraz.UI.Atari.PauseMenu>().Any(p => p && p.gameObject.activeInHierarchy);
            if (paused && !wasPaused) menuDumpAt = now + 2;
            wasPaused = paused;
            if (lastDump != Plugin.DumpRequest.Value || now >= menuDumpAt)
            {
                lastDump = Plugin.DumpRequest.Value;
                menuDumpAt = double.MaxValue;
                Dump(paused);
            }
            string newSelection = $"{Plugin.Enabled.Value}|{Plugin.TextureName.Value}|{Plugin.Scale.Value}";
            if (newSelection != selection) { Restore(); selection = newSelection; }
            if (!Plugin.Enabled.Value) return;
            if (!string.IsNullOrWhiteSpace(Plugin.TextureName.Value))
                foreach (var rt in Resources.FindObjectsOfTypeAll<RenderTexture>())
                {
                    if (!rt || rt.name != Plugin.TextureName.Value || originals.ContainsKey(rt.GetInstanceID())) continue;
                    int id = rt.GetInstanceID(), w = rt.width, h = rt.height;
                    if (w < 16 || h < 16) continue;
                    originals[id] = (rt, w, h, rt.filterMode);
                    float multiplier = Math.Min(Plugin.Scale.Value, Math.Min(SystemInfo.maxTextureSize, 8192f) / Math.Max(w, h));
                    rt.Release();
                    rt.width = Math.Max(w, (int)(w * multiplier));
                    rt.height = Math.Max(h, (int)(h * multiplier));
                    if (!rt.Create()) { Restore(); throw new InvalidOperationException("Texture allocation failed; restored original settings."); }
                    rt.filterMode = FilterMode.Bilinear;
                    Plugin.Logger.LogInfo($"Selected texture resized: {TextureInfo(rt)}; original={w}x{h}.");
                }
        }
        catch (Exception e) { Plugin.Logger.LogError($"Portrait update: {e.Message}"); }
    }
    private void Restore()
    {
        foreach (var entry in originals.Values)
            if (entry.Texture)
            {
                entry.Texture.Release(); entry.Texture.width = entry.Width; entry.Texture.height = entry.Height;
                entry.Texture.filterMode = entry.Filter; entry.Texture.Create();
            }
        originals.Clear();
    }
    private static void Dump(bool paused)
    {
        Plugin.Logger.LogInfo($"PORTRAIT SNAPSHOT: pauseMenuActive={paused}, timeScale={Time.timeScale}.");
        foreach (var camera in Resources.FindObjectsOfTypeAll<Camera>())
        {
            if (!camera || !camera.gameObject.activeInHierarchy) continue;
            var data = camera.GetComponent<UniversalAdditionalCameraData>();
            Plugin.Logger.LogInfo($"CAMERA {PathOf(camera.transform)}: enabled={camera.enabled}, depth={camera.depth}, size={camera.pixelWidth}x{camera.pixelHeight}, mask=0x{camera.cullingMask:X}, MSAA={camera.allowMSAA}, target={TextureInfo(camera.targetTexture)}; URP={(data ? $"type={data.renderType}, AA={data.antialiasing}, post={data.renderPostProcessing}" : "none")}.");
        }
        foreach (var canvas in Resources.FindObjectsOfTypeAll<Canvas>())
            if (canvas && canvas.isRootCanvas && canvas.gameObject.activeInHierarchy)
                Plugin.Logger.LogInfo($"CANVAS {PathOf(canvas.transform)}: mode={canvas.renderMode}, camera={(canvas.worldCamera ? PathOf(canvas.worldCamera.transform) : "none")}.");
        foreach (var raw in Resources.FindObjectsOfTypeAll<RawImage>())
            if (raw && raw.isActiveAndEnabled)
                Plugin.Logger.LogInfo($"RAWIMAGE {PathOf(raw.transform)}: texture={TextureInfo(raw.texture)}.");
        foreach (var item in Resources.FindObjectsOfTypeAll<RenderFeatureToTextureController>())
            if (item)
                Plugin.Logger.LogInfo($"RTCONTROLLER {PathOf(item.transform)}: active={item.gameObject.activeInHierarchy}, started={item.startHasRun}, texture={TextureInfo(item.renderTexture)}.");
    }
}
