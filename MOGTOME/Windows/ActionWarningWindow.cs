using MOGTOME.Localization;
using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Dalamud.Interface.Utility;
using MOGTOME.UiDesign;
using AethertekUI;

namespace MOGTOME.Windows;

public sealed class ActionWarningWindow : Window, IDisposable
{
    private readonly AethertekUI.Dalamud.MaterialWindowMotion windowMotion = new();
    private bool materialBackdropStylePushed;
    private readonly AethertekUI.Dalamud.MaterialWindowLock windowLock = new();
    private readonly Plugin? plugin;
    private UiText warningTitle = Ui.M("Warning_Title");
    private UiText warningMessage = string.Empty;
    private UiText? primaryLabel;
    private UiText dismissLabel = Ui.M("Warning_Dismiss");
    private UiText? acknowledgeLabel;
    private Action? primaryAction;
    private Func<bool>? primaryAvailability;
    private Action? dismissAction;
    private Action? acknowledgementAction;
    private bool requireExplicitChoice;
    private bool choiceMade;

    public ActionWarningWindow()
        : base(Ui.T("Warning_Title") + "###MOGTOMEActionWarning", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        RespectCloseHotkey = false;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(420f, 150f),
            MaximumSize = new Vector2(760f, 500f),
        };
    }

    public void Dispose()
    {
    }

    public ActionWarningWindow(Plugin plugin) : this() => this.plugin = plugin;

    public void ShowWarning(
        UiText title,
        UiText message,
        UiText? primaryButtonLabel = null,
        Action? onPrimary = null,
        UiText? dismissButtonLabel = null,
        Action? onDismiss = null,
        UiText? acknowledgeButtonLabel = null,
        Action? onAcknowledged = null,
        bool explicitChoiceRequired = false,
        Func<bool>? primaryAvailable = null)
    {
        warningTitle = title;
        warningMessage = message;
        primaryLabel = primaryButtonLabel;
        primaryAction = onPrimary;
        primaryAvailability = primaryAvailable;
        dismissLabel = dismissButtonLabel ?? Ui.M("Warning_Dismiss");
        dismissAction = onDismiss;
        acknowledgeLabel = acknowledgeButtonLabel;
        acknowledgementAction = onAcknowledged;
        requireExplicitChoice = explicitChoiceRequired;
        choiceMade = false;
        WindowName = warningTitle.Render() + "###MOGTOMEActionWarning";
        IsOpen = true;
    }

    public override void PreDraw()
    {
        WindowName = warningTitle.Render() + "###MOGTOMEActionWarning";
        ImGui.SetNextWindowSize(new Vector2(560f * ImGuiHelpers.GlobalScale, 0));
        if (MogtomePresentation.HasMaterial || plugin?.Appearance.BackgroundRequested == true)
        {
            ImGui.PushStyleColor(ImGuiCol.WindowBg, Vector4.Zero);
            materialBackdropStylePushed = true;
        }
        windowMotion.Prepare(this, reducedMotion: plugin?.Configuration.UiStylingEnabled == false,
            roundedCorners: plugin?.Configuration.UiStylingEnabled != false);
        windowLock.Apply(this, plugin?.Configuration.UiWindowsLocked == true);
    }

    public override void PostDraw()
    {
        windowLock.Restore(this);
        windowMotion.Restore(this);
        if (materialBackdropStylePushed)
        {
            ImGui.PopStyleColor();
            materialBackdropStylePushed = false;
        }
    }

    public override void Draw()
    {
        if (materialBackdropStylePushed)
        {
            ImGui.PopStyleColor();
            materialBackdropStylePushed = false;
        }
        if (plugin != null) plugin.Appearance.DrawBackdrop(this); else MaterialSkin.Backdrop();
        using var structuralBackground = AethertekUI.MaterialSkin.StructuralBackgroundStyle();
        windowMotion.DrawChrome();
        if (AethertekUI.MaterialTheme.Current.IsLcars) AethertekUI.MaterialLcars.Header(WindowName.Split("##", 2)[0]);
        var scale = AethertekUI.MaterialTheme.Metrics.Scale;
        if (ImGui.IsWindowAppearing())
        {
            var viewport = ImGui.GetMainViewport();
            var posX = (viewport.WorkSize.X - ImGui.GetWindowSize().X) / 2f;
            var posY = (viewport.WorkSize.Y - 220f) / 2f;
            ImGui.SetWindowPos(new Vector2(MathF.Max(1f, posX), MathF.Max(1f, posY)));
        }

        ImGui.PushTextWrapPos(0);
        AethertekUI.MaterialText.TextColored(new Vector4(1f, 0.55f, 0.2f, 1f), warningTitle.Render());
        ImGui.PopTextWrapPos();
        ImGui.Spacing();
        AethertekUI.MaterialText.TextWrapped(warningMessage.Render());
        ImGui.Spacing();

        if (primaryLabel != null && primaryAction != null && primaryAvailability?.Invoke() != false)
        {
            if (UiLayout.Button(primaryLabel.Render() + "###primaryLabel", new Vector2(170f * scale, 0)))
                primaryAction();
            ImGui.Spacing();
        }

        var cancel = dismissLabel.Render();
        var accept = acknowledgementAction == null ? null : acknowledgeLabel?.Render();
        var padding = 2 * ImGui.GetStyle().FramePadding.X;
        var gap = ImGui.GetStyle().ItemSpacing.X;
        var cancelWidth = Math.Max(150 * scale, MaterialText.Measure(cancel).X + padding);
        var acceptWidth = accept == null ? 0 : Math.Max(170 * scale, MaterialText.Measure(accept).X + padding);
        var available = ImGui.GetContentRegionAvail().X;
        var pair = accept != null && cancelWidth + gap + acceptWidth <= available;
        var footerWidth = pair ? cancelWidth + gap + acceptWidth : Math.Min(available, Math.Max(cancelWidth, acceptWidth));
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, available - footerWidth));
        if (UiLayout.Button(cancel + "###dismissLabel", new Vector2(pair ? cancelWidth : footerWidth, 0)))
        {
            choiceMade = true;
            IsOpen = false;
            dismissAction?.Invoke();
            return;
        }
        if (accept == null) return;
        if (pair) ImGui.SameLine();
        else ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, available - footerWidth));
        if (UiLayout.Button(accept + "###acknowledgeLabel", new Vector2(pair ? acceptWidth : footerWidth, 0)))
        {
            choiceMade = true;
            IsOpen = false;
            acknowledgementAction?.Invoke();
        }
    }

    public override void OnClose()
    {
        if (requireExplicitChoice && !choiceMade)
            IsOpen = true;
    }
}
