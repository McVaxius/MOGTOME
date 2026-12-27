using Dalamud.Interface.ManagedFontAtlas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AethertekUI;
using AethertekUI.Dalamud;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Interface;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Interface.ImGuiFileDialog;
using MOGTOME.Localization;
using MOGTOME.Models;
using MOGTOME.Services;
using MOGTOME.Windows;

namespace MOGTOME.UiDesign;

internal sealed class MogtomeAppearance : IDisposable
{
    private readonly System.Collections.Generic.Dictionary<Dalamud.Interface.Windowing.IWindow, AethertekUI.MaterialWindowOpacity> windowOpacities = new();
    private readonly AethertekUI.MaterialWindowOpacity fontStatusOpacity = new();
    private readonly System.Collections.Generic.Dictionary<Window, MaterialAppearanceTitleBar> titleBars = new();
    private readonly Plugin plugin;
    private MaterialTextHost shapedText = null!;
    private readonly FileDialogManager imagePicker = new();
    private bool backgroundImagePickerOpen;
    private MaterialGlassRenderer? backgroundGlass;
    private bool backgroundWasBlurred;
    internal bool BackgroundRequested { get; private set; }
    private static readonly string[] NativeLanguages = ["English", "Français", "Deutsch", "日本語", "Español", "Italiano", "Русский", "한국어", "简体中文", "Tiếng Việt", "Português (Brasil)", "Bahasa Indonesia", "Polski", "Türkçe", "हिन्दी"];
    private MogtomeFonts? fonts;
    private MaterialTheme? theme;
    private readonly MaterialWindowFold fontStatusFold = new();
    private readonly MaterialWindowDecorations fontStatusDecorations = new();
    private string appliedLanguage = "";
    private (bool Main, bool Compact, bool Blunderville, bool Shop) loadedFontViews;
    private uint appliedAccent;
    private Vector3 accentDraft;
    private MaterialColorSettings colorDraft = new();
    private Configuration? draftOwner;
    private MaterialColorSettings? appliedSavedColors;
    private MaterialColorSettings? appliedColors;
    private string[] required = [];
    private int checkedGeneration = -1;
    private int checkedHindiGeneration = -1;
    private bool hindiAvailable;
    private bool fontIssueLogged;
    private MaterialUiSoundPlayer? uiSoundPlayer;
    private readonly Dictionary<Window, TitleBarButton> soundTitleButtons = new();
    internal MogtomeAppearance(Plugin plugin)
    {
        this.plugin = plugin;
        Plugin.PluginInterface.UiBuilder.ResizeBuffers += ReleaseResources;
    }
    internal const string OriginalIconResource = "MOGTOME.images.icon.png";
    // The host owns this shared texture and keeps it alive through render submission.
    internal IDalamudTextureWrap OriginalIcon => Plugin.TextureProvider.GetFromManifestResource(typeof(Plugin).Assembly, OriginalIconResource).GetWrapOrEmpty();
    internal IDalamudTextureWrap KeyboundIcon => Plugin.TextureProvider.GetFromManifestResource(typeof(Plugin).Assembly, "MOGTOME.images.keybound-icon.png").GetWrapOrEmpty();
    internal IDalamudTextureWrap BlundervilleIcon => Plugin.TextureProvider.GetFromManifestResource(typeof(Plugin).Assembly, "MOGTOME.images.blunderville-icon.png").GetWrapOrEmpty();
    internal static void DrawHeaderArt(Vector2 origin, Vector2 size)
    {
        var icon = Plugin.TextureProvider.GetFromManifestResource(typeof(Plugin).Assembly, OriginalIconResource).GetWrapOrEmpty();
        MaterialCanvas.DrawImage(ImGui.GetWindowDrawList(), icon.Handle, icon.Size, origin, origin + size);
    }
    internal IDisposable Font(MogtomeFontRole role) => fonts!.Push(role);
    internal void DrawShopStorageNotice()
    {
        var config = plugin.Configuration;
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        try
        {
            if (config.ShopStorageNoticeHidden)
            {
                UiLayout.SameLineIfFits(UiLayout.IconButtonWidth(string.Empty));
                if (UiLayout.IconButton("###ShopStorageNoticeInfo", MaterialIcon.Info))
                {
                    config.ShopStorageNoticeHidden = false;
                    plugin.ConfigManager.SaveCurrentAccount();
                }
                if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                    UiLayout.SetTooltip(Ui.T("Shop_ShowStorageNotice"));
                return;
            }
            if (!ImGui.BeginTable("ShopStorageNotice", 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.NoSavedSettings)) return;
            try
            {
                ImGui.TableSetupColumn("###Notice", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("###Hide", ImGuiTableColumnFlags.WidthFixed,
                    MaterialText.Measure(Ui.T("Shop_HideStorageNotice")).X + ImGui.GetStyle().FramePadding.X * 2);
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                UiLayout.Wrapped(Ui.T("Shop_StorageNotice"));
                ImGui.TableSetColumnIndex(1);
                if (UiLayout.Button(Ui.L("Shop_HideStorageNotice")))
                {
                    config.ShopStorageNoticeHidden = true;
                    plugin.ConfigManager.SaveCurrentAccount();
                }
            }
            finally { ImGui.EndTable(); }
        }
        finally { ImGui.EndDisabled(); }
    }
    internal void PaintWindowTitle(string name) => UiLayout.PaintWindowTitle(name,shapedText.Renderer);
    internal void PaintWindowTitleWithButtons(Window owner) => UiLayout.PaintWindowTitleWithButtons(owner,shapedText.Renderer);
    internal void PaintBrandTitle(Window owner)
        => PaintBrandTitleWithStatus(owner, plugin.Configuration.UiShowTitlebarStatus ? TitlebarStatus(owner) : null);

    private unsafe void PaintBrandTitleWithStatus(Window owner, MaterialTitlebarStatus? status)
    {
        if (!plugin.Configuration.UiStylingEnabled) return;
        var window = ImGuiP.FindWindowByName(owner.WindowName);
        if (window.Handle == null) return;
        var count = owner.TitleBarButtons.Count(button => !owner.IsClickthrough || button.AvailableClickthrough);
        if (owner.AllowPinning || owner.AllowClickthrough || owner.AllowBackgroundBlur) count++;
        var extraRight = count * (ImGuiP.CalcFontSize(window) + ImGui.GetStyle().ItemInnerSpacing.X);
        var icon = owner is KeyboundBrawlerWindow ? KeyboundIcon : owner is BlundervilleWindow ? BlundervilleIcon : OriginalIcon;
        using var font = Font(MogtomeFontRole.Body);
        var title = owner.WindowName.Split("##", 2)[0];
        var separator = title.IndexOf(" | ", StringComparison.Ordinal);
        var retainedTitle = separator >= 0 ? title[(separator + 3)..] : string.Empty;
        if (status is not null && owner is KeyboundBrawlerWindow && separator >= 0)
            title = title[..separator];
        // KBB's live status wins space before the left name. Its native caption
        // can use a different font from the body font borrowed for this repaint.
        var nativeCaptionFont = owner is KeyboundBrawlerWindow keybound ? keybound.NativeCaptionFont : default;
        var fitStatus = status;
        title = UiLayout.FitWindowTitle(window, title, retainedTitle, fitStatus, shapedText.Renderer, extraRight, owner.ShowCloseButton);
        if (status is { } summary)
            MaterialWindowHeader.PaintTitleWithStatus(window, title, icon.Handle, icon.Size,
                summary, nativeCaptionFont, extraRight, owner.ShowCloseButton);
        else MaterialWindowHeader.PaintTitle(window, title, icon.Handle, icon.Size, nativeCaptionFont, extraRight, owner.ShowCloseButton);
    }

    private MaterialTitlebarStatus TitlebarStatus(Window owner)
    {
        var config = plugin.Configuration;
        var fields = new System.Collections.Generic.List<string>();
        string state, detail;
        bool active, blocked = false;
        if (owner is MoogleShopWindow || owner is not (BlundervilleWindow or KeyboundBrawlerWindow) && plugin.MoogleShop.IsRunning)
        {
            var shop = plugin.MoogleShop;
            active = shop.IsRunning;
            blocked = !active && shop.Status.Key is not ("BV_Idle" or "BV_ShopDone" or "BV_Stopped");
            state = Ui.T(active ? "Ui_TitlebarBuying" : blocked ? "Ui_TitlebarBlocked"
                : shop.Status.Key == "BV_Stopped" ? "Main_Stopped" : "BV_Idle");
            detail = shop.Status.Render();
            var targets = config.MoogleShop.PurchaseTargets;
            var stocks = plugin.XaDatabase.ReadStocks(targets.Keys);
            var counts = targets.Keys.ToDictionary(id => id,
                id => plugin.XaDatabase.TryCount(id, stocks.GetValueOrDefault(id), out var count) ? (int?)count : null);
            var offers = shop.SelectedCatalog.GroupBy(offer => offer.ItemId).Where(group => group.Count() == 1)
                .ToDictionary(group => group.Key, group => group.Single());
            var costs = MoogleShopMath.TotalCosts(targets, offers, id => counts.GetValueOrDefault(id), out var known);
            detail += "\n" + Ui.T("Ui_TitlebarItemsLeft", counts.Values.Any(count => !count.HasValue) ? "—"
                : targets.Sum(target => Math.Max(0L, (long)target.Value - counts.GetValueOrDefault(target.Key).GetValueOrDefault())).ToString(Ui.Culture));
            foreach (var id in shop.SelectedCatalog.SelectMany(offer => offer.Costs).Select(cost => cost.ItemId)
                .Concat(shop.TomestoneBalances.Select(balance => balance.ItemId)).Distinct())
            {
                var owned = shop.TomestoneBalances.FirstOrDefault(balance => balance.ItemId == id);
                if (owned != null)
                {
                    if (costs.TryGetValue(id, out var cost))
                        detail += "\n" + Ui.T("Tomes_TitleBalanceCost", Ui.Item(id), Quantity(owned.Total), Quantity(owned.Carried),
                            known ? cost.ToString(Ui.Culture) : "—");
                    detail += "\n" + TomestoneBreakdown(owned);
                }
                else
                {
                    var balanceKnown = BlundervilleGameAdapter.TryBagInventory(id, out var balance, out _);
                    detail += "\n" + Ui.T("Shop_Balance", Ui.Item(id), balanceKnown ? balance.ToString(Ui.Culture) : "—",
                        known ? costs.GetValueOrDefault(id).ToString(Ui.Culture) : "—");
                }
            }
        }
        else if (owner is BlundervilleWindow)
        {
            var service = plugin.Blunderville;
            var settings = config.Blunderville;
            active = service.IsRunning;
            blocked = !active && service.Status.Key is not ("BV_Idle" or "BV_FarmDone" or "BV_ShopDone" or "BV_Stopped");
            state = Ui.T(active ? service.IsShopping ? "Ui_TitlebarBuying" : "Ui_TitlebarFarming"
                : blocked ? "Ui_TitlebarBlocked" : service.Status.Key == "BV_Stopped" ? "Main_Stopped" : "BV_Idle");
            detail = service.Status.Render();
            var walletKnown = BlundervilleGameAdapter.TryWallet(out var wallet);
            fields.Add(settings.WalletTargetEnabled
                ? $"MGF {(walletKnown ? wallet.ToString(Ui.Culture) : "—")}/{settings.WalletTarget.ToString(Ui.Culture)}"
                : $"MGF {(walletKnown ? wallet.ToString(Ui.Culture) : "—")}");
            if (settings.RunLimitEnabled)
                fields.Add(Ui.T("Ui_TitlebarRuns", service.SessionCycles, settings.RunLimit, Math.Max(0, settings.RunLimit - service.SessionCycles)));
            else
                fields.Add(Ui.T("BV_Runs") + ": " + service.SessionCycles.ToString(Ui.Culture));
            var stocks = plugin.XaDatabase.ReadStocks(settings.PurchaseTargets.Keys);
            var counts = settings.PurchaseTargets.Keys.ToDictionary(id => id,
                id => plugin.XaDatabase.TryCount(id, stocks.GetValueOrDefault(id), out var count) ? (int?)count : null);
            var offers = service.Catalog.GroupBy(offer => offer.ItemId).Where(group => group.Count() == 1)
                .ToDictionary(group => group.Key, group => group.Single());
            var cost = BlundervilleProgress.TotalMgf(settings.PurchaseTargets, offers, id => counts.GetValueOrDefault(id), out var known);
            fields.Add(Ui.T("Ui_TitlebarItemsLeft", counts.Values.Any(count => !count.HasValue) ? "—"
                : settings.PurchaseTargets.Sum(target => Math.Max(0L, (long)target.Value - counts.GetValueOrDefault(target.Key).GetValueOrDefault())).ToString(Ui.Culture)));
            fields.Add(Ui.T("Ui_TitlebarCost", known ? cost.ToString(Ui.Culture) : "—"));
        }
        else if (owner is KeyboundBrawlerWindow)
        {
            var shop = plugin.KeyboundShop;
            active = shop.IsRunning || plugin.IsKeyboundShopActionQueued || plugin.KeyboundLoop.IsActive || plugin.KeyboundBrawler.IsRunning || plugin.IsKeyboundStartQueued;
            blocked = !active && shop.Status.Key is not ("BV_Idle" or "BV_ShopDone" or "BV_Stopped");
            state = Ui.T(plugin.KeyboundLoop.IsActive || plugin.KeyboundBrawler.IsRunning || plugin.IsKeyboundStartQueued ? "Main_Running" : active ? "Ui_TitlebarBuying" : blocked ? "Ui_TitlebarBlocked"
                : shop.Status.Key == "BV_Stopped" ? "Main_Stopped" : "BV_Idle");
            detail = plugin.KeyboundLoop.IsActive ? plugin.KeyboundLoop.Status.Render() : plugin.KeyboundBrawler.IsRunning ? plugin.KeyboundBrawler.Status.Render() : shop.Status.Render();
            fields.Add(((KeyboundBrawlerWindow)owner).TitleStatus);
        }
        else
        {
            var engine = plugin.Engine;
            active = engine?.IsRunning == true;
            state = engine == null ? Ui.T("Main_StateInitializing") : Ui.EnumLabel(engine.CurrentState);
            detail = engine?.Status.Render() ?? Ui.T("Main_StatusWaitingForAccountAndEngineInitialization");
            foreach (var balance in plugin.MoogleShop.TomestoneBalances)
                detail += "\n" + TomestoneBreakdown(balance);
            if (config.TomestoneTargetEnabled)
                detail += "\n" + Ui.T("Config_TomestoneTarget") + ": " + Ui.T("Tomes_Target", Quantity(plugin.MoogleShop.TomestoneBalances
                    .FirstOrDefault(balance => balance.ItemId == plugin.MoogleShop.CurrentTomestoneId)?.Total),
                    Math.Max(1, config.TomestoneTarget));
            detail = Ui.T("Main_CounterPraeDailyPraetoriumLimit", plugin.State.DutyCounter, config.PraetoriumThreshold, config.MaxRuns)
                + "\n" + Ui.T("Main_DailyDecuHeading") + ": " + plugin.State.DecumanaCounter.ToString(Ui.Culture) + "\n" + detail;
        }
        var color = blocked ? MaterialTheme.Current.Colors.Error
            : active ? MaterialTheme.Current.Colors.Primary : MaterialTheme.Current.Colors.OnSurfaceVariant;
        if (owner is not (BlundervilleWindow or KeyboundBrawlerWindow))
        {
            var balances = plugin.MoogleShop.TomestoneBalances
                .OrderByDescending(balance => balance.Total is > 0)
                .Select(ShortTomestoneBalance)
                .ToArray();
            return new(string.Join(" · ", balances), balances.FirstOrDefault() ?? string.Empty, state + "\n" + detail, color);
        }
        var concise = string.Join(" · ", new[] { state }.Concat(fields));
        var tooltip = concise + (string.IsNullOrWhiteSpace(detail) ? string.Empty : "\n" + detail);
        return new(config.UiDetailedTitlebarStatus && !string.IsNullOrWhiteSpace(detail) ? concise + " · " + detail : concise,
            concise, tooltip, color);
    }
    private static string Quantity(int? quantity) => quantity?.ToString(Ui.Culture) ?? "—";

    private static string ShortTomestoneBalance(MoogleTomestoneBalance balance)
    {
        const string prefix = "Irregular Tomestone of ";
        var name = Ui.Item(balance.ItemId).Render();
        if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) name = "ITO " + name[prefix.Length..];
        return $"{name} {Quantity(balance.Total)}";
    }

    private static string TomestoneBreakdown(MoogleTomestoneBalance balance)
        => balance.Total.HasValue
            ? Ui.T("Tomes_Breakdown", Ui.Item(balance.ItemId), Quantity(balance.Carried), Quantity(balance.Saddlebags),
                Quantity(balance.RetainerStorage), Quantity(balance.Other), Quantity(balance.Total))
            : Ui.T("Tomes_NoData");

    internal void DrawTomestoneBalances()
    {
        var balances = plugin.MoogleShop.TomestoneBalances;
        ImGui.AlignTextToFramePadding();
        UiLayout.SingleLine(Ui.T("Tomes_Heading"));
        UiLayout.SameLineIfFits(UiLayout.IconButtonWidth(Ui.T("Shop_Button")));
        if (UiLayout.IconButton(Ui.L("Shop_Button"), MaterialIcon.Cart, Vector2.Zero)) plugin.OpenMoogleShop();
        if (balances.Count == 0) { UiLayout.TextDisabled(Ui.T("Tomes_NoData")); return; }
        using var controls = MaterialTable.PushControls();
        using var rows = MaterialTable.PushTightRows();
        var scale = ImGuiHelpers.GlobalScale;
        var target = plugin.Configuration.TomestoneTargetEnabled;
        var headings = new[] { Ui.T("BV_Item"), Ui.T("Tomes_Owned"), Ui.T("Tomes_Carried"), Ui.T("Tomes_Storage"), Ui.T("Config_TomestoneTarget") };
        var countWidth = MathF.Max(MaterialText.Measure("9999999999").X,
            headings.Skip(1).Take(3).Max(heading => MaterialText.Measure(heading).X)) + 4 * scale;
        var targetWidth = MathF.Max(MaterialText.Measure("9999999999 / 999999999").X,
            MaterialText.Measure(headings[4]).X) + 4 * scale;
        var itemWidth = balances.Max(balance => MaterialText.Measure(Ui.Item(balance.ItemId).Render()).X) + 28 * scale;
        var innerWidth = itemWidth + countWidth * 3 + (target ? targetWidth : 0) + 12 * scale;
        var scrolling = innerWidth > UiLayout.AvailableWidth;
        var height = scrolling ? ImGui.GetTextLineHeight() + balances.Count * MathF.Max(24 * scale, ImGui.GetTextLineHeight())
            + ImGui.GetStyle().ScrollbarSize + 2 * ImGui.GetStyle().WindowPadding.Y + 4 * scale : 0;
        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.NoSavedSettings;
        if (scrolling) flags |= ImGuiTableFlags.ScrollX;
        if (!ImGui.BeginTable("MogtomeTomestones", target ? 5 : 4, flags, new Vector2(0, height), scrolling ? innerWidth : 0)) return;
        try
        {
            ImGui.TableSetupColumn(headings[0], ImGuiTableColumnFlags.WidthStretch);
            for (var column = 1; column < 4; column++)
                ImGui.TableSetupColumn(headings[column], ImGuiTableColumnFlags.WidthFixed, countWidth);
            if (target) ImGui.TableSetupColumn(headings[4], ImGuiTableColumnFlags.WidthFixed, targetWidth);
            UiLayout.TableHeadersRow();
            foreach (var balance in balances)
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                var item = Plugin.DataManager.GetExcelSheet<Lumina.Excel.Sheets.Item>().GetRowOrDefault(balance.ItemId);
                if (item is { } row)
                {
                    var icon = Plugin.TextureProvider.GetFromGameIcon(new Dalamud.Interface.Textures.GameIconLookup(row.Icon)).GetWrapOrEmpty();
                    MaterialCanvas.DrawImage(ImGui.GetWindowDrawList(), icon.Handle, icon.Size,
                        ImGui.GetCursorScreenPos(), ImGui.GetCursorScreenPos() + new Vector2(24 * scale));
                    ImGui.Dummy(new Vector2(24 * scale));
                    ImGui.SameLine(0, 4 * scale);
                }
                UiLayout.SingleLine(Ui.Item(balance.ItemId).Render());
                if (ImGui.IsItemHovered()) UiLayout.SetTooltip(TomestoneBreakdown(balance));
                ImGui.TableSetColumnIndex(1); MaterialText.Text(Quantity(balance.Total));
                if (ImGui.IsItemHovered()) UiLayout.SetTooltip(TomestoneBreakdown(balance));
                ImGui.TableSetColumnIndex(2); MaterialText.Text(Quantity(balance.Carried));
                ImGui.TableSetColumnIndex(3); MaterialText.Text(Quantity(balance.Stored));
                if (target)
                {
                    ImGui.TableSetColumnIndex(4);
                    if (balance.ItemId == plugin.MoogleShop.CurrentTomestoneId)
                        MaterialText.Text(Ui.T("Tomes_Target", Quantity(balance.Total), Math.Max(1, plugin.Configuration.TomestoneTarget)));
                }
            }
        }
        finally { ImGui.EndTable(); }
    }

    internal void Draw(WindowSystem windows, Action prepare)
    {
        var completed = false;
        var requested = false;
        try
        {
            prepare();
            if (plugin.CanSelectUiLanguage && plugin.Configuration.UiLanguage is { } saved) Ui.SetLanguage(saved);
            if (backgroundImagePickerOpen) imagePicker.Draw();
            if (!windows.Windows.Any(window => window.IsOpen))
            {
                if (fonts is not null) ReleaseWindowResources();
                return;
            }
            completed = DrawOwner(windows, out requested);
        }
        finally { backgroundGlass?.EndFrame(requested && completed); BackgroundRequested = false; }
    }

    private bool DrawOwner(WindowSystem windows, out bool requested)
    {
        requested = false;
        BackgroundRequested = false;
        var config = plugin.Configuration;
        var views = (Main: plugin.MainWindow.IsOpen, Compact: config.UiCompact,
            Blunderville: plugin.BlundervilleWindow.IsOpen,
            Shop: plugin.MoogleShopWindow.IsOpen || plugin.KeyboundBrawlerWindow.IsOpen);
        if (fonts is null || appliedLanguage != Ui.Code || loadedFontViews != views)
        {
            fonts?.Dispose();
            fonts = null;
            if (appliedLanguage != Ui.Code)
            {
                shapedText?.Dispose();
                shapedText = null!;
            }
            shapedText ??= new(Plugin.TextureProvider);
            required = Ui.RequiredText;
            var roles = new HashSet<MogtomeFontRole> { MogtomeFontRole.Body };
            if (views.Main)
            {
                roles.Add(MogtomeFontRole.Strong);
                roles.Add(views.Compact ? MogtomeFontRole.CompactTitle : MogtomeFontRole.Title);
                roles.Add(views.Compact ? MogtomeFontRole.CompactBrand : MogtomeFontRole.Brand);
                roles.Add(MogtomeFontRole.CompactHeading);
            }
            if (views.Blunderville) roles.Add(config.UiCompact ? MogtomeFontRole.CompactHeading : MogtomeFontRole.Heading);
            if (views.Shop || views.Blunderville) roles.Add(MogtomeFontRole.CompactHeading);
            var atlas = Plugin.PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.OnNewFrame, true, "MOGTOME UI");
            fonts = new(atlas, required, Ui.Code, Plugin.PluginInterface.AssemblyLocation.DirectoryName!, roles)
                { ShapedText = shapedText.Renderer };
            appliedLanguage = Ui.Code;
            loadedFontViews = views;
            checkedGeneration = -1;
            checkedHindiGeneration = -1;
            fontIssueLogged = false;
        }

        using var shaping = shapedText.Push();
        var savedColors = plugin.Configuration.UiColors ?? new MaterialColorSettings();
        var ownerChanged = !ReferenceEquals(draftOwner, config);
        if (ownerChanged || savedColors != appliedSavedColors)
        {
            draftOwner = config;
            colorDraft = savedColors;
            appliedSavedColors = savedColors;
        }
        if (ownerChanged || theme is null || appliedAccent != (plugin.Configuration.UiAccentRgb & 0xFFFFFF) || colorDraft != appliedColors)
        {
            appliedAccent = plugin.Configuration.UiAccentRgb & 0xFFFFFF;
            appliedColors = colorDraft;
            theme = MogtomePresentation.Theme(appliedAccent, colorDraft);
            theme.Feedback = PlayLcarsSound;
            var rgb = MogtomePresentation.Rgb(appliedAccent);
            accentDraft = new(rgb.X, rgb.Y, rgb.Z);
        }
        theme.HighlightContrastPercent = config.UiHighlightContrastPercent;
        theme.Density = config.UiCompact ? MaterialDensity.Compact : MaterialDensity.Standard;
        if (!LcarsActive || plugin.Configuration.UiLcarsSoundsMuted) ReleaseUiSounds();
        if (fonts!.Ready && checkedHindiGeneration != fonts.Generation)
        {
            var generation = fonts.Generation;
            hindiAvailable = fonts.TryCheckHindiGlyphs();
            checkedHindiGeneration = generation;
        }
        if (fonts.Ready && checkedGeneration != fonts.Generation)
        {
            try { var generation = fonts.Generation; fonts.CheckGlyphs(required); checkedGeneration = generation; }
            catch (Exception ex)
            {
                if (!fontIssueLogged) { Plugin.Log.Error(ex, "[MOGTOME] Required UI glyph coverage failed."); fontIssueLogged = true; }
            }
        }
        if (!fonts.Ready || checkedGeneration != fonts.Generation)
        {
            DisposeBackgroundGlass();
            if (!fontIssueLogged && fonts.LoadException is { } error) { Plugin.Log.Error(error, "[MOGTOME] Required UI fonts failed to load."); fontIssueLogged = true; }
            using var statusPalette = MaterialTheme.Push(theme, ImGuiHelpers.GlobalScale,
                config.UiStylingEnabled ? MaterialStyleMode.ColorsOnly : MaterialStyleMode.Native);
            using var statusChrome = MaterialWindowChrome.Push();
            ImGui.SetNextWindowSize(new Vector2(460 * ImGuiHelpers.GlobalScale, 0), ImGuiCond.Always);
            fontStatusFold.PreDraw("MOGTOME##MogtomeFontStatus", null, null, reducedMotion: !config.UiStylingEnabled,
                prepareDecorations: config.UiStylingEnabled ? fontStatusDecorations.Prepare : null);
            try
            {
                bool statusVisible;
                using (MaterialSkin.BackdropStyle())
                    statusVisible = ImGui.Begin("MOGTOME##MogtomeFontStatus", ImGuiWindowFlags.AlwaysAutoResize |
                        (config.UiWindowsLocked ? ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize : ImGuiWindowFlags.None));
                if (statusVisible)
                {
                    MaterialSkin.Backdrop();
                    if (config.UiStylingEnabled) fontStatusDecorations.Paint();
                    var loading = fonts.LoadException is null && !fontIssueLogged;
                    if (Ui.Language == UiLanguage.Hindi)
                    {
                        ImGui.TextWrapped(loading ? "Loading Hindi UI fonts..." : "Hindi UI fonts are unavailable. See the plugin log.");
                        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
                        if (!loading && UiLayout.Button("Use English"))
                        {
                            plugin.Configuration.UiLanguage = UiLanguage.English;
                            plugin.ConfigManager.SaveCurrentAccount();
                        }
                        ImGui.EndDisabled();
                    }
                    else MaterialText.TextWrapped(Ui.T(loading ? "Ui_LoadingFonts" : "Ui_FontFailure"));
                }
            }
            finally
            {
                ImGui.End();
                if (config.UiStylingEnabled) fontStatusDecorations.Paint();
                fontStatusFold.PostDraw();
            ApplyWindowOpacity(fontStatusOpacity, "MOGTOME##MogtomeFontStatus");
            }
            return false;
        }
        var blurEnabled = config.UiStylingEnabled && colorDraft.HasBackgroundBlur(colorDraft.Mode);
        var imageEnabled = config.UiStylingEnabled && colorDraft.Mode == MaterialColorMode.Glassmorphism &&
            colorDraft.GlassBackground == MaterialGlassBackground.Image;
        requested = blurEnabled || imageEnabled;
        BackgroundRequested = requested;
        if (blurEnabled || imageEnabled)
        {
            backgroundGlass ??= new(Plugin.PluginInterface, Plugin.Log);
            if (backgroundWasBlurred && !blurEnabled) backgroundGlass.ReleaseResources();
            backgroundGlass.BeginFrame(blurEnabled, imageEnabled);
            backgroundGlass.ConfigureImage(Plugin.TextureProvider, imageEnabled, colorDraft.GlassImagePath);
            backgroundWasBlurred = blurEnabled;
        }
        else
        {
            DisposeBackgroundGlass();
        }
        using var rendererScope = MaterialSkin.PushBackgroundRenderer(blurEnabled || imageEnabled ? backgroundGlass : null,
            blurEnabled, colorDraft.BackgroundBlurPercent / 100f);
        using var palette = MaterialTheme.Push(theme, ImGuiHelpers.GlobalScale,
            config.UiStylingEnabled ? MaterialStyleMode.ColorsOnly : MaterialStyleMode.Native);
        using var style = new MaterialStyleScope();
        var scale = ImGuiHelpers.GlobalScale;
        if (config.UiStylingEnabled)
        {
            style.Style(ImGuiStyleVar.WindowPadding, new Vector2(config.UiCompact ? 16 : 22) * scale);
            style.Style(ImGuiStyleVar.ItemSpacing, new Vector2(config.UiCompact ? 10 : 12, config.UiCompact ? 8 : 12) * scale);
            style.Style(ImGuiStyleVar.FramePadding, new Vector2(config.UiCompact ? 10 : 12, config.UiCompact ? 5 : 7) * scale);
            style.Style(ImGuiStyleVar.CellPadding, new Vector2(config.UiCompact ? 8 : 12, config.UiCompact ? 5 : 7) * scale);
            style.Style(ImGuiStyleVar.FrameRounding, 4 * scale);
            style.Style(ImGuiStyleVar.ChildRounding, 4 * scale);
            var colors = theme.Colors;
            var buttonFill = theme.IsLcars ? colors.SurfaceContainerHighest : colors.SurfaceContainerHigh;
            style.Color(ImGuiCol.Button, buttonFill);
            style.Color(ImGuiCol.ButtonHovered, MaterialColor.Layer(buttonFill, colors.OnSurface, .08f));
            style.Color(ImGuiCol.ButtonActive, MaterialColor.Layer(buttonFill, colors.OnSurface, .14f));
            style.Color(ImGuiCol.FrameBg, colors.SurfaceContainerHigh);
            style.Color(ImGuiCol.FrameBgHovered, MaterialColor.Layer(colors.SurfaceContainerHigh, colors.OnSurface, .08f));
            style.Color(ImGuiCol.FrameBgActive, MaterialColor.Layer(colors.SurfaceContainerHigh, colors.OnSurface, .14f));
        }
        using var body = fonts.Push(MogtomeFontRole.Body);
        using var chrome = MaterialWindowChrome.Push();
        using var nativeButtons = MaterialSkin.NativeButtonStyle();
        foreach (var owner in windows.Windows.OfType<Window>())
        {
            owner.AllowBackgroundBlur = false;
            if (!titleBars.TryGetValue(owner, out var titleBar))
            {
                titleBar = MaterialAppearanceTitleBar.Register(owner,
                    () => new(Ui.T("Language_Label"), Ui.T("Ui_CompactMode"), Ui.T("Transparency"), Ui.T("Ui_Color")),
                    () => DrawLanguage("titlebar-language"),
                    () =>
                    {
                        if (!plugin.CanSelectUiLanguage) return;
                        plugin.Configuration.UiCompact = !plugin.Configuration.UiCompact;
                        plugin.ConfigManager.SaveCurrentAccount();
                    },
                    () => DrawWindowSettings(includeVisibility: false), DrawTitlebarPalette,
                    () =>
                    {
                        if (!plugin.CanSelectUiLanguage) return;
                        if (owner is StatsWindow) plugin.Configuration.StatsKrangleNames = !plugin.Configuration.StatsKrangleNames;
                        else plugin.Configuration.KrangleNames = !plugin.Configuration.KrangleNames;
                        plugin.ConfigManager.SaveCurrentAccount();
                    },
                    () => Ui.T("Stats_KrangleNames"),
                    ReferenceEquals(owner, plugin.MainWindow)
                        ? () => new(plugin.Configuration.UiLanguageVisibleOnMainWindow,
                            plugin.Configuration.UiCompactVisibleOnMainWindow,
                            plugin.Configuration.UiTransparencyVisibleOnMainWindow, true)
                        : null);
                titleBar.RegisterWindowControls(
                    () => SetWindowControls(styling: !plugin.Configuration.UiStylingEnabled),
                    () => Ui.T(plugin.Configuration.UiStylingEnabled ? "Use native UI" : "Use styled UI"),
                    () => SetWindowControls(locked: !plugin.Configuration.UiWindowsLocked),
                    () => Ui.T(plugin.Configuration.UiWindowsLocked ? "Unlock windows" : "Lock windows"));
                titleBars.Add(owner, titleBar);
            }
            titleBar.RefreshVisibility();
            titleBar.SetLcarsIcons(theme.IsLcars);
            if (!soundTitleButtons.TryGetValue(owner, out var sound))
            {
                sound = new TitleBarButton
                {
                    Priority = (int)Math.Max(int.MinValue + 1L, owner.TitleBarButtons.Select(static button => (long)button.Priority).DefaultIfEmpty(0).Min() - 1),
                    IconOffset = new(2, 1),
                    Click = mouse => { if (mouse == ImGuiMouseButton.Left && LcarsActive) SetLcarsSounds(plugin.Configuration.UiLcarsSoundsMuted); },
                    ShowTooltip = () => MaterialText.SetTooltip(Ui.T(plugin.Configuration.UiLcarsSoundsMuted ? "UI sounds muted" : "UI sounds on")),
                };
                soundTitleButtons.Add(owner, sound);
            }
            sound.Icon = plugin.Configuration.UiLcarsSoundsMuted ? FontAwesomeIcon.VolumeMute : FontAwesomeIcon.VolumeUp;
            if (theme.IsLcars && !owner.TitleBarButtons.Contains(sound)) owner.TitleBarButtons.Add(sound);
            else if (!theme.IsLcars) owner.TitleBarButtons.Remove(sound);
        }
        windows.Draw();
        foreach (var (owner, titleBar) in titleBars)
        {
            PrepareBackgroundOpacity(owner);
            titleBar.DrawPopups();
        }
        MaterialTitlebarStatus? mainStatus = null, moogleStatus = null, blundervilleStatus = null;
        foreach (var window in windows.Windows)
        {
            if (config.UiStylingEnabled && window.IsOpen && window is Window owner)
            {
                MaterialTitlebarStatus? status = null;
                if (config.UiShowTitlebarStatus)
                    status = owner is KeyboundBrawlerWindow ? TitlebarStatus(owner)
                        : owner is MoogleShopWindow || owner is not BlundervilleWindow && plugin.MoogleShop.IsRunning
                        ? moogleStatus ??= TitlebarStatus(owner)
                        : owner is BlundervilleWindow || plugin.Blunderville.IsRunning
                            ? blundervilleStatus ??= TitlebarStatus(owner) : mainStatus ??= TitlebarStatus(owner);
                PaintBrandTitleWithStatus(owner, status);
            }
            if (!windowOpacities.TryGetValue(window, out var opacity))
                windowOpacities.Add(window, opacity = new());
            ApplyWindowOpacity(opacity, window.WindowName, window is MainWindow { IsGuideOpen: true });
        }
        return true;
    }

    internal void DrawBackdrop(Window owner)
    {
        PrepareBackgroundOpacity(owner);
        MaterialSkin.Backdrop();
    }

    private void PrepareBackgroundOpacity(Window owner)
    {
        if (!windowOpacities.TryGetValue(owner, out var opacity)) windowOpacities.Add(owner, opacity = new());
        var native = ImGuiP.FindWindowByName(owner.WindowName);
        if (backgroundGlass != null)
            backgroundGlass.Opacity = plugin.Configuration.UiTransparencyEnabled
                ? native.IsNull || native.Appearing ? plugin.Configuration.UiWindowOpacityPercent / 100f : opacity.CurrentOpacity : 1;
    }

    private void SetWindowControls(bool? styling = null, bool? locked = null)
    {
        if (!plugin.CanSelectUiLanguage) return;
        if ((!styling.HasValue || styling.Value == plugin.Configuration.UiStylingEnabled) &&
            (!locked.HasValue || locked.Value == plugin.Configuration.UiWindowsLocked)) return;
        if (styling.HasValue) plugin.Configuration.UiStylingEnabled = styling.Value;
        if (locked.HasValue) plugin.Configuration.UiWindowsLocked = locked.Value;
        plugin.ConfigManager.SaveCurrentAccount();
    }

    internal bool HandleCommand(string arguments)
    {
        var parts = arguments.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts[0].ToLowerInvariant() is not ("style" or "styling" or "lock" or "unlock")) return false;
        if (!plugin.CanSelectUiLanguage) return true;
        var styleCommand = parts[0].Equals("style", StringComparison.OrdinalIgnoreCase) ||
            parts[0].Equals("styling", StringComparison.OrdinalIgnoreCase);
        if (!styleCommand)
        {
            if (parts.Length == 1) SetWindowControls(locked: parts[0].Equals("lock", StringComparison.OrdinalIgnoreCase));
            else Plugin.ChatGui.Print("/mog style [on|off|toggle], /mog lock, /mog unlock");
            return true;
        }
        var current = plugin.Configuration.UiStylingEnabled;
        bool? selected = parts.Length == 1 || parts.Length == 2 && parts[1].Equals("toggle", StringComparison.OrdinalIgnoreCase)
            ? !current : parts.Length == 2 ? parts[1].ToLowerInvariant() switch { "on" => true, "off" => false, _ => null } : null;
        if (!selected.HasValue) { Plugin.ChatGui.Print("/mog style [on|off|toggle], /mog lock, /mog unlock"); return true; }
        SetWindowControls(styling: selected.Value);
        return true;
    }
    internal void DrawSelector(string id = "appearance")
    {
        var language = (int)Ui.Language;
        using var controls = MaterialControls.Push(MogtomePresentation.Controls());
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        var colorChanged = DrawColourEditor(id);
        ImGui.SetNextItemWidth(Math.Max(140 * ImGuiHelpers.GlobalScale,
            MaterialText.Measure(LanguageLabel(language)).X + ImGui.GetFrameHeight() + ImGui.GetStyle().FramePadding.X * 2));
        // Retain the old native Combo's suffix and original option index/name IDs.
        var languageChanged = UiLayout.Combo("###Language_Label", ref language, NativeLanguages, NativeLanguages.Length,
            hindiAvailable ? -1 : (int)UiLanguage.Hindi, "Hindi (unavailable)");
        ImGui.EndDisabled();
        if (languageChanged)
        {
            plugin.Configuration.UiLanguage = (UiLanguage)language;
            plugin.ConfigManager.SaveCurrentAccount();
        }
        if (colorChanged && !languageChanged) plugin.ConfigManager.SaveCurrentAccount();
        if (!plugin.CanSelectUiLanguage && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) UiLayout.SetTooltip(Ui.T("Language_WaitForProfile"));
    }
    internal void DrawAccent(string id = "appearance")
    {
        using var controls = MaterialControls.Push(MogtomePresentation.Controls());
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        var changed = MaterialAppearanceSelector.DrawAccent(id, ref accentDraft,
            new(Ui.T("Ui_Color"), Ui.T("Language_Label"), Ui.T("Ui_Teal"), Ui.T("Ui_Blue"), Ui.T("Ui_Pink"), Ui.T("Ui_CustomRgb")), MogtomePresentation.Compact ? 36 : 42);
        ImGui.EndDisabled();
        if (changed) SaveAccent();
    }
    private string LanguageLabel(int index) => index == (int)UiLanguage.Hindi && !hindiAvailable ? "Hindi (unavailable)" : NativeLanguages[index];
    internal float LanguageWidth => Math.Max(140 * ImGuiHelpers.GlobalScale,
        MaterialText.Measure(LanguageLabel((int)Ui.Language)).X + (MogtomePresentation.Compact ? 36 : 42) * ImGuiHelpers.GlobalScale + 24 * ImGuiHelpers.GlobalScale)
        + 38 * ImGuiHelpers.GlobalScale;
    internal void DrawLanguage(string id = "appearance")
    {
        var language = (int)Ui.Language;
        var scale = ImGuiHelpers.GlobalScale;
        using var controls = MaterialControls.Push(MogtomePresentation.Controls());
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        ImGui.PushID(id);
        MaterialButton.IconButton("globe", MaterialIcon.Globe, disabled: true, size: 28);
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) UiLayout.SetTooltip(Ui.T("Language_Label"));
        ImGui.PopID();
        ImGui.SameLine();
        ImGui.SetNextItemWidth(LanguageWidth - 38 * scale);
        // Retain the native Combo and its original indexed option identities at the window root.
        var changed = UiLayout.Combo("###Language_Label", ref language, NativeLanguages, NativeLanguages.Length,
            hindiAvailable ? -1 : (int)UiLanguage.Hindi, "Hindi (unavailable)");
        ImGui.EndDisabled();
        if (changed)
        {
            plugin.Configuration.UiLanguage = (UiLanguage)language;
            plugin.ConfigManager.SaveCurrentAccount();
        }
        if (!plugin.CanSelectUiLanguage && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) UiLayout.SetTooltip(Ui.T("Language_WaitForProfile"));
    }
    private void SaveAccent()
    {
        plugin.Configuration.UiAccentRgb = ((uint)Math.Clamp((int)MathF.Round(accentDraft.X * 255), 0, 255) << 16)
            | ((uint)Math.Clamp((int)MathF.Round(accentDraft.Y * 255), 0, 255) << 8)
            | (uint)Math.Clamp((int)MathF.Round(accentDraft.Z * 255), 0, 255);
        plugin.ConfigManager.SaveCurrentAccount();
    }
    private bool DrawColourEditor(string id)
    {
        var config = plugin.Configuration;
        if (!ReferenceEquals(draftOwner, config))
        {
            draftOwner = config;
            colorDraft = config.UiColors ?? new MaterialColorSettings();
            appliedSavedColors = colorDraft;
            var rgb = MogtomePresentation.Rgb(config.UiAccentRgb);
            accentDraft = new(rgb.X, rgb.Y, rgb.Z);
        }
        var contrast = config.UiHighlightContrastPercent;
        bool contrastChanged;
        ImGui.PushID(id);
        try
        {
            if (MaterialSettings.Field("##UiHighlightContrastPercent", Ui.T("Highlight contrast"), 180 * MaterialTheme.Metrics.Scale,
                native => { using var field = MaterialSkin.NativeFieldStyle(); return ImGui.SliderInt(native, ref contrast, 0, 100, "%d%%", ImGuiSliderFlags.AlwaysClamp); }))
                config.UiHighlightContrastPercent = contrast;
            contrastChanged = ImGui.IsItemDeactivatedAfterEdit();
            MaterialText.Text(Ui.T("Makes controls and selection states more distinct."), Math.Max(1, ImGui.GetContentRegionAvail().X));
            ImGui.Spacing();
        }
        finally { ImGui.PopID(); }
        var changed = contrastChanged;
        changed |= MaterialAppearanceSelector.DrawColors(id, ref colorDraft, ref accentDraft,
            new(Ui.T("Ui_Color"), Ui.T("Language_Label"), Ui.T("Ui_Teal"), Ui.T("Ui_Blue"), Ui.T("Ui_Pink"), Ui.T("Ui_CustomRgb")),
            new(Ui.T("Auto"), Ui.T("Picker"), Ui.T("Default"), Ui.T("Background, controls and text follow your theme."), Ui.T("Theme colour"), Ui.T("Choose each colour independently."), Ui.T("Background"), Ui.T("Controls"), Ui.T("Text"), Ui.T("Aa  Preview text"), Ui.T("Control"), Ui.T("Switch to Picker to set each colour yourself."), Ui.T("Switch back to Auto to use the automatic theme."))
            {
                Lcars = Ui.T("LCARS"), LcarsHelp = Ui.T("LCARS panels, bars and controls"),
                LcarsBar1 = Ui.T("LCARS bar 1"), LcarsBar2 = Ui.T("LCARS bar 2"), LcarsBar3 = Ui.T("LCARS bar 3"),
                Glassmorphism = Ui.T("Glassmorphism"), Spatial = Ui.T("Spatial"), Cyberpunk = Ui.T("Cyberpunk"),
                Reset = Ui.T("Reset"), ResetColors = Ui.T("Reset colours"),
                Animation = Ui.T("Animation"), AnimationSpeed = Ui.T("Animation speed (0.1–10x; default 1x)"),
                WaveColors = Ui.T("Wave colours"), GlassWave1 = Ui.T("Wave colour 1"),
                GlassWave2 = Ui.T("Wave colour 2"), GlassWave3 = Ui.T("Wave colour 3"), ResetWaveColors = Ui.T("Reset wave colours"),
                BackgroundMode = Ui.T("Background mode"), Waves = Ui.T("Waves"), Lights = Ui.T("Lights"), Image = Ui.T("Image"),
                LightEffect = Ui.T("Light effect"), AmbientGlows = Ui.T("Ambient glows"),
                SweepingBeams = Ui.T("Sweeping beams"), PointerGlow = Ui.T("Pointer glow"),
                LightColors = Ui.T("Light colours"), GlassLight1 = Ui.T("Light colour 1"),
                GlassLight2 = Ui.T("Light colour 2"), GlassLight3 = Ui.T("Light colour 3"), ResetLightColors = Ui.T("Reset light colours"),
                ImageFile = Ui.T("Image file"), BrowseImage = Ui.T("Browse..."), LoadImage = Ui.T("Load image"),
                ImageHelp = Ui.T("The image fills the window. Blur (%) applies to the image."),
                BackgroundBlur = Ui.T("Background blur"), BlurPercent = Ui.T("Blur (%)"),
            },
            new MaterialColorSettings(), MaterialColorSettings.Rgb(MogtomePresentation.ReferenceAccent),
            BrowseImage,
            plugin.Configuration.UiCompact ? 298 : 316);
        DrawScreenshotPause(id + "-screenshots");
        if (backgroundGlass?.ImageProblem is { } problem && colorDraft.Mode == MaterialColorMode.Glassmorphism &&
            colorDraft.GlassBackground == MaterialGlassBackground.Image) UiLayout.Wrapped(Ui.T(problem));
        if (!changed) return false;
        config.UiColors = colorDraft;
        config.UiAccentRgb = MaterialColorSettings.ToRgb(accentDraft);
        return true;
    }

    private void DrawTitlebarPalette()
    {
        using var controls = MaterialControls.Push(MogtomePresentation.Controls());
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        try { if (DrawColourEditor("titlebar-colour")) plugin.ConfigManager.SaveCurrentAccount(); }
        finally { ImGui.EndDisabled(); }
    }
    internal void DrawCompact(string id = "C")
    {
        var compact = plugin.Configuration.UiCompact;
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        if (UiLayout.Checkbox(id, ref compact)) { plugin.Configuration.UiCompact = compact; plugin.ConfigManager.SaveCurrentAccount(); }
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) UiLayout.SetTooltip(Ui.T("Ui_CompactMode"));
    }
    private void BrowseImage()
    {
        var owner = plugin.Configuration;
        imagePicker.OpenFileDialog(Ui.T("Choose background image") + "###MogtomeBackgroundImagePicker",
            Ui.T("Images") + "{.png,.jpg,.jpeg,.bmp,.gif,.webp,.tif,.tiff,.dds,.tga},.*", (accepted, path) =>
            {
                backgroundImagePickerOpen = false;
                if (!accepted || !plugin.CanSelectUiLanguage || !ReferenceEquals(owner, plugin.Configuration)) return;
                owner.UiColors = (owner.UiColors ?? new MaterialColorSettings()) with { GlassImagePath = path };
                colorDraft = owner.UiColors;
                plugin.ConfigManager.SaveCurrentAccount();
            });
        backgroundImagePickerOpen = true;
    }

    private void DisposeBackgroundGlass()
    {
        backgroundGlass?.Dispose();
        backgroundGlass = null;
        backgroundWasBlurred = false;
    }

    private void ReleaseUiSounds()
    {
        uiSoundPlayer?.Dispose();
        uiSoundPlayer = null;
    }

    private void ReleaseWindowResources()
    {
        DisposeBackgroundGlass();
        ReleaseUiSounds();
        fonts?.Dispose();
        fonts = null!;
        shapedText?.Dispose();
        shapedText = null!;
        theme = null!;
    }

    private void ReleaseResources() => backgroundGlass?.ReleaseResources();
    public void Dispose()
    {
        Plugin.PluginInterface.UiBuilder.ResizeBuffers -= ReleaseResources;
        imagePicker.Reset();
        ReleaseWindowResources();
    }

    private void DrawScreenshotPause(string id)
    {
        if (colorDraft.Mode == MaterialColorMode.Glassmorphism && colorDraft.GlassBackground == MaterialGlassBackground.Image)
        { UiLayout.Wrapped(Ui.T("Image backgrounds remain visible to screenshots.")); return; }
        var paused = backgroundGlass?.ScreenshotsPaused == true;
        ImGui.BeginDisabled(!paused && backgroundGlass?.CanPauseForScreenshots != true);
        try
        {
            if (UiLayout.Checkbox(Ui.T("Pause backdrop for screenshots") + "###" + id, ref paused))
                backgroundGlass?.TrySetScreenshotsPaused(paused);
        }
        finally { ImGui.EndDisabled(); }
    }

    private bool DrawBlurControls()
    {
        var settings = plugin.Configuration.UiColors ?? new MaterialColorSettings();
        var enabled = settings.HasBackgroundBlur(settings.Mode);
        var changed = UiLayout.Checkbox(Ui.T("Background blur") + "###background-blur", ref enabled);
        if (changed) settings = settings.WithBackgroundBlur(settings.Mode, enabled);
        var percent = settings.BackgroundBlurPercent;
        ImGui.BeginDisabled(!enabled);
        try { if (UiLayout.InputIntLabel(Ui.T("Blur (%)") + "###background-frost", ref percent))
            { settings = settings with { BackgroundBlurPercent = percent }; changed = true; } }
        finally { ImGui.EndDisabled(); }
        if (changed) plugin.Configuration.UiColors = colorDraft = settings;
        DrawScreenshotPause("window-screenshots");
        return changed;
    }

    internal void ApplyWindowOpacity(AethertekUI.MaterialWindowOpacity opacity, string windowName, bool guideOpen = false)
    {
        var config = plugin.Configuration;
        opacity.Apply(windowName, config.UiWindowOpacityPercent / 100f, config.UiTransparencyEnabled,
            config.UiAutoFade && !guideOpen, config.UiFadedOpacityPercent / 100f, config.UiUnfocusedDelaySeconds, reducedMotion: guideOpen);
    }

    internal void DrawTransparencyToggle()
    {
        var enabled = plugin.Configuration.UiTransparencyEnabled;
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        if (UiLayout.Checkbox(Ui.T("Transparency") + "###window-transparency-main", ref enabled))
        { plugin.Configuration.UiTransparencyEnabled = enabled; plugin.ConfigManager.SaveCurrentAccount(); }
        ImGui.EndDisabled();
    }

    internal void DrawWindowSettings() => DrawWindowSettings(includeVisibility: true);
    private void DrawWindowSettings(bool includeVisibility)
    {
        var config = plugin.Configuration;
        var changed = false;
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        var styling = config.UiStylingEnabled;
        if (UiLayout.Checkbox(Ui.T("Use styled UI") + "###window-styling", ref styling))
        { config.UiStylingEnabled = styling; changed = true; }
        var locked = config.UiWindowsLocked;
        if (UiLayout.Checkbox(Ui.T("Lock windows") + "###window-lock", ref locked))
        { config.UiWindowsLocked = locked; changed = true; }
        if (includeVisibility)
        {
            var showStatus = config.UiShowTitlebarStatus;
            if (UiLayout.Checkbox(Ui.T("Ui_ShowTitlebarStatus") + "###window-titlebar-status", ref showStatus))
            { config.UiShowTitlebarStatus = showStatus; changed = true; }
            var detailedStatus = config.UiDetailedTitlebarStatus;
            if (UiLayout.Checkbox(Ui.T("Ui_DetailedTitlebarStatus") + "###window-titlebar-detail", ref detailedStatus))
            { config.UiDetailedTitlebarStatus = detailedStatus; changed = true; }
            var compactVisible = config.UiCompactVisibleOnMainWindow;
            if (UiLayout.Checkbox(Ui.T("Compact visible on main window") + "###window-compact-visible", ref compactVisible))
            { config.UiCompactVisibleOnMainWindow = compactVisible; changed = true; }
            var transparencyVisible = config.UiTransparencyVisibleOnMainWindow;
            if (UiLayout.Checkbox(Ui.T("Transparency visible on main window") + "###window-transparency-visible", ref transparencyVisible))
            { config.UiTransparencyVisibleOnMainWindow = transparencyVisible; changed = true; }
            var languageVisible = config.UiLanguageVisibleOnMainWindow;
            if (UiLayout.Checkbox(Ui.T("Language visible on main window") + "###window-language-visible", ref languageVisible))
            { config.UiLanguageVisibleOnMainWindow = languageVisible; changed = true; }
        }
        var enabled = config.UiTransparencyEnabled;
        if (UiLayout.Checkbox(Ui.T("Transparency") + "###window-transparency", ref enabled))
        { config.UiTransparencyEnabled = enabled; changed = true; }
        ImGui.BeginDisabled(!config.UiTransparencyEnabled);
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var normal = config.UiWindowOpacityPercent;
        if (UiLayout.InputIntLabel(Ui.T("Opacity (%)") + "###window-opacity", ref normal))
        { config.UiWindowOpacityPercent = normal; changed = true; }
        var autoFade = config.UiAutoFade;
        if (UiLayout.Checkbox(Ui.T("Auto-fade when unfocused") + "###window-auto-fade", ref autoFade))
        { config.UiAutoFade = autoFade; changed = true; }
        ImGui.BeginDisabled(!config.UiAutoFade);
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var faded = config.UiFadedOpacityPercent;
        if (UiLayout.InputIntLabel(Ui.T("Unfocused opacity (%)") + "###window-faded-opacity", ref faded))
        { config.UiFadedOpacityPercent = faded; changed = true; }
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var delay = config.UiUnfocusedDelaySeconds;
        if (UiLayout.InputIntLabel(Ui.T("Unfocused delay (seconds)") + "###window-unfocused-delay", ref delay))
        { config.UiUnfocusedDelaySeconds = delay; changed = true; }
        ImGui.EndDisabled();
        ImGui.EndDisabled();
        changed |= DrawBlurControls();
        ImGui.EndDisabled();
        if (changed) plugin.ConfigManager.SaveCurrentAccount();
        if (includeVisibility) DrawLcarsSounds();
    }

    private bool LcarsActive => plugin.Configuration.UiColors?.Mode == MaterialColorMode.Lcars;

    private void PlayLcarsSound(MaterialUiSoundCue cue)
    {
        if (!LcarsActive || plugin.Configuration.UiLcarsSoundsMuted) return;
        (uiSoundPlayer ??= new MaterialUiSoundPlayer()).TryPlay(cue);
    }

    private void SetLcarsSounds(bool enabled)
    {
        if (!plugin.CanSelectUiLanguage) return;
        plugin.Configuration.UiLcarsSoundsMuted = !enabled;
        if (!enabled) ReleaseUiSounds();
        plugin.ConfigManager.SaveCurrentAccount();
    }

    private void DrawLcarsSounds()
    {
        MaterialSettings.Section(Ui.T("LCARS UI sounds"));
        ImGui.BeginDisabled(!LcarsActive || !plugin.CanSelectUiLanguage);
        try
        {
            var enabled = !plugin.Configuration.UiLcarsSoundsMuted;
            if (UiLayout.Checkbox(Ui.L("UI sounds"), ref enabled)) SetLcarsSounds(enabled);
            UiLayout.Wrapped(Ui.T("Custom UI tones. The titlebar speaker toggles the same setting."));
            ImGui.BeginDisabled(plugin.Configuration.UiLcarsSoundsMuted);
            try
            {
                var activeTheme = MaterialTheme.Current;
                var feedback = activeTheme.Feedback;
                bool preview;
                try { activeTheme.Feedback = null; preview = UiLayout.Button(Ui.L("Preview sound")); }
                finally { activeTheme.Feedback = feedback; }
                MaterialLcars.Feedback(preview, MaterialUiSoundCue.Preview);
            }
            finally { ImGui.EndDisabled(); }
            if (uiSoundPlayer?.Error is not null) UiLayout.Wrapped(Ui.T("Audio output is unavailable."));
        }
        finally { ImGui.EndDisabled(); }
        if (!LcarsActive) UiLayout.TextDisabled(Ui.T("Select LCARS to use UI sounds."));
        else if (plugin.Configuration.UiLcarsSoundsMuted) UiLayout.TextDisabled(Ui.T("Turn on UI sounds to preview."));
    }

    internal void DrawLcarsMainPreferences()
    {
        ImGui.BeginDisabled(!plugin.CanSelectUiLanguage);
        try
        {
            foreach (var mode in new[] { MaterialColorMode.Auto, MaterialColorMode.Picker, MaterialColorMode.Lcars,
                MaterialColorMode.Glassmorphism, MaterialColorMode.Spatial, MaterialColorMode.Cyberpunk })
            {
                var caption = mode == MaterialColorMode.Lcars ? "LCARS" : mode.ToString();
                if (mode != MaterialColorMode.Auto)
                    UiLayout.SameLineIfFits(MaterialText.Measure(Ui.T(caption)).X + ImGui.GetFrameHeight() + ImGui.GetStyle().ItemInnerSpacing.X);
                if (UiLayout.RadioButton(Ui.L(caption) + "##MainColour", plugin.Configuration.UiColors.Mode == mode)
                    && plugin.Configuration.UiColors.Mode != mode)
                {
                    plugin.Configuration.UiColors = plugin.Configuration.UiColors with { Mode = mode };
                    plugin.ConfigManager.SaveCurrentAccount();
                }
            }
            var enabled = !plugin.Configuration.UiLcarsSoundsMuted;
            ImGui.BeginDisabled(!LcarsActive);
            try { if (UiLayout.Checkbox(Ui.L("UI sounds"), ref enabled)) SetLcarsSounds(enabled); }
            finally { ImGui.EndDisabled(); }
            if (plugin.Configuration.UiLanguageVisibleOnMainWindow) DrawLanguage("main-appearance");
            if (plugin.Configuration.UiCompactVisibleOnMainWindow) DrawCompact(Ui.L("Ui_CompactMode"));
        }
        finally { ImGui.EndDisabled(); }
    }
}
