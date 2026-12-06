---
name: update-walkthrough
description: >-
  Tự động cập nhật file WALKTHROUGH.md ở thư mục gốc của dự án SLib23t1080073
  sau khi hoàn thành việc xây dựng tính năng mới, hoàn thiện module, sửa lỗi,
  hoặc tái cấu trúc code. Sử dụng skill này mỗi khi bạn vừa thực hiện xong một
  thay đổi chức năng đáng kể trong dự án (thêm/sửa Entity, Repository, Service,
  Controller, View, DI, cấu hình, hoặc sửa bug) hoặc khi người dùng yêu cầu ghi
  lại tiến độ vào walkthrough.
---

# Cập nhật WALKTHROUGH.md

Skill này đảm bảo file `WALKTHROUGH.md` ở thư mục gốc dự án luôn phản ánh đúng trạng thái mới nhất của mã nguồn sau mỗi tính năng hoặc bản sửa lỗi được hoàn thành.

## Khi nào kích hoạt

- Ngay sau khi hoàn thành và kiểm tra (build/test) một tính năng mới, một module CRUD, một bản sửa lỗi, hoặc dọn dẹp/refactor lớn trong dự án `SLib23t1080073`.
- Không cần cập nhật với các câu hỏi thuần túy không sửa code hoặc chỉnh sửa nhỏ không ảnh hưởng kiến trúc/tính năng.

## Quy trình cập nhật

1. **Đọc `WALKTHROUGH.md`** ở thư mục gốc workspace để nắm trạng thái hiện tại.
2. **Cập nhật các mục bị ảnh hưởng** trong `WALKTHROUGH.md`:
   - **Mục 3 (Chi tiết theo từng tầng)**: Bổ sung/chỉnh sửa các lớp, phương thức, cấu hình DI hoặc Views vừa thêm/sửa.
   - **Mục 4 (Bảng tổng hợp tiến độ các Module)**: Cập nhật trạng thái (`Xong`, `Đủ CRUD`, v.v.) cho các module có thay đổi.
   - **Mục 5 (Các lỗi / tồn đọng hiện tại)**: Gạch bỏ hoặc xóa các lỗi đã được khắc phục; thêm tồn đọng mới nếu phát sinh.
   - **Mục 6 (Đề xuất các bước tiếp theo)**: Điều chỉnh nếu bước nào đã hoàn thành.
3. **Ghi nhật ký thay đổi (Changelog)**:
   - Nếu chưa có mục `## 7. Nhật ký thay đổi`, hãy tạo ở cuối `WALKTHROUGH.md`.
   - Thêm một mục mới (đặt mới nhất lên trên cùng trong mục 7) theo mẫu sau:

```markdown
### [YYYY-MM-DD] <Tên tính năng / bản sửa lỗi ngắn gọn>
- **Phạm vi**: <Module / Tầng liên quan, ví dụ: Category (Service, Controller, Views), Program.cs>
- **Nội dung đã làm**:
  - <Mô tả ngắn gọn từng thay đổi chính>
- **File đã thêm / sửa**:
  - `<đường dẫn tương đối tính từ thư mục gốc>`
- **Kiểm tra**: <Kết quả build/test, ví dụ: `dotnet build` thành công>
```

4. **Kiểm tra lại tính nhất quán**:
   - Đảm bảo không bị mâu thuẫn giữa bảng tiến độ (Mục 4), mục tồn đọng (Mục 5) và nhật ký thay đổi (Mục 7).
   - Giữ văn phong tiếng Việt ngắn gọn, rõ ràng, đúng tên lớp/file thực tế trong dự án.

