using Microsoft.AspNetCore.Mvc;
using StudentManagement.Data;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models2;
using System.Diagnostics.Eventing.Reader;
namespace StudentManagement.Controllers { 

public class HomeController : Controller //kế thừa controller để biến cho file này trở thành 1 controller thực thụ
    {
        private readonly ApplicationDbContext _context; //khai báo 1 kho lưu trữ vĩnh viễn (tại sao ta phải khai báo dưới dạng applicationdbcontext)
        public HomeController(ApplicationDbContext context) //chuyền bản thiết kế applicationdbcontext vào tham số context
                                                               //(tuy nhiên tham số context chỉ là tạm thời 
        {
            _context = context; //lưu tham số context vào _context , để biến bản thiết kế truyền vào trong tham số là vĩnh viễn 
        }
        public async Task<IActionResult> Index() //Index vốn được đăng ký là action mặc địch, nên khi người dùng bấm vào thì nó sẽ thực hiện
            //async task là kiểu async đấy, kèm await
            
        {
            return View(await _context.Students.ToListAsync()); //thực hiện việc hiển thị toàn bộ student trong database đến view
        }
        public async Task<IActionResult> Details(int id) //action detail + tham số id người dùng nhập vào 
        {
            var student = await _context.Students.FindAsync(id); // tạo ra 1 student với giá trị student tìm theo id 
            if (student == null) return NotFound(); //nếu k có id nào tương ứng thì trả về nulll
            return View(student); // nếu không vấn đề thì trả lại student để hiển thị bên file view 
        }
        public IActionResult Create() => View(); 
        [HttpPost] //đánh dấu, những dòng code ở dưới sẽ chỉ thực hiện khi người dùng ấn submit 
        public async Task<IActionResult> Create(Student student) //tạo 1 method nhận tham số là student trong Student 
        {
            if (ModelState.IsValid) //kiểm tra xem dữ liệu người dùng gửi lên có hợp lệ hay k dựa theo các điều kiện trong student.cs
            {
                _context.Add(student); //add student mới vào 
                await _context.SaveChangesAsync(); // savechangeasync là sao 
                return RedirectToAction(nameof(Index)); // chuyển hướng về trang cũ, trang mặc địch 
            }
            return View(student); //gửi dữ liệu cho view để hiển thị 
        }
        public async Task<IActionResult> Edit(int id) //tạo 1 method có chức năng edit với tham số id (tham số này được thiết kế sẵn trong program.cs
        {
            var student = await _context.Students.FindAsync(id); //tìm id 
            if (student == null) return NotFound(); //nếu student = null thì trả về không tìm thấy 
            return View(student); //gửi lại dữ liệu về cho view 
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Student student) //edit với thuộc tính của student và id 
        {
            if (id != student.Id) return NotFound(); // nếu id khác với Id của thuộc tính student lập tức trả not found
            if (ModelState.IsValid) //nếu dữ liệu người dùng gửi về không có vấn đề gì 
            {
                _context.Update(student); //cập nhật lại dữ liệu 
                await _context.SaveChangesAsync(); // ok cái savechangeasync tôi không biết là gì
                return RedirectToAction(nameof(Index)); //về lại trang hiển thị danh sách 
            }
            return View(student); //gửi dữ liệu đã được update gửi lên view 
        }
        public async Task<IActionResult> Delete(int id) //tạo 1 method mang tên delete với tham số id từ url bên program
        {
            var student = await _context.Students.FindAsync(id); //tìm id của student đó
        
if (student == null) return NotFound(); //nếu id không tồn tại thì trả về not found 
            return View(student); //nếu tồn tại thì trả lại giá trị student về chỗ hiển thị 
        }
        [HttpPost, ActionName("Delete")] // chỉ khi người dùng ấn delete và ấn submit thì nó mới thực hiện mấy dòng dưới
        public async Task<IActionResult> DeleteConfirmed(int id)  
        {
            var student = await _context.Students.FindAsync(id); //tìm id 
            if (student != null) //student có tồn tại 
            {
                _context.Students.Remove(student); //xóa student đấy 
                await _context.SaveChangesAsync(); //không hiểu savechanges async
            }
            return RedirectToAction(nameof(Index)); //về trang hiển thị danh sách 
        }
    }
}