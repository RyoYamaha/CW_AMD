using Microsoft.AspNetCore.Authentication.JwtBearer; // để dùng JWT
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;  // để xác thực token
using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Repositories; // thêm repo để dùng IStudentRepository
using System.Text; // để mã hóa secret key

namespace StudentManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); //gọi bản thiết kế chi tiết của webapplication với chức năng cấu hình dịch vụ các tính năng sau đó gán vào builder 
            //builder.Services.AddControllersWithViews(); //phải có dòng này ứng dụng mới có thể hiểu và triển khai phương thức model/view/controller  
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ApplicationDbContext>(options => //option như 1 tờ giấy đăng ký, đăng ký database vào applicationdbcontext 
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // cấu hình dịch vụ dbcontext với bản thiết kế applicationdbcontext và bắt buộc phải
            // sử dụng ngôn ngữ sql để có thể sử dụng với dữ liệu trong database, những dòng sau là kết nối với dữ liệu 

            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(); // ✅ sửa đúng chính tả (trước bị sai thành buider)

            builder.Services.AddAuthentication(options =>
            {   // Đây là “schema” mặc định của ứng dụng
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme; // ✅ thêm dấu ;
            })
            .AddJwtBearer(options => // bật cơ chế xác thức jwt 
            {
                options.TokenValidationParameters = new TokenValidationParameters // Tokenvalidation: bộ nguyên tắc kiểm tra token
                //đươcj tạo để có thể sử dụng mấy dòng validate 
                {
                    ValidateIssuer = true,   // Kiểm tra nguồn phát token (Issuer)
                    ValidateAudience = true, // Kiểm tra nơi nhận token (Audience)
                    ValidateLifetime = true, // Kiểm tra thời gian hết hạn
                    ValidateIssuerSigningKey = true, // Kiểm tra chữ ký (bảo mật)
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],     // lấy từ appsettings.json
                    ValidAudience = builder.Configuration["Jwt:Audience"], // lấy từ appsettings.json
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)) // mã hóa key bí mật
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build(); //sử dụng chức năng Build (thi công) của builder cùng hàng loạt các dịch vụ nó đăng kí ở trên rồi gán nó vào app


            //kiểm tra xem môi trường chạy nếu khác với dạng chạy ở development, nếu khác thì sẽ chạy dòng code ở trong nó 
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts(); // dòng này là bật HSTS (HTTP Strict Transport Security) - ép trình duyệt chỉ truy cập qua HTTPS để tăng bảo mật
            }
            else
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection(); // ✅ thêm dấu ()
            app.UseStaticFiles(); //cho phép ứng dụng (bất kỳ ứng dụng web nào dùng ASP.NET)  được chuyển các file ảnh, chữ vv đến trang web để hiển thị cho người dùng  

            app.UseRouting(); //trạm điều phối, người điều phối mỗi khi request (đọc url) được nhận về nó sẽ điều phối xem file nào được thực thi 

            app.UseAuthentication(); // ✅ thêm dấu ()
            app.UseAuthorization(); //được sử dụng để dùng authorize về sau , sau này đặt các authorize cho từng controller để người dùng được dùng tính năng nào và admin
                                    //không có nó thì mấy cái dòng phân quyền đây sẽ trở nên vô dụng 

            // app.MapControllerRoute(
            // định nghĩa công thức url để approuting có thể đọc và điều tiết đến chức năng nào của controller 
            //   name: "default",
            //    pattern: "{controller=Student}/{action=Index}/{id?}");
            //khi người dùng không gõ gì thì mặc định controller là student 
            //mặc định ở sau là hàm index và không có id 
            app.MapControllers();


            app.Run();
        }
    }
}
