using System.Threading.Tasks;
using System.Linq;
using Library.Data;
using Library.Data.Models;

namespace Library.Business.Services
{
    public class BookService
    {
        private readonly LibraryRepository _repo;

        public BookService(LibraryRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> RegisterBookAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new System.ArgumentException("Title is required");
            if (book.TotalCopies <= 0)
                book.TotalCopies = 1;
            book.CopiesAvailable = book.TotalCopies;
            return await _repo.AddBookAsync(book);
        }

        public Task<Book?> GetBookAsync(int id) => _repo.GetBookByIdAsync(id);

        public async Task<int> BorrowBookAsync(int bookId, int memberId, int loanDays = 14)
        {
            var member = await _repo.GetMemberByIdAsync(memberId);
            if (member == null)
                throw new System.ArgumentException("Member not found");

            if (member.OutstandingFines > 10.00m)
                throw new System.InvalidOperationException("Member has outstanding fines exceeding allowed limit");

            // Check reservations: if there are reservations, member must be first in queue
            var reservations = await _repo.GetReservationsByBookAsync(bookId);
            var first = reservations.FirstOrDefault();
            if (first != null && first.MemberId != memberId)
                throw new System.InvalidOperationException("Book is reserved by another member");

            // Check if member already has an active borrow for this book
            var active = await _repo.GetActiveBorrowByBookAndMemberAsync(bookId, memberId);
            if (active != null)
                throw new System.InvalidOperationException("Member already has this book borrowed");

            var borrowId = await _repo.BorrowBookAsync(bookId, memberId, loanDays);

            // Note: marking reservation fulfilled can be handled in repository when needed.

            return borrowId;
        }

        public async Task ReturnBookAsync(int borrowRecordId, System.DateTime returnDate)
        {
            var record = await _repo.GetBorrowRecordByIdAsync(borrowRecordId);
            if (record == null)
                throw new System.ArgumentException("Borrow record not found");

            await _repo.ReturnBookAsync(borrowRecordId, returnDate);
        }

        public async Task<int> ReserveBookAsync(int bookId, int memberId)
        {
            var member = await _repo.GetMemberByIdAsync(memberId);
            if (member == null)
                throw new System.ArgumentException("Member not found");

            var book = await _repo.GetBookByIdAsync(bookId);
            if (book == null)
                throw new System.ArgumentException("Book not found");

            return await _repo.CreateReservationAsync(bookId, memberId);
        }
    }
}
