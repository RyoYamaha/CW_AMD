using Demo_CW_AMD.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo_CW_AMD.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UrlController : ControllerBase
    {
        //khởi tạo service thủ công để xử lí logic
        private readonly UrlService _urlService;
        public UrlController()
        {
            _urlService = new UrlService();
        }

        //Post /api/url/shorten
        [HttpPost("shorten")]
        public IActionResult ShortenUrl([FromBody] string originalUrl)
        {
            try
            {
                // gọi service để tạo url ngắn và lưu vào db tạm
                var urlMapping = _urlService.CreateShortCode(originalUrl);

                //tạo short url đầy đủ (ví dụ: http://localhost:5000/abc123) và host hiện tại từ request
                var shortUrl = $"{Request.Scheme}://{Request.Host}/{urlMapping.ShortCode}";
                return Ok(new {shortUrl});
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        //Get /api/url/{shortCode}
        [HttpGet("{shortCode}")]
        public IActionResult RedirectToOriginal(string shortCode)
        {
            //lấy url gốc từ service (k thấy thì trả về null)
            var original = _urlService.GetOriginalUrl(shortCode);
            if (original == null)
            {
                // k thấy -> trả về 404
                return NotFound(new { message = "Short URL not found." });
            }
            // tìm thấy -> show url gốc
            return Ok(new { shortCode, originalUrl = original });
        }

    }
}
