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
    public string CustomSString = "S";
    public string CustomTrainString = "Train";
    public string CustomFateString = "Fate";

    public Dictionary<string, List<string>> CustomTypeStringRegexes = new Dictionary<string, List<string>>();

    public Dictionary<string, string> CustomDCStrings = new Dictionary<string, string>();
    public Dictionary<string, string> CustomWorldStrings = new Dictionary<string, string>();

    public HashSet<string> EnabledChats = new HashSet<string>();
    public Dictionary<string, string> CustomChatFormats = new Dictionary<string, string>();
    public Dictionary<string, string> CustomDCMessageFormats = new Dictionary<string, string>();
    public Dictionary<string, string> CustomWorldMessageFormats = new Dictionary<string, string>();
    public Dictionary<string, List<string>> CustomWorldRegexes = new Dictionary<string, List<string>>();

    // The below exists just to make saving less cumbersome
    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
