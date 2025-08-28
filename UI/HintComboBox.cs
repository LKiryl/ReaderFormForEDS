namespace ReaderFormForEDS.UI
{


    public class HintComboBox : ComboBox
    {
        public string HintText { get; set; } = "Выберите подразделение...";
        public Color HighlightColor { get; set; } = Color.LightSkyBlue; 

        public HintComboBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            e.DrawBackground();

            string text = HintText;
            if (e.Index >= 0)
                text = GetItemText(Items[e.Index]);

            Color backColor = ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                ? HighlightColor
                : BackColor;

            using var brush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(e.Graphics, text, Font, e.Bounds, ForeColor, TextFormatFlags.Left);
            e.DrawFocusRectangle();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (SelectedIndex == -1 && !Focused)
            {
                TextRenderer.DrawText(e.Graphics, HintText, Font, ClientRectangle, SystemColors.GrayText, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

    }
}
