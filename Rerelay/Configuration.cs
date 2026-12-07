using Dalamud.Configuration;
using System;

namespace Rerelay;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public bool ShouldCaptureMessages { get; set; } = true;
    public uint RelayHistorySize { get; set; } = 5;

    // The below exists just to make saving less cumbersome
    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
