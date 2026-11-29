using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalUsageOverlay
{
    // Read-only preview. It never captures the mouse or edits element coordinates.
    internal sealed class BadgePreview : Control
    {
        private UsagePresentation presentation;
        private VisualTheme theme = VisualTheme.Dark;
        private BadgeLayoutSettings layout = new BadgeLayoutSettings();
        public float UiScale = 1;
        internal ServiceIcons Icons { get; set; }
        public UsagePresentation Presentation
        {
            get { return presentation; }
            set { if (ReferenceEquals(presentation, value)) return; presentation = value; Invalidate(); }
        }
        public VisualTheme Theme
        {
            get { return theme; }
            set { theme = value ?? VisualTheme.Dark; Invalidate(); }
        }
        internal Color CanvasColor
        {
            get { return SystemInformation.HighContrast ? theme.Background : VisualTheme.Dark.Background; }
        }
        public BadgeLayoutSettings LayoutSettings
        {
            get { return layout; }
            set { layout = value == null ? new BadgeLayoutSettings() : value.Copy(); layout.Normalize(); Invalidate(); }
        }
        public BadgePreview()
        {
            TabStop = false;
            AccessibleName = "오버레이 미리보기";
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var fill = new SolidBrush(CanvasColor)) e.Graphics.FillRectangle(fill, ClientRectangle);
            var visibleLayout = BadgeLayoutSettings.ForPresentation(layout, presentation);
            float margin = 16 * UiScale;
            float verticalMargin = Math.Max(6 * UiScale, Math.Min(margin, (Height - visibleLayout.Height * UiScale) / 2));
            float scale = Math.Min(UiScale, Math.Min((Width - 2 * margin) / visibleLayout.Width, (Height - 2 * verticalMargin) / visibleLayout.Height));
            if (scale <= 0) return;
            int width = (int)Math.Round(visibleLayout.Width * scale), height = (int)Math.Round(visibleLayout.Height * scale);
            BadgeRenderer.Draw(e.Graphics, new Rectangle((Width - width) / 2, (Height - height) / 2, width, height), scale, theme, presentation, layout, Icons);
        }
    }
}
