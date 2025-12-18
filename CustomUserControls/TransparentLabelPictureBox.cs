using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal class TransparentLabelPictureBox : PictureBox
    {
        private string overlayText = "";

        public TransparentLabelPictureBox()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Paint += TransparentLabelPictureBox_Paint;
        }

        public string OverlayText
        {
            get { return overlayText; }
            set
            {
                overlayText = value;
                this.Invalidate(); // Redraw the control to update the text
            }
        }

        private void TransparentLabelPictureBox_Paint(object sender, PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!string.IsNullOrEmpty(overlayText))
            {
                using (StringFormat stringFormat = new StringFormat())
                {
                    stringFormat.Alignment = StringAlignment.Center;
                    stringFormat.LineAlignment = StringAlignment.Center;

                    using (SolidBrush textBrush = new SolidBrush(this.ForeColor))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.DrawString(overlayText, this.Font, textBrush, this.ClientRectangle, stringFormat);
                    }
                }
            }
        }
    }
}