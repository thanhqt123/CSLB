using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.BusinessLayer
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IPublisherRepository _publisherRepository;
        private readonly ILanguageRepository _languageRepository;

        public BookService(IBookRepository bookRepository ,
            IPublisherRepository publisherRepository,
            ILanguageRepository languageRepository)
        {
            _bookRepository = bookRepository 
                ?? throw new Exception("Repository sách không được để trống");
            _publisherRepository = publisherRepository
                ?? throw new Exception("Repository nhà xuất bản không được để trống.");
            _languageRepository = languageRepository
                ?? throw new Exception("Repository ngôn ngữ không được để trống.");
        }

        public async Task<IList<Book>> ListAsync()
        {
            var books = await _bookRepository.ListAsync();
            if (books == null)
                throw new Exception("Không thể lấy danh sách sách.");

            return books;

        }

        public async Task<IList<Publisher>> ListPublisherAsync()
        {
            return await _publisherRepository.ListAsync();
        }
        public async Task<IList<Language>> ListLanguagesAsync()
        {
            return await _languageRepository.ListAsync();
        }

        public async Task<int> AddAsync(Book data)
        {
            if (data == null)
            {
                throw new Exception("Thông tin sách không được để trống");
            }
            if (string.IsNullOrWhiteSpace(data.Title))
                throw new Exception("Tên sách không được để trống.");

            if (data.PublicationYear.HasValue &&
                (data.PublicationYear.Value < 1000 || data.PublicationYear.Value > DateTime.Now.Year + 1))
                throw new Exception("Năm xuất bản không hợp lệ.");

            if (data.PageCount.HasValue && data.PageCount.Value <= 0)
                throw new Exception("Số trang phải lớn hơn 0.");

            var result = await _bookRepository.AddAsync(data);

            if(result<=0)
                throw new Exception("Thêm sách không thành công.");
            return result;
        }
    }
}
