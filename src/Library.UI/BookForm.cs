using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.Data.Models;

namespace Library.UI
{
    public class BookForm : Form
    {
        private readonly TextBox _titleBox = new();
        private readonly TextBox _authorBox = new();
        private readonly TextBox _isbnBox = new();
        private readonly NumericUpDown _copiesBox = new();
        private readonly TextBox _searchIdBox = new();
        private readonly Label _resultLabel = new();

        public BookForm()
        {
            Text = "Books";
            StartPosition = FormStartPosition.CenterParent;
            Width = 720;
            Height = 520;

            var layout = CreateLayout();
            Controls.Add(layout);
        }

        private Control CreateLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 3,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(CreateRegisterPanel(), 0, 0);
            root.Controls.Add(CreateSearchPanel(), 0, 1);
            root.Controls.Add(CreateResultPanel(), 0, 2);
            return root;
        }

        private Control CreateRegisterPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Register Book",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Title", 18, 34));
            panel.Controls.Add(CreateLabel("Author", 18, 74));
            panel.Controls.Add(CreateLabel("ISBN", 18, 114));
            panel.Controls.Add(CreateLabel("Copies", 18, 154));

            _titleBox.SetBounds(100, 30, 250, 26);
            _authorBox.SetBounds(100, 70, 250, 26);
            _isbnBox.SetBounds(100, 110, 250, 26);
            _copiesBox.SetBounds(100, 150, 80, 26);
            _copiesBox.Minimum = 1;
            _copiesBox.Maximum = 999;
            _copiesBox.Value = 1;

            var registerButton = new Button
            {
                Text = "Save Book",
                Left = 380,
                Top = 30,
                Width = 120,
                Height = 36
            };
            registerButton.Click += async (_, __) => await RegisterBookAsync();

            panel.Controls.AddRange(new Control[] { _titleBox, _authorBox, _isbnBox, _copiesBox, registerButton });
            return panel;
        }

        private Control CreateSearchPanel()
        {
            var panel = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Search Book by ID",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            panel.Controls.Add(CreateLabel("Book ID", 18, 40));
            _searchIdBox.SetBounds(100, 36, 120, 26);

            var searchButton = new Button
            {
                Text = "Search",
                Left = 250,
                Top = 34,
                Width = 100,
                Height = 32
            };
            searchButton.Click += async (_, __) => await SearchBookAsync();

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

            _resultLabel.AutoSize = false;
            _resultLabel.Dock = DockStyle.Fill;
            _resultLabel.Padding = new Padding(18, 24, 18, 18);
            _resultLabel.Text = "Register a book or search by ID to view details.";
            panel.Controls.Add(_resultLabel);
            return panel;
        }

        private async Task RegisterBookAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_titleBox.Text))
                    throw new ArgumentException("Title is required.");

                var book = new Book
                {
                    Title = _titleBox.Text.Trim(),
                    Author = _authorBox.Text.Trim(),
                    ISBN = _isbnBox.Text.Trim(),
                    TotalCopies = (int)_copiesBox.Value
                };

                var id = await AppServices.Books.RegisterBookAsync(book);
                _resultLabel.Text = $"Book saved successfully. New ID: {id}";
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Book Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task SearchBookAsync()
        {
            try
            {
                if (!int.TryParse(_searchIdBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    throw new ArgumentException("Enter a valid numeric Book ID.");

                var book = await AppServices.Books.GetBookAsync(id);
                _resultLabel.Text = book == null
                    ? "Book not found."
                    : $"ID: {book.Id}\nTitle: {book.Title}\nAuthor: {book.Author}\nISBN: {book.ISBN}\nCopies Available: {book.CopiesAvailable}/{book.TotalCopies}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Book Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInputs()
        {
            _titleBox.Clear();
            _authorBox.Clear();
            _isbnBox.Clear();
            _copiesBox.Value = 1;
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
