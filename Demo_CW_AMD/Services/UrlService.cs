using Demo_CW_AMD.Models;

namespace Demo_CW_AMD.Services
{
    public class UrlService
    {
        //controller sẽ gọi đến class này để xử lí, sau đó sẽ trả kq ra ngoài
        private static readonly Dictionary<string, string> _urlStore = new();

        // hàm ktra URL hợp lệ
        public bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? result)
            &&(result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }

        //  hàm sinh shortcode ngẫu nhiên
        private string GenerateShortCode()
        {
            // bộ kí tự hợp lẹ: a-z, A-Z, 0-9
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();

            //sinh chuỗi 6 kí tự ngẫu nhiên
            return new string(Enumerable.Range(0, 6)
                .Select(_ => chars[random.Next(chars.Length)]).ToArray());
        }
        // hàm tạo url ngắn
        public UrlMapping CreateShortCode(string originalUrl)
        {
            //ktra hợp lệ, nếu k hợp lệ thì ném lỗi để controller xử lí
            if (!IsValidUrl(originalUrl))
            {
                throw new ArgumentException("Invalid URL format.");
            }

            //tạo 1 shortcode mới
            string code = GenerateShortCode();
            //đảm bảo shortcode chưa tồn tại trong store
            while (_urlStore.ContainsKey(code))
            {
                code = GenerateShortCode();
            }
            //lưu vào db tạm
            _urlStore[code] = originalUrl;

            //trả về object UrlMapping(model)
            return new UrlMapping
            {
                ShortCode = code,
                OriginalUrl = originalUrl,
                CreatedAt = DateTime.UtcNow
            };
        }
        // hàm lấy url gốc từ shortcode
        public string? GetOriginalUrl(string code)
        {
            //TryGetValue: nếu tìm thấy trả về url gốc, k tìm thấy trả về null
            return _urlStore.TryGetValue(code, out var originalUrl)
                ? originalUrl 
                : null;
        }
    }
}
