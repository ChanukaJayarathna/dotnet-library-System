using System.Data;
using Dapper;
using MySqlConnector;
using Library.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Data
{
    public class LibraryRepository
    {
        private readonly string _connectionString;

        public LibraryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection() => new MySqlConnection(_connectionString);

        public async Task<int> AddBookAsync(Book book)
        {
            using var db = GetConnection();
            var sql = "INSERT INTO Books (Title, Author, ISBN, TotalCopies, CopiesAvailable) VALUES (@Title,@Author,@ISBN,@TotalCopies,@CopiesAvailable); SELECT LAST_INSERT_ID();";
            var id = await db.ExecuteScalarAsync<int>(sql, book);
            return id;
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            using var db = GetConnection();
            var sql = "SELECT * FROM Books WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
        }

        public async Task<int> AddMemberAsync(Member member)
        {
            using var db = GetConnection();
            var sql = "INSERT INTO Members (FullName, Email, Phone, OutstandingFines) VALUES (@FullName,@Email,@Phone,@OutstandingFines); SELECT LAST_INSERT_ID();";
            var id = await db.ExecuteScalarAsync<int>(sql, member);
            return id;
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            using var db = GetConnection();
            var sql = "SELECT * FROM Members WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Member>(sql, new { Id = id });
        }

        public async Task<int> BorrowBookAsync(int bookId, int memberId, int loanDays = 14)
        {
            using var db = GetConnection();
            db.Open();
            using var tran = db.BeginTransaction();

            // check availability (row-level lock)
            var avail = await db.QueryFirstOrDefaultAsync<int?>("SELECT CopiesAvailable FROM Books WHERE Id = @Id FOR UPDATE", new { Id = bookId }, tran);
            if (avail == null || avail <= 0)
            {
                tran.Rollback();
                throw new System.InvalidOperationException("No copies available");
            }

            var updateSql = "UPDATE Books SET CopiesAvailable = CopiesAvailable - 1 WHERE Id = @Id";
            await db.ExecuteAsync(updateSql, new { Id = bookId }, tran);

            var borrowDate = System.DateTime.UtcNow.Date;
            var dueDate = borrowDate.AddDays(loanDays);
            var insertSql = "INSERT INTO BorrowRecords (BookId, MemberId, BorrowDate, DueDate) VALUES (@BookId,@MemberId,@BorrowDate,@DueDate); SELECT LAST_INSERT_ID();";
            var id = await db.ExecuteScalarAsync<int>(insertSql, new { BookId = bookId, MemberId = memberId, BorrowDate = borrowDate, DueDate = dueDate }, tran);

            tran.Commit();
            return id;
        }

        public async Task ReturnBookAsync(int borrowRecordId, System.DateTime returnDate)
        {
            const decimal finePerDay = 0.50m;
            using var db = GetConnection();
            db.Open();
            using var tran = db.BeginTransaction();

            var record = await db.QueryFirstOrDefaultAsync<BorrowRecord>("SELECT * FROM BorrowRecords WHERE Id = @Id FOR UPDATE", new { Id = borrowRecordId }, tran);
            if (record == null)
            {
                tran.Rollback();
                throw new System.InvalidOperationException("Borrow record not found");
            }

            if (record.ReturnDate != null)
            {
                tran.Rollback();
                throw new System.InvalidOperationException("Book already returned");
            }

            var daysLate = (returnDate.Date - record.DueDate.Date).Days;
            var fine = daysLate > 0 ? daysLate * finePerDay : 0m;

            var updateBorrowSql = "UPDATE BorrowRecords SET ReturnDate = @ReturnDate, Fine = @Fine WHERE Id = @Id";
            await db.ExecuteAsync(updateBorrowSql, new { ReturnDate = returnDate.Date, Fine = fine, Id = borrowRecordId }, tran);

            var updateBookSql = "UPDATE Books SET CopiesAvailable = CopiesAvailable + 1 WHERE Id = @BookId";
            await db.ExecuteAsync(updateBookSql, new { BookId = record.BookId }, tran);

            if (fine > 0)
            {
                var updateMemberSql = "UPDATE Members SET OutstandingFines = OutstandingFines + @Fine WHERE Id = @MemberId";
                await db.ExecuteAsync(updateMemberSql, new { Fine = fine, MemberId = record.MemberId }, tran);
            }

            tran.Commit();
        }

        public async Task<int> CreateReservationAsync(int bookId, int memberId)
        {
            using var db = GetConnection();
            var sql = "INSERT INTO Reservations (BookId, MemberId) VALUES (@BookId,@MemberId); SELECT LAST_INSERT_ID();";
            var id = await db.ExecuteScalarAsync<int>(sql, new { BookId = bookId, MemberId = memberId });
            return id;
        }

        public async Task<IEnumerable<Models.Reservation>> GetReservationsByBookAsync(int bookId)
        {
            using var db = GetConnection();
            var sql = "SELECT * FROM Reservations WHERE BookId = @BookId ORDER BY ReservedAt";
            return await db.QueryAsync<Models.Reservation>(sql, new { BookId = bookId });
        }

        public async Task<BorrowRecord?> GetActiveBorrowByBookAndMemberAsync(int bookId, int memberId)
        {
            using var db = GetConnection();
            var sql = "SELECT * FROM BorrowRecords WHERE BookId = @BookId AND MemberId = @MemberId AND ReturnDate IS NULL";
            return await db.QueryFirstOrDefaultAsync<BorrowRecord>(sql, new { BookId = bookId, MemberId = memberId });
        }

        public async Task<BorrowRecord?> GetBorrowRecordByIdAsync(int id)
        {
            using var db = GetConnection();
            var sql = "SELECT * FROM BorrowRecords WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<BorrowRecord>(sql, new { Id = id });
        }

        public async Task AdjustMemberFinesAsync(int memberId, decimal amount)
        {
            using var db = GetConnection();
            var sql = "UPDATE Members SET OutstandingFines = OutstandingFines + @Amount WHERE Id = @MemberId";
            await db.ExecuteAsync(sql, new { Amount = amount, MemberId = memberId });
        }
    }
}
