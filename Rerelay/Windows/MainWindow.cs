using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Interface.ImGuiSeStringRenderer;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.UI;
using Lumina.Excel.Sheets;
using Lumina.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using static FFXIVClientStructs.FFXIV.Client.Game.CurrencyManager;

namespace Rerelay.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;
    private bool isEditing = false;
    private HuntRelay? selectedRelay;
    private HuntRelay.RelayType selectedRelayType;

    public MainWindow(Plugin plugin)
        : base("Re-Relay", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(200, 200),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;
    }

    public void Dispose() { }

    private static float TypeColumnWidth = 35;
    private static float DCColumnWidth = 75;
    private static float WorldColumnWidth = 100;
    private static float TimeColumnWidth = 65;
    public override void Draw()
    {
        /*
        using (var relayTable = ImRaii.Table("RelayTable", 4))
        {
            HuntRelay? renderRelay = selectedRelay;
            if (selectedRelay == null)
            {
                renderRelay = plugin.relayHistory.messageHistory.FirstOrNull();
            }
            string? selectedType = renderRelay?.type == HuntRelay.RelayType.S ? "S" : renderRelay?.type == HuntRelay.RelayType.Train ? "Train" : "Fate";
            ImGui.Combo("##selectedType", ref selectedType, )
        }
        */
        bool useLatest = selectedRelay == null;
        if (ImGui.Checkbox("Use latest relay", ref useLatest))
        {
            if (useLatest)
            {
                selectedRelay = null;
                isEditing = true;
            }
        }

        IReadOnlyCollection<HuntRelay> history = plugin.relayHistory.messageHistory;

        if (ImGui.CollapsingHeader("Relay History"))
        {
            if (ImGui.BeginChild("##historychild"))
            {
                uint histSize = plugin.Configuration.RelayHistorySize;
                if (ImGui.Button("Clear history"))
                {
                    plugin.relayHistory.Prune(0);
                }
                ImGui.SameLine();
                ImGui.Text("History size");
                ImGui.SameLine();
                ImGui.SetNextItemWidth(ImGui.CalcTextSize("100").X);
                if (ImGui.InputUInt("##historysize", ref histSize, flags: ImGuiInputTextFlags.AlwaysOverwrite | ImGuiInputTextFlags.EnterReturnsTrue))
                {
                    plugin.Configuration.RelayHistorySize = histSize;
                    if (histSize != 0)
                    {
                        plugin.relayHistory.Prune(histSize);
                    }
                    plugin.Configuration.Save();
                }

                using (var historyTable = ImRaii.Table("MessageHistoryTable", 5, flags: ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.ScrollY | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersOuter | ImGuiTableFlags.BordersV))
                {
                    ImGui.TableSetupColumn("Type", initWidthOrWeight: TypeColumnWidth * ImGuiHelpers.GlobalScale);
                    ImGui.TableSetupColumn("DC", initWidthOrWeight: DCColumnWidth * ImGuiHelpers.GlobalScale);
                    ImGui.TableSetupColumn("World", initWidthOrWeight: WorldColumnWidth * ImGuiHelpers.GlobalScale);
                    ImGui.TableSetupColumn("Time", initWidthOrWeight: TimeColumnWidth * ImGuiHelpers.GlobalScale);
                    ImGui.TableSetupColumn("Original", flags: ImGuiTableColumnFlags.WidthStretch);
                    ImGui.TableHeadersRow();
                    int idx = 0;
                    foreach (HuntRelay relay in history)
                    {
                        ImGui.TableNextRow();
                        ImGui.TableNextColumn();
                        bool isSelected = relay == selectedRelay;
                        ImGui.PushID(idx);
                        if (ImGui.Selectable("##selectedRelay", ref isSelected, ImGuiSelectableFlags.AllowItemOverlap | ImGuiSelectableFlags.SpanAllColumns))
                        {
                            selectedRelay = relay;
                        }
                        ImGui.SameLine(0.0f, 0.0f);
                        ImGui.Text(relay.type == HuntRelay.RelayType.S ? "S" : relay.type == HuntRelay.RelayType.Train ? "Train" : "Fate");
                        ImGui.TableNextColumn();
                        ImGui.Text(relay.dc);
                        ImGui.TableNextColumn();
                        ImGui.Text(relay.world);
                        ImGui.TableNextColumn();
                        ImGui.Text(relay.when);
                        ImGui.TableNextColumn();
                        SeStringDrawParams drawParams = new SeStringDrawParams();
                        drawParams.WrapWidth = 9999.0f;
                        ImGuiHelpers.SeStringWrapped(relay.original.EncodeWithNullTerminator(), style: drawParams);
                        ImGui.PopID();
                        ++idx;
                    }
                }
                ImGui.EndChild();
            }
        }
    }
}
