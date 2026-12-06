
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.BusinessLayer
{
    public class AuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository
                ?? throw new Exception("Repository tác giả không được để trống.");
        }

        public async Task<IList<Author>> ListAsync()
        {
            var authors = await _authorRepository.ListAsync();

            if (authors == null)
                throw new Exception("Không thể lấy danh sách tác giả.");

            return authors;
        }

        public async Task<Author?> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Mã tác giả không hợp lệ.");

            return await _authorRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Author data)
        {
            if (data == null)
                throw new Exception("Thông tin tác giả không được để trống.");

            if (string.IsNullOrWhiteSpace(data.AuthorName))
                throw new Exception("Tên tác giả không được để trống.");

            if (data.BirthDate.HasValue && data.BirthDate.Value > DateTime.Today)
                throw new Exception("Ngày sinh không được lớn hơn ngày hiện tại.");

            if (data.BirthDate.HasValue && data.DeathDate.HasValue &&
                data.DeathDate.Value < data.BirthDate.Value)
                throw new Exception("Ngày mất không được trước ngày sinh.");

            var result = await _authorRepository.AddAsync(data);

            if (result <= 0)
                throw new Exception("Thêm tác giả không thành công.");

            return result;
        }

        public async Task<bool> UpdateAsync(Author data)
        {
            if (data == null)
                throw new Exception("Thông tin tác giả không được để trống.");

            if (data.AuthorId <= 0)
                throw new Exception("Mã tác giả không hợp lệ.");

            if (string.IsNullOrWhiteSpace(data.AuthorName))
                throw new Exception("Tên tác giả không được để trống.");

            if (data.BirthDate.HasValue && data.BirthDate.Value > DateTime.Today)
                throw new Exception("Ngày sinh không được lớn hơn ngày hiện tại.");

            if (data.BirthDate.HasValue && data.DeathDate.HasValue &&
                data.DeathDate.Value < data.BirthDate.Value)
                throw new Exception("Ngày mất không được trước ngày sinh.");

            var result = await _authorRepository.UpdateAsync(data);

            if (!result)
                throw new Exception("Cập nhật tác giả không thành công hoặc tác giả không tồn tại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Mã tác giả không hợp lệ.");

            if (await _authorRepository.InUsedAsync(id))
                throw new Exception("Không thể xóa tác giả đang được sử dụng trong sách.");

            var result = await _authorRepository.DeleteAsync(id);

            if (!result)
                throw new Exception("Xóa tác giả không thành công hoặc tác giả không tồn tại.");

            return true;
        }
    }
}
