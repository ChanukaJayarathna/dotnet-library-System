using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library.UI
{
    public class ReservationForm : Form
    {
        private readonly TextBox _bookIdBox = new();
        private readonly TextBox _memberIdBox = new();
        private readonly Label _statusLabel = new();

        public ReservationForm()
        {
            Text = "Reservations";
            StartPosition = FormStartPosition.CenterParent;
            Width = 640;
            Height = 360;

            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                Text = "Create Reservation",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Book ID", 18, 40));
            panel.Controls.Add(CreateLabel("Member ID", 18, 80));

            _bookIdBox.SetBounds(110, 36, 120, 26);
            _memberIdBox.SetBounds(110, 76, 120, 26);

            var reserveButton = new Button
            {
                Text = "Reserve",
                Left = 250,
                Top = 36,
                Width = 100,
                Height = 34
            };
            reserveButton.Click += async (_, __) => await ReserveAsync();

            _statusLabel.Left = 18;
            _statusLabel.Top = 140;
            _statusLabel.Width = 560;
            _statusLabel.Height = 120;
            _statusLabel.Text = "Create a reservation by entering a book and member ID.";

            panel.Controls.AddRange(new Control[] { _bookIdBox, _memberIdBox, reserveButton, _statusLabel });
            Controls.Add(panel);
        }

        private async Task ReserveAsync()
        {
            try
            {
                if (!int.TryParse(_bookIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var bookId))
                    throw new ArgumentException("Enter a valid Book ID.");
                if (!int.TryParse(_memberIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var memberId))
                    throw new ArgumentException("Enter a valid Member ID.");

                var reservationId = await AppServices.Books.ReserveBookAsync(bookId, memberId);
                _statusLabel.Text = $"Reservation created successfully. ID: {reservationId}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Reservation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
