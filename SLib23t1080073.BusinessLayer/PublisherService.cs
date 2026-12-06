
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.BusinessLayer
{
    public class PublisherService
    {
        private readonly IPublisherRepository _publisherRepository;

        public PublisherService(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository
                ?? throw new Exception("Repository nhà xuất bản không được để trống.");
        }

        public async Task<IList<Publisher>> ListAsync()
        {
            var publishers = await _publisherRepository.ListAsync();

            if (publishers == null)
                throw new Exception("Không thể lấy danh sách nhà xuất bản.");

            return publishers;
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Mã nhà xuất bản không hợp lệ.");

            return await _publisherRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Publisher data)
        {
            if (data == null)
                throw new Exception("Thông tin nhà xuất bản không được để trống.");

            if (string.IsNullOrWhiteSpace(data.PublisherName))
                throw new Exception("Tên nhà xuất bản không được để trống.");

            var result = await _publisherRepository.AddAsync(data);

            if (result <= 0)
                throw new Exception("Thêm nhà xuất bản không thành công.");

            return result;
        }

        public async Task<bool> UpdateAsync(Publisher data)
        {
            if (data == null)
                throw new Exception("Thông tin nhà xuất bản không được để trống.");

            if (data.PublisherId <= 0)
                throw new Exception("Mã nhà xuất bản không hợp lệ.");

            if (string.IsNullOrWhiteSpace(data.PublisherName))
                throw new Exception("Tên nhà xuất bản không được để trống.");

            var result = await _publisherRepository.UpdateAsync(data);

            if (!result)
                throw new Exception("Cập nhật nhà xuất bản không thành công hoặc nhà xuất bản không tồn tại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Mã nhà xuất bản không hợp lệ.");

            if (await _publisherRepository.InUsedAsync(id))
                throw new Exception("Không thể xóa nhà xuất bản đang được sử dụng trong sách.");

            var result = await _publisherRepository.DeleteAsync(id);

            if (!result)
                throw new Exception("Xóa nhà xuất bản không thành công hoặc nhà xuất bản không tồn tại.");

            return true;
        }
    }
}
