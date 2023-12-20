using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RSS.Helpers
{
    class ProgressDialog : IDisposable
    {
        private Form form;
        private Label label;

        public ProgressDialog()
        {
            form = new Form
            {
                Size = new System.Drawing.Size(450, 300),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = true,
                MinimizeBox = true,
                ControlBox = true
            };

            label = new Label
            {
                Text = "Scanning...",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            form.Controls.Add(label);
        }

        public void Show(string message)
        {
            label.Text = message;
            form.Show();
            Application.DoEvents();
        }

        public void Close()
        {
            form.Close();
            form.Dispose();
        }

        public void Dispose()
        {
            form.Dispose();
        }
    }
}
