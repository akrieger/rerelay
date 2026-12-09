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
    private readonly string goatImagePath;
    private readonly Plugin plugin;

    // We give this window a hidden ID using ##.
    // The user will see "My Amazing Window" as window title,
    // but for ImGui the ID is "My Amazing Window##With a hidden ID"
    public MainWindow(Plugin plugin, string goatImagePath)
        : base("My Amazing Window##With a hidden ID", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.goatImagePath = goatImagePath;
        this.plugin = plugin;
    }

    public void Dispose() { }

    private int currentItem = -1;
    private int renderedItems = 0;
    public override void Draw()
    {
        bool useLatest = currentItem == -1;
        if (ImGui.Checkbox("Use latest relay", ref useLatest))
        {
            currentItem = -1;
        }

        ImGui.SameLine();

        IReadOnlyCollection<HuntRelay> history = plugin.relayHistory.messageHistory;

        if (ImGui.Button("Clear history"))
        {
            plugin.relayHistory.Clear();
        }

        using (var historyTable = ImRaii.Table("MessageHistoryTable", 6, flags: ImGuiTableFlags.ScrollY | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersOuter | ImGuiTableFlags.BordersV, outerSize: new Vector2(0.0f, 200.0f)))
        {
            ImGui.TableSetupColumn("");
            ImGui.TableSetupColumn("S/Train");
            ImGui.TableSetupColumn("DC");
            ImGui.TableSetupColumn("World");
            ImGui.TableSetupColumn("Location");
            ImGui.TableSetupColumn("Original");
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
                if (ImGui.Selectable("##selectedRelay", ref isSelected, ImGuiSelectableFlags.SpanAllColumns))
                {
                    currentItem = idx;
                }
                ImGui.TableNextColumn();
                ImGui.Text(relay.type == HuntRelay.RelayType.S ? "S" : "Train");
                ImGui.TableNextColumn();
                ImGui.Text(relay.dc);
                ImGui.TableNextColumn();
                ImGui.Text(relay.world);
                ImGui.TableNextColumn();
                ImGuiHelpers.SeStringWrapped(SeString.CreateMapLink(relay.flag.TerritoryType.RowId, relay.flag.Map.RowId, relay.flag.XCoord, relay.flag.YCoord).EncodeWithNullTerminator());
                ImGui.TableNextColumn();
                ImGuiHelpers.SeStringWrapped(relay.original.EncodeWithNullTerminator());
                ImGui.PopID();
                ++idx;
            }
        }

        ImGui.Spacing();
    }
}
