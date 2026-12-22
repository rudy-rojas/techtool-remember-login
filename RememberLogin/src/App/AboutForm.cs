using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace RememberLogin
{
    // Version, author and web page of the program.
    class AboutForm : LocalizedForm
    {
        static readonly int IconSize = Dpi.Px(48);

        public AboutForm()
        {
            Text = Texts.Get("About");
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;

            var picture = new PictureBox { Image = LoadIcon("app.ico", new Size(IconSize, IconSize)).ToBitmap(), Size = new Size(IconSize, IconSize), SizeMode = PictureBoxSizeMode.Zoom, Left = Gap + Dpi.Px(4), Top = Dpi.Px(18) };
            int left = picture.Right + Dpi.Px(14);
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            var name = new Label { Text = "Remember Login", Font = new Font(BlueButton.CreateSemibold(Font).FontFamily, Font.Size + Dpi.Px(5), Font.Unit), AutoSize = true, Left = left - Dpi.Px(2), Top = Dpi.Px(14) };
            var details = new Label { Text = Texts.Get("Version", version) + "\n" + Texts.Get("Author", Product.Author), AutoSize = true, Left = left, Top = Dpi.Px(44) };
            var link = new LinkLabel { Name = "link", Text = Product.Url.Replace("https://", ""), AutoSize = true, Left = left, Top = Dpi.Px(84), LinkBehavior = LinkBehavior.HoverUnderline };
            if (!SystemInformation.HighContrast) link.LinkColor = link.ActiveLinkColor = link.VisitedLinkColor = TextField.FocusedBorder;
            link.LinkClicked += delegate { OpenWebPage(); };
            var notice = new Label { Text = Texts.Get("Unofficial"), AutoSize = true, ForeColor = SystemColors.GrayText, Left = left, Top = Dpi.Px(108) };

            var okButton = new BlueButton(Texts.Get("Ok"), Font, true) { Name = "okButton", DialogResult = DialogResult.OK };
            int textWidth = new[] { link.Text, notice.Text }.Max(t => TextRenderer.MeasureText(t, Font).Width);
            ClientSize = new Size(left + textWidth + Gap + Dpi.Px(4), Dpi.Px(186));
            okButton.Location = new Point(ClientSize.Width - Gap - okButton.Width, Dpi.Px(142));
            Controls.AddRange(new Control[] { okButton, picture, name, details, link, notice });
            AcceptButton = CancelButton = okButton;
        }

        static void OpenWebPage()
        {
            try { using (Process.Start(Product.Url)) { } }
            catch (Win32Exception) { }   // there is no web browser: the address can still be read
        }
    }
}
