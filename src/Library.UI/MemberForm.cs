using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.Data.Models;

namespace Library.UI
{
    public class MemberForm : Form
    {
        private readonly TextBox _nameBox = new();
        private readonly TextBox _emailBox = new();
        private readonly TextBox _phoneBox = new();
        private readonly TextBox _searchIdBox = new();
        private readonly Label _resultLabel = new();

        public MemberForm()
        {
            Text = "Members";
            StartPosition = FormStartPosition.CenterParent;
            Width = 700;
            Height = 460;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 3
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(CreateRegisterPanel(), 0, 0);
            layout.Controls.Add(CreateSearchPanel(), 0, 1);
            layout.Controls.Add(CreateResultPanel(), 0, 2);
            Controls.Add(layout);
        }

        private Control CreateRegisterPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Register Member",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Full Name", 18, 34));
            panel.Controls.Add(CreateLabel("Email", 18, 74));
            panel.Controls.Add(CreateLabel("Phone", 18, 114));

            _nameBox.SetBounds(110, 30, 260, 26);
            _emailBox.SetBounds(110, 70, 260, 26);
            _phoneBox.SetBounds(110, 110, 260, 26);

            var registerButton = new Button
            {
                Text = "Save Member",
                Left = 390,
                Top = 30,
                Width = 120,
                Height = 36
            };
            registerButton.Click += async (_, __) => await RegisterMemberAsync();

            panel.Controls.AddRange(new Control[] { _nameBox, _emailBox, _phoneBox, registerButton });
            return panel;
        }

        private Control CreateSearchPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Search Member by ID",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Member ID", 18, 35));
            _searchIdBox.SetBounds(110, 31, 120, 26);

            var searchButton = new Button
            {
                Text = "Search",
                Left = 250,
                Top = 29,
                Width = 100,
                Height = 32
            };
            searchButton.Click += async (_, __) => await SearchMemberAsync();

            panel.Controls.AddRange(new Control[] { _searchIdBox, searchButton });
            return panel;
        }

        private Control CreateResultPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Result",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            _resultLabel.Dock = DockStyle.Fill;
            _resultLabel.Padding = new Padding(18, 22, 18, 18);
            _resultLabel.Text = "Register a member or search by ID to view details.";
            panel.Controls.Add(_resultLabel);
            return panel;
        }

        private async Task RegisterMemberAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_nameBox.Text))
                    throw new ArgumentException("Full name is required.");

                var member = new Member
                {
                    FullName = _nameBox.Text.Trim(),
                    Email = _emailBox.Text.Trim(),
                    Phone = _phoneBox.Text.Trim()
                };

                var id = await AppServices.Members.RegisterMemberAsync(member);
                _resultLabel.Text = $"Member saved successfully. New ID: {id}";
                _nameBox.Clear();
                _emailBox.Clear();
                _phoneBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Member Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task SearchMemberAsync()
        {
            try
            {
                if (!int.TryParse(_searchIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    throw new ArgumentException("Enter a valid numeric Member ID.");

                var member = await AppServices.Members.GetMemberAsync(id);
                _resultLabel.Text = member == null
                    ? "Member not found."
                    : $"ID: {member.Id}\nName: {member.FullName}\nEmail: {member.Email}\nPhone: {member.Phone}\nOutstanding Fines: {member.OutstandingFines:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Member Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static Label CreateLabel(string text, int left, int top) => new()
        {
            Text = text,
            Left = left,
            Top = top + 4,
            AutoSize = true
        };
    }
}
