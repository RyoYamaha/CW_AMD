using StudentManagement.Models2;

namespace StudentManagement.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();
        // Lấy toàn bộ dữ liệu 

        Task<Student?> GetByIdAsync(int id);
        // Tìm theo id 

        Task<Student> AddAsync(Student student);
        // Thêm student mới 

        Task<Student?> UpdateAsync(Student student);
        // Sửa student 

        Task<bool> DeleteAsync(int id);
        // Xóa student
    }
}
