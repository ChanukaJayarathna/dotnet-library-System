using System;
using System.Drawing;
using System.Windows.Forms;

namespace Library.UI
{
    public class ReportsForm : Form
    {
        public ReportsForm()
        {
            Text = "Reports";
            StartPosition = FormStartPosition.CenterParent;
            Width = 680;
            Height = 360;

            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                Text = "Reporting",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateButton("Export Inventory", 18, 34, (_, __) => ShowPlaceholder("Export Inventory")));
            panel.Controls.Add(CreateButton("Export Overdue List", 160, 34, (_, __) => ShowPlaceholder("Export Overdue List")));
            panel.Controls.Add(CreateButton("Print Summary", 336, 34, (_, __) => ShowPlaceholder("Print Summary")));

            var label = new Label
            {
                Left = 18,
                Top = 96,
                Width = 590,
                Height = 120,
                Text = "Reporting actions are placeholders for now. Hook these buttons to export to CSV/PDF or send to a print preview dialog.",
                ForeColor = Color.DimGray
            };
            panel.Controls.Add(label);
            Controls.Add(panel);
        }

        private static Button CreateButton(string text, int left, int top, EventHandler click)
        {
            var button = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 150,
                Height = 38
            };
            button.Click += click;
            return button;
        }

        private void ShowPlaceholder(string action)
        {
            MessageBox.Show(this, $"{action} is not implemented yet.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
