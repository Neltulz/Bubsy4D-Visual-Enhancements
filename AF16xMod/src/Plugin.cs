using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace BubsyAF16x;

[BepInPlugin("local.bubsy4d.af16x", "Bubsy 4D AF16x", "1.0.0")]
[BepInProcess("Bubsy 4D.exe")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource ModLog = null!;
    internal static int Level;
    internal static float Interval;

    public override void Load()
    {
        var enabled = Config.Bind("Filtering", "Enabled", true,
            "Enable forced anisotropic filtering. Restart the game after changing settings.");
        Level = Config.Bind("Filtering", "Anisotropy", 16,
            new ConfigDescription("Forced minimum and global maximum anisotropy. 16 = 16x.",
                new AcceptableValueRange<int>(1, 16))).Value;
        Interval = Config.Bind("Filtering", "ReapplyIntervalSeconds", 1f,
            new ConfigDescription("Reapply global limits at this interval, including while paused. Quality changes are checked every frame.",
                new AcceptableValueRange<float>(0.1f, 60f))).Value;
        if (!enabled.Value)
        {
            Log.LogInfo("AF16x disabled by configuration.");
            return;
        }
        ModLog = Log;
        AddComponent<FilteringController>();
        Log.LogInfo($"AF16x loaded; requesting {Level}x AF on the Unity main thread.");
    }
}

// BepInEx registers this component and attaches it to its persistent manager object.
public sealed class FilteringController : MonoBehaviour
{
    private double nextApply;
    private bool applied;
    private bool failed;
    private int resetReports;

    public FilteringController(IntPtr pointer) : base(pointer) { }

    public void LateUpdate()
    {
        if (failed) return;
        try
        {
            bool reset = QualitySettings.anisotropicFiltering != AnisotropicFiltering.ForceEnable;
            double now = Time.realtimeSinceStartupAsDouble;
            if (applied && !reset && now < nextApply) return;

            Texture.SetGlobalAnisotropicFilteringLimits(Plugin.Level, Plugin.Level);
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            if (QualitySettings.anisotropicFiltering != AnisotropicFiltering.ForceEnable)
                throw new InvalidOperationException("Unity did not retain ForceEnable.");

            if (!applied)
                Plugin.ModLog.LogInfo($"Applied {Plugin.Level}x AF: QualitySettings={QualitySettings.anisotropicFiltering}; global limits=({Plugin.Level}, {Plugin.Level}). Unity {Application.unityVersion}; GPU={SystemInfo.graphicsDeviceName}; renderer={SystemInfo.graphicsDeviceType}. Limits have no public readback API; custom shader samplers may bypass these settings.");
            else if (reset && resetReports++ < 5)
                Plugin.ModLog.LogInfo("Game changed anisotropic filtering; restored ForceEnable and configured limits.");

            applied = true;
            nextApply = now + Plugin.Interval;
        }
        catch (Exception error)
        {
            failed = true;
            Plugin.ModLog.LogError($"AF16x stopped after a Unity API failure: {error}");
        }
    }
}
