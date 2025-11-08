using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Data;
using StudentManagement.DTOs.UserDtos;
using StudentManagement.Models2;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;
using BC = BCrypt.Net.BCrypt; // Alias for BCrypt

namespace StudentManagement.Controllers.Api
{
    [Route("api/[controller]")] //có nghĩa là mọi request bắt đầu bằng api/ + tên controller 
    //nó là đường dẫn url pattern biết khi người dùng gọi /api/auth 
    [ApiController] //
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration) //đây được gọi là hàm khởi tạo,
                                                                                          //có chức năng chuyển bản thiết kế của applicationdbcontext và iconfiguration vào context và configuration từ tạm thời 
                                                                                          //trở thành vĩnh viễn ( tức là dữ liệu bản thiết kế sẽ không lưu vào database  sau khi người dùng crud xong 
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")] //tạo 1 endpoint cho url , mang tên register để có thể sử dụng controller Register, khi người dùng ấn post thì hàm controller dưới có thể sử dụng được 
        public async Task<IActionResult> Register(UserRegisterDto registerDto) // userregisterdto tạo bản thiết kế rồi chuyền vào tham số 
                                                                               //tham số đấy đã chứa bản thiết kế, lúc này người dùng nhập dữ liệu , rồi dữ liệu sẽ được chuyền thẳng vào tham số đấy 
        {
            // lấy toàn bộ dữ liệu từ bảng user rồi so sánh với dữ liệu người dùng 
            if (await _context.Users.AnyAsync(u => u.UserName == registerDto.Username))
            {
                return BadRequest("Username already exists");
            }

            // mã hóa mật khẩu trước khi lưu vào database 
            string passwordHash = BC.HashPassword(registerDto.Password);

            var user = new User //tạo 1 user mới với bản thiết kế của User
            {
                UserName = registerDto.Username,
                PasswordHash = passwordHash
            };

            _context.Users.Add(user); // lưu lại dữ liệu trên vào bảng User (database) 
            await _context.SaveChangesAsync(); //lưu toàn bộ các setup trên vào database 

            return StatusCode(201, "User registered successfully.");
        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenDto>> Login (UserLoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync( u => u.UserName == loginDto.Username);
            if (user == null || !BC.Verify(loginDto.Password, user.PasswordHash))
            { //BC là viết tắt của thư viện bcrypt
                //dòng đấy có nghĩa là so sánh mật khẩu trong logindto có khớp với password hash k, nếu k thì trả lại dòng dưới 
                return Unauthorized("Invalid username or password.");
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            // JwtSecurityTokenHandler có chức năng đọc và giải mã token 
            // dòng này có nghĩa là tạo 1 máy phát token mới, gán vào tokenHandler để có thể dùng ở các bước sau 

            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!);
            // dòng này đọc "SecretKey" từ appsettings.json, chuyển nó thành dạng byte để dùng khi ký token

            var claims = new List<Claim>()  //tạo claim để đưa dữ liệu người dùng vào token
            {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // tạo id riêng cho token 
            new Claim(JwtRegisteredClaimNames.Sub, user.UserName), // đặt "subject" của token bằng username của người dùng để dễ phân biệt 
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // lưu id người dùng từ database vào token
            new Claim(ClaimTypes.Name, user.UserName) // lưu tên người dùng vào token 
             };

            var tokenDescriptor = new SecurityTokenDescriptor // bản thiết kế token, lấy dữ liệu từ claims phía trên  
            {
                Subject = new ClaimsIdentity(claims), // gắn danh sách claims vào token
                Expires = DateTime.UtcNow.AddHours(1), // thời gian hết hạn token là 1 tiếng
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), // gắn secret key vào để ký token
                    SecurityAlgorithms.HmacSha256Signature) // thuật toán ký (không thể giả mạo được)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor); //tạo token 
            var tokenString = tokenHandler.WriteToken(token); //lấy token đang ở dạng object biến thành chuỗi văn bản thông qua writetoken
            return Ok(new TokenDto { Token = tokenString, Expiration = token.ValidTo });


        }
    }
}