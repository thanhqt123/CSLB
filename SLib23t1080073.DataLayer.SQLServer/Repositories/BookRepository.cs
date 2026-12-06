using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly DbHelper _dbHelper;

        public BookRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Book>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Books ORDER BY BookId DESC";
            var result=await connection.QueryAsync<Book>(sql);
            return result.ToList();

        }

        public Task<Book?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> AddAsync(Book data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Books
                (ISBN, Title, Subtitle, PublisherId, LanguageId, PublicationYear, Edition, Description, PageCount, CoverImagePath, IsActive)
                VALUES
                (@ISBN, @Title, @Subtitle, @PublisherId, @LanguageId, @PublicationYear, @Edition, @Description, @PageCount, @CoverImagePath, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }
        public Task<bool> UpdateAsync(Book data)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> InUsedAsync(int id)
        {
            throw new NotImplementedException();
        }

    }
}
