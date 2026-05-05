using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library.UI
{
    public class BorrowReturnForm : Form
    {
        private readonly TextBox _borrowBookIdBox = new();
        private readonly TextBox _borrowMemberIdBox = new();
        private readonly NumericUpDown _loanDaysBox = new();
        private readonly TextBox _returnBorrowIdBox = new();
        private readonly DateTimePicker _returnDatePicker = new();
        private readonly Label _statusLabel = new();

        public BorrowReturnForm()
        {
            Text = "Borrow / Return";
            StartPosition = FormStartPosition.CenterParent;
            Width = 760;
            Height = 520;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 3
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(CreateBorrowPanel(), 0, 0);
            layout.Controls.Add(CreateReturnPanel(), 0, 1);
            layout.Controls.Add(CreateStatusPanel(), 0, 2);
            Controls.Add(layout);
        }

        private Control CreateBorrowPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Borrow Book",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Book ID", 18, 34));
            panel.Controls.Add(CreateLabel("Member ID", 18, 74));
            panel.Controls.Add(CreateLabel("Loan Days", 18, 114));

            _borrowBookIdBox.SetBounds(110, 30, 120, 26);
            _borrowMemberIdBox.SetBounds(110, 70, 120, 26);
            _loanDaysBox.SetBounds(110, 110, 80, 26);
            _loanDaysBox.Minimum = 1;
            _loanDaysBox.Maximum = 90;
            _loanDaysBox.Value = 14;

            var borrowButton = new Button
            {
                Text = "Borrow",
                Left = 250,
                Top = 30,
                Width = 100,
                Height = 34
            };
            borrowButton.Click += async (_, __) => await BorrowAsync();

            panel.Controls.AddRange(new Control[] { _borrowBookIdBox, _borrowMemberIdBox, _loanDaysBox, borrowButton });
            return panel;
        }

        private Control CreateReturnPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Return Book",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Borrow Record ID", 18, 34));
            panel.Controls.Add(CreateLabel("Return Date", 18, 74));

            _returnBorrowIdBox.SetBounds(150, 30, 120, 26);
            _returnDatePicker.SetBounds(150, 70, 160, 26);
            _returnDatePicker.Format = DateTimePickerFormat.Short;
            _returnDatePicker.Value = DateTime.Today;

            var returnButton = new Button
            {
                Text = "Return",
                Left = 330,
                Top = 30,
                Width = 100,
                Height = 34
            };
            returnButton.Click += async (_, __) => await ReturnAsync();

            panel.Controls.AddRange(new Control[] { _returnBorrowIdBox, _returnDatePicker, returnButton });
            return panel;
        }

        private Control CreateStatusPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Status",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            _statusLabel.Dock = DockStyle.Fill;
            _statusLabel.Padding = new Padding(18, 24, 18, 18);
            _statusLabel.Text = "Borrow a book or return a borrowed item.";
            panel.Controls.Add(_statusLabel);
            return panel;
        }

        private async Task BorrowAsync()
        {
            try
            {
                if (!int.TryParse(_borrowBookIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var bookId))
                    throw new ArgumentException("Enter a valid Book ID.");
                if (!int.TryParse(_borrowMemberIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var memberId))
                    throw new ArgumentException("Enter a valid Member ID.");

                var borrowId = await AppServices.Books.BorrowBookAsync(bookId, memberId, (int)_loanDaysBox.Value);
                _statusLabel.Text = $"Borrow created successfully. Record ID: {borrowId}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Borrow Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task ReturnAsync()
        {
            try
            {
                if (!int.TryParse(_returnBorrowIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var borrowId))
                    throw new ArgumentException("Enter a valid Borrow Record ID.");

                await AppServices.Books.ReturnBookAsync(borrowId, _returnDatePicker.Value.Date);
                _statusLabel.Text = "Book returned successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Return Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
