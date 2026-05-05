using Library.Business.Services;
using Library.Data;

namespace Library.UI
{
    internal static class AppServices
    {
        public const string ConnectionString = "Server=localhost;Port=3306;Database=library_db;User ID=root;Password=your_password;";

        private static readonly LibraryRepository Repository = new(ConnectionString);

        public static BookService Books { get; } = new(Repository);
        public static MemberService Members { get; } = new(Repository);
    }
}
