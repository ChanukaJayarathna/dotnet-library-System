using System;
using System.Windows.Forms;

namespace Library.UI
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Library Management System";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1024;
            Height = 680;
            BackColor = System.Drawing.Color.WhiteSmoke;

            var title = new Label
            {
                Text = "Library Management System",
                AutoSize = false,
                Left = 24,
                Top = 24,
                Width = 700,
                Height = 42,
                Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(34, 40, 49)
            };
            Controls.Add(title);

            var subtitle = new Label
            {
                Text = "Three-tier C#.NET + MySQL desktop application",
                AutoSize = true,
                Left = 28,
                Top = 68,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                ForeColor = System.Drawing.Color.DimGray
            };
            Controls.Add(subtitle);

            var navPanel = new FlowLayoutPanel
            {
                Left = 24,
                Top = 110,
                Width = 960,
                Height = 78,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0)
            };

            navPanel.Controls.Add(CreateNavButton("Books", (s, e) => new BookForm().ShowDialog(this)));
            navPanel.Controls.Add(CreateNavButton("Members", (s, e) => new MemberForm().ShowDialog(this)));
            navPanel.Controls.Add(CreateNavButton("Borrow / Return", (s, e) => new BorrowReturnForm().ShowDialog(this)));
            navPanel.Controls.Add(CreateNavButton("Reservations", (s, e) => new ReservationForm().ShowDialog(this)));
            navPanel.Controls.Add(CreateNavButton("Reports", (s, e) => new ReportsForm().ShowDialog(this)));
            Controls.Add(navPanel);

            var infoBox = new GroupBox
            {
                Text = "Capabilities",
                Left = 24,
                Top = 220,
                Width = 960,
                Height = 360,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular)
            };

            var info = new Label
            {
                Left = 20,
                Top = 36,
                Width = 900,
                Height = 280,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                Text =
                    "- Register and search books and members\n" +
                    "- Borrow and return books with fine calculation\n" +
                    "- Create reservations and manage queue order\n" +
                    "- Export / print report placeholders\n" +
                    "- Basic validation and service-layer error handling"
            };
            infoBox.Controls.Add(info);
            Controls.Add(infoBox);

            var footer = new Label
            {
                Text = "Configure the MySQL connection string in AppServices.cs before running.",
                AutoSize = true,
                Left = 24,
                Top = 606,
                ForeColor = System.Drawing.Color.DimGray
            };
            Controls.Add(footer);

            var status = new StatusStrip();
            status.Items.Add(new ToolStripStatusLabel("Ready"));
            Controls.Add(status);
        }

        private static Button CreateNavButton(string text, EventHandler handler)
        {
            var button = new Button
            {
                Text = text,
                Width = 174,
                Height = 52,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = System.Drawing.Color.FromArgb(34, 40, 49),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += handler;
            return button;
        }
    }
}
