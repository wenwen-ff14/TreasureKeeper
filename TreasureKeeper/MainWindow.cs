using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using TreasureKeeper.Ui;

namespace TreasureKeeper;

internal sealed class MainWindow : Window
{
    private readonly Plugin plugin;
    private readonly TreasureView view = new();
    private readonly TreasureActions actions;
    private Kit.ThemeScope? theme;

    public MainWindow(Plugin plugin) : base("寶物庫整理助手###TreasureKeeper")
    {
        this.plugin = plugin;
        Size = new Vector2(1120, 860);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(860, 680), MaximumSize = new Vector2(2200, 1800) };
        actions = new(plugin.SetArmed, plugin.SetSelected, plugin.SetHighQuality, plugin.SearchItems, plugin.AddCustom,
            plugin.OpenMaps, plugin.Discovery.SetEnabled, plugin.SetDiscoveryDefault);
    }

    public override void OnClose() => plugin.ReleaseSearchIndex();
    public override void PreDraw() => theme = Kit.PushTheme();
    public override void PostDraw() { theme?.Dispose(); theme = null; }

    public override void Draw() => view.Draw(new(plugin.Catalog, plugin.SelectedItems, plugin.Slots,
        Plugin.Client.TerritoryType, plugin.Armed, plugin.Status, plugin.Config.IncludeHighQuality, plugin.HistorySnapshot,
        new(plugin.Config.AutoDiscoverLoot, plugin.Discovery.Status, plugin.Config.DiscoveredByVault,
            plugin.Config.DiscardNewByVault), Plugin.Version), actions);
}
