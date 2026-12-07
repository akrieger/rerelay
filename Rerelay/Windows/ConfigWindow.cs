using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

namespace Rerelay.Windows;

public class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public ConfigWindow(Plugin plugin) : base("Re-Relay config###rereconfig")
    {
        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
    }

    public override void Draw()
    {
        // Can't ref a property, so use a local copy
        var configCapture = configuration.ShouldCaptureMessages;
        if (ImGui.Checkbox("Monitor for relays", ref configCapture))
        {
            configuration.ShouldCaptureMessages = configCapture;
            // Can save immediately on change if you don't want to provide a "Save and Close" button
            configuration.Save();
        }

        var configHistory = configuration.RelayHistorySize;

        using (ImRaii.Table("###rereconfig", 2, flags: ImGuiTableFlags.SizingFixedSame | ImGuiTableFlags.NoHostExtendX))
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted("Relay history size");
            ImGui.TableNextColumn();
            ImGui.InputUInt("", ref configHistory);
        }

        if (configHistory != configuration.RelayHistorySize)
        {
            configuration.RelayHistorySize = configHistory;
            configuration.Save();
        }
    }
}
