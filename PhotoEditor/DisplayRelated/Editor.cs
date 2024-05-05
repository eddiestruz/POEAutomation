using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PhotoEditor.DisplayRelated
{
    public partial class Editor : EditorBase
    {
        private Point scrollingPoint => new Point(scrollBarHandler.scrolX, scrollBarHandler.scrolY);

        protected override void Editor_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                action.CreateSelection(e, scrollingPoint);
            }

            if (e.Button == MouseButtons.Right)
            {
                action.CreateColorsSelection(e, scrollingPoint);
            }
        }

        protected override void Editor_MouseMove(object sender, MouseEventArgs e)
        {
            DisplayLabel(e.X, e.Y);

            action.OnMove(this.CreateGraphics(), e, scrollingPoint);
        }

        protected override void Editor_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                action.FinalizeSelection(this.CreateGraphics(), e, scrollingPoint);

            if (e.Button == MouseButtons.Right)
            {
                action.FinalizeColorSelection(this.CreateGraphics(), e, scrollingPoint);
                colorsPanelHandler.DisplayColorSquares(this, this.AcceptBtn, this.RejectBtn);
            }
        }

        protected override void ClearObject_Click(object sender, EventArgs e)
        {
            var g = this.CreateGraphics();

            action.Clear(g, scrollingPoint);
            colorsPanelHandler.DisplayColorSquares(this, this.AcceptBtn, this.RejectBtn);
        }

        protected override void GetBackOrgPart_Click(object sender, EventArgs e)
        {
            action.GetBackOrgPart(this.CreateGraphics(), scrollingPoint);
        }

        protected override void KeyDowns(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            action.OnKeyDown(this.CreateGraphics(), e, scrollingPoint);
        }
    }
}
