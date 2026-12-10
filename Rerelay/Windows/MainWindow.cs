using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using static FFXIVClientStructs.FFXIV.Client.Game.CurrencyManager;

namespace Rerelay.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;

    // We give this window a hidden ID using ##.
    // The user will see "My Amazing Window" as window title,
    // but for ImGui the ID is "My Amazing Window##With a hidden ID"
    public MainWindow(Plugin plugin)
        : base("My Amazing Window##With a hidden ID", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(200, 200),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;
    }

    public void Dispose() { }

    private int currentItem = -1;
    private int renderedItems = 0;
    private HuntRelay? selectedRelay;
    public override void Draw()
    {
        bool useLatest = currentItem == -1;
        if (ImGui.Checkbox("Use latest relay", ref useLatest))
        {
            currentItem = useLatest ? -1 : -2;
        }

        ImGui.SameLine();

        IReadOnlyCollection<HuntRelay> history = plugin.relayHistory.messageHistory;

        if (ImGui.Button("Clear history"))
        {
            plugin.relayHistory.Clear();
        }

        using (var historyTable = ImRaii.Table("MessageHistoryTable", 5, flags: ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.ScrollY | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersOuter | ImGuiTableFlags.BordersV))
        {
            ImGui.TableSetupColumn("Type", initWidthOrWeight: 100);
            ImGui.TableSetupColumn("DC", initWidthOrWeight: 100);
            ImGui.TableSetupColumn("World", initWidthOrWeight: 200);
            ImGui.TableSetupColumn("Time");
            ImGui.TableSetupColumn("Original", flags: ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableHeadersRow();
            int idx = 0;
            if (history.Count != renderedItems && currentItem >= 0)
            {
                // More messages came in, shift the selected row appropriately.
                currentItem += history.Count - renderedItems;
                renderedItems = history.Count;
            }
            foreach (HuntRelay relay in history)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                bool isSelected = currentItem == idx;
                ImGui.PushID(idx);
                if (ImGui.Selectable("##selectedRelay", ref isSelected, ImGuiSelectableFlags.AllowItemOverlap | ImGuiSelectableFlags.SpanAllColumns))
                {
                    currentItem = idx;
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
                ImGuiHelpers.SeStringWrapped(relay.original.EncodeWithNullTerminator());
                ImGui.PopID();
                ++idx;
            }
        }

        ImGui.Spacing();
    }
}
