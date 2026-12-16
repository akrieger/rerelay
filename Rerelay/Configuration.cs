using Dalamud.Configuration;
using System;
using System.Collections.Generic;

namespace Rerelay;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;
    public uint RelayHistorySize { get; set; } = 8;
    public string DefaultMessageFormat = "{type} {dc} {world} {flag}";
    public Dictionary<string, string> DefaultDCMessageFormats = new Dictionary<string, string>();
    public Dictionary<string, string> DefaultWorldMessageFormats = new Dictionary<string, string>();
    public Dictionary<string, List<string>> CustomWorldRegexes { get; set; } = new Dictionary<string, List<string>>();

    // The below exists just to make saving less cumbersome
    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
