using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.UI;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Rerelay.Windows;

internal class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;
    private Region currentRegion;

    internal ConfigWindow(Plugin plugin) : base("Re-Relay config###rereconfig")
    {
        configuration = plugin.Configuration;
        SetCurrentRegion(Regions.NA);
    }

    [MemberNotNull(nameof(currentRegion))]
    internal void SetCurrentRegion(Region r)
    {
        currentRegion = r;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
    }

    public override void Draw()
    {
        if (ImGui.CollapsingHeader("Customize Message Text"))
        {
            if (ImGui.InputText("Default message format##defaultmessagefmt", ref configuration.DefaultMessageFormat))
            {
                configuration.Save();
            }
            if (ImGui.CollapsingHeader("Advanced"))
            {

            }
        }
    }
}
