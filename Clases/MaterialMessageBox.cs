using PTZManagement.CajasMensajes;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    public static class MaterialMessageBox
    {
        public static DialogResult Show(string message, string caption, MessageBoxButtons button)
        {
            DialogResult result = DialogResult.None;
            switch (button)
            {
                case MessageBoxButtons.YesNo:
                    using (frmYesNo yesNo = new frmYesNo())
                    {
                        yesNo.Text = caption;
                        yesNo.Message = message;
                        result = yesNo.ShowDialog();
                    }
                    break;

                case MessageBoxButtons.OK:
                    using (frmOK ok = new frmOK())
                    {
                        ok.Text = caption;
                        ok.Message = message;
                        result = ok.ShowDialog();
                    }
                    break;

                case MessageBoxButtons.OKCancel:
                    using (frmOKCancel okcancel = new frmOKCancel())
                    {
                        okcancel.Text = caption;
                        okcancel.Message = message;
                        result = okcancel.ShowDialog();
                    }
                    break;
                case MessageBoxButtons.CancelTryContinue:
                    using (frmYesNoSecondary frmYesNoSecondary = new frmYesNoSecondary())
                    {
                        frmYesNoSecondary.Text = caption;
                        frmYesNoSecondary.Message = message;
                        result = frmYesNoSecondary.ShowDialog();
                    }
                    break;

            }
            return result;
        }
    }
}
