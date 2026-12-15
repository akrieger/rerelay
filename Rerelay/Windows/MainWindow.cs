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
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using static FFXIVClientStructs.FFXIV.Client.Game.CurrencyManager;

namespace Rerelay.Windows;

public class MainWindow : Window, IDisposable
{
    private struct DropdownState
    {
        internal int type = 0;
        internal int dc = 0;
        internal string world = "";

        public DropdownState() { }
    }

    private readonly Plugin plugin;
    private bool isEditing = false;
    private HuntRelay? selectedRelay;

    private List<string> typeStrings = new List<string> { "S", "Train", "Fate" };
    private List<string> dcs;
    private List<string> worlds;

    private DropdownState dropdown;
    private string messageFormat = "{type} {dc} {world} {flag}";

    public MainWindow(Plugin plugin)
        : base("Re-Relay", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(200, 200),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;
        SetCurrentRegion(Constants.NAWorldRegexes);
    }

    [MemberNotNull(nameof(dcs))]
    [MemberNotNull(nameof(worlds))]
    public void SetCurrentRegion(Dictionary<string, List<(string, List<Regex>)>> region)
    {
        dropdown.type = 0;
        dropdown.dc = 0;
        dropdown.world = "";
        dcs = region.Keys.ToList();
        var worldsByDc = region.Select(kvp => kvp.Value.Select(tp => tp.Item1)).ToList();
        worlds = new List<string>();
        worlds.AddRange(worldsByDc[0]);
        foreach (var worldsInDc in worldsByDc.GetRange(1, worldsByDc.Count - 1))
        {
            worlds.Add("----------------");
            worlds.AddRange(worldsInDc);
        }
    }

    public void Dispose() { }

    private static float TypeColumnWidth = 60;
    private static float DCColumnWidth = 80;
    private static float WorldColumnWidth = 125;
    private static float TimeColumnWidth = 80;

    public override void Draw()
    {
        using (var historyTable = ImRaii.Table("MessageHistoryTable", 5, flags: ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders))
        {
            ImGui.TableSetupColumn("##dropdownType", initWidthOrWeight: TypeColumnWidth * ImGuiHelpers.GlobalScale);
            ImGui.TableSetupColumn("##dropdownDC", initWidthOrWeight: DCColumnWidth * ImGuiHelpers.GlobalScale);
            ImGui.TableSetupColumn("##dropdownWorld", initWidthOrWeight: WorldColumnWidth * ImGuiHelpers.GlobalScale);
            ImGui.TableSetupColumn("##dropdownSendButton", initWidthOrWeight: TimeColumnWidth * ImGuiHelpers.GlobalScale);
            ImGui.TableSetupColumn("##dropdownFormat", flags: ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableNextRow();
            ImGui.TableNextColumn();

            if (!isEditing)
            {
                HuntRelay? renderRelay = selectedRelay;
                if (renderRelay == null)
                {
                    renderRelay = plugin.relayHistory.messageHistory.FirstOrNull();
                }
                if (renderRelay is HuntRelay hr)
                {
                    dropdown.type = (int)hr.type;
                    dropdown.dc = dcs.IndexOf(hr.dc);
                    dropdown.world = hr.world;
                }
            }

            ImGui.SetNextItemWidth(-1);
            if (ImGui.Combo("##selectedType", ref dropdown.type, typeStrings))
            {
                selectedRelay = null;
                isEditing = true;
            }
            ImGui.TableNextColumn();

            ImGui.SetNextItemWidth(-1);
            if (ImGui.Combo("##selectedDC", ref dropdown.dc, dcs))
            {
                selectedRelay = null;
                isEditing = true;
            }
            ImGui.TableNextColumn();

            ImGui.SetNextItemWidth(-1);
            if (ImGui.BeginCombo("##selectedWorld", dropdown.world))
            {
                bool first = true;
                foreach (var dcWorlds in Constants.NAWorldRegexes)
                {
                    if (!first)
                    {
                        ImGui.Separator();
                    }
                    foreach (var world in dcWorlds.Value.Select(tp => tp.Item1))
                    {
                        bool selected = world == dropdown.world;
                        if (ImGui.Selectable(world, selected))
                        {
                            dropdown.world = world;
                            selectedRelay = null;
                            isEditing = true;
                        }
                        if (selected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }
                    }

                    first = false;
                }
                ImGui.EndCombo();
            }
            ImGui.TableNextColumn();

            if (ImGui.Button("Send it!"))
            {
                //Plugin.Log.Information()
            }
            ImGui.TableNextColumn();

            ImGui.InputText("##messageFormat", ref messageFormat);
            ImGui.TableNextColumn();
        }

        bool useLatest = selectedRelay == null && !isEditing;
        if (ImGui.Checkbox("Use latest relay", ref useLatest))
        {
            isEditing = !useLatest;
            if (useLatest)
            {
                selectedRelay = null;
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
                ImGui.SetNextItemWidth(ImGui.CalcTextSize("100").X * ImGuiHelpers.GlobalScale);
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
                            dropdown.type = (int)relay.type;
                            dropdown.dc = dcs.IndexOf(relay.dc);
                            dropdown.world = relay.world;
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
