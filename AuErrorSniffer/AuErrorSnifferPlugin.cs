using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AuErrorSniffer;

[BepInAutoPlugin("atonynothing.auerrorsniff", "Among Us Error Sniffer")]
public sealed partial class AuErrorSnifferPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);
    public static AuErrorSnifferPlugin Instance;

    public AuErrorSnifferPlugin()
    {
        Instance = this;
    }
    public override void Load()
    {
        Harmony.PatchAll();
    }
}
