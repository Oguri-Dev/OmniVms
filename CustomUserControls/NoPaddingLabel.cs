using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    public partial class NoPaddingLabel : Label
    {
        private TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding;
        public NoPaddingLabel()
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextRenderer.DrawText(e.Graphics, this.Text, this.Font, ClientRectangle, this.ForeColor, Color.Transparent, flags);
        }

    }
}
