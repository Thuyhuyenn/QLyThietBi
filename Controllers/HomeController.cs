using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WEB_QUANLYTHIETBI.Models;

namespace WEB_QUANLYTHIETBI.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7185/api/APIsp/";

        // -------------------------------
        // Trang chủ: hiển thị danh mục
        // -------------------------------
        public async Task<IActionResult> Index()
        {
            List<TbNhom> danhMuc = new();

            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                var response = await httpClient.GetAsync($"{_apiBaseUrl}GetDanhMuc");
                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    danhMuc = JsonConvert.DeserializeObject<List<TbNhom>>(responseData) ?? new List<TbNhom>();
                }
                else
                {
                    ViewBag.ErrorMessage = $"API trả về lỗi: {response.StatusCode}";
                }
            }
            catch (HttpRequestException ex)
            {
                ViewBag.ErrorMessage = $"Không thể kết nối tới API. Đảm bảo API đang chạy ở {_apiBaseUrl}. Lỗi: {ex.Message}";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View(danhMuc);
        }

        // --------------------------------------------
        // Trang danh sách thiết bị theo nhóm
        // --------------------------------------------
        public async Task<IActionResult> DanhSachThietBi(int? manhom)
        {
            List<TbThietbi> danhSachThietBi = new();
            List<TbNhom> danhMuc = new();

            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                // Lấy danh mục trước (luôn cần để hiển thị menu)
                var responseDM = await httpClient.GetAsync($"{_apiBaseUrl}GetDanhMuc");
                if (responseDM.IsSuccessStatusCode)
                {
                    var responseDataDM = await responseDM.Content.ReadAsStringAsync();
                    danhMuc = JsonConvert.DeserializeObject<List<TbNhom>>(responseDataDM) ?? new List<TbNhom>();
                }

                // Lấy danh sách thiết bị nếu có manhom
                if (manhom.HasValue)
                {
                    var response = await httpClient.GetAsync($"{_apiBaseUrl}GetSanPhamByDanhMuc?manhom={manhom}");
                    if (response.IsSuccessStatusCode)
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        danhSachThietBi = JsonConvert.DeserializeObject<List<TbThietbi>>(responseData) ?? new List<TbThietbi>();
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Không tìm thấy sản phẩm trong nhóm này. API: {response.StatusCode}";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ViewBag.ErrorMessage = $"Không thể kết nối tới API. Đảm bảo API đang chạy ở {_apiBaseUrl}. Lỗi: {ex.Message}";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            ViewBag.DanhMuc = danhMuc;
            ViewBag.ManhomHienTai = manhom;

            return View(danhSachThietBi);
        }

        // --------------------------------------------
        // Trang chi tiết thiết bị
        // --------------------------------------------
        public async Task<IActionResult> ChiTietThietBi(int? id)
        {
            if (id == null)
            {
                ViewBag.ErrorMessage = "ID thiết bị không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            TbThietbi? thietBi = null;
            List<TbNhom> danhMuc = new();

            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                // Lấy danh mục
                var responseDM = await httpClient.GetAsync($"{_apiBaseUrl}GetDanhMuc");
                if (responseDM.IsSuccessStatusCode)
                {
                    var responseDataDM = await responseDM.Content.ReadAsStringAsync();
                    danhMuc = JsonConvert.DeserializeObject<List<TbNhom>>(responseDataDM) ?? new List<TbNhom>();
                }

                // Lấy chi tiết thiết bị
                string apiUrl = $"{_apiBaseUrl}GetSanPhamChiTiet?id={id}";

                // Debug log
                System.Diagnostics.Debug.WriteLine($"=== Chi Tiết Thiết Bị ===");
                System.Diagnostics.Debug.WriteLine($"API URL: {apiUrl}");

                var response = await httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    thietBi = JsonConvert.DeserializeObject<TbThietbi>(responseContent);

                    if (thietBi == null)
                    {
                        ViewBag.ErrorMessage = "Không thể đọc dữ liệu thiết bị từ API.";
                        System.Diagnostics.Debug.WriteLine("Deserialization returned null");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Thiết bị tìm thấy: {thietBi.Tenthietbi}");
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = $"Không tìm thấy thiết bị (ID: {id}). API trả về: {response.StatusCode} - {responseContent}";
                    System.Diagnostics.Debug.WriteLine($"API Error: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                ViewBag.ErrorMessage = $"Không thể kết nối tới API. Đảm bảo API đang chạy ở {_apiBaseUrl}. Lỗi: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"HttpRequestException: {ex}");
            }
            catch (TaskCanceledException ex)
            {
                ViewBag.ErrorMessage = $"Timeout khi gọi API (quá 30 giây). Lỗi: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"TaskCanceledException: {ex}");
            }
            catch (JsonException ex)
            {
                ViewBag.ErrorMessage = $"Lỗi khi đọc dữ liệu JSON từ API. Lỗi: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"JsonException: {ex}");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi không xác định: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            ViewBag.DanhMuc = danhMuc;
            return View(thietBi);
        }

        // --------------------------------------------
        // Action test kết nối API (để debug)
        // --------------------------------------------
        public async Task<IActionResult> TestConnection()
        {
            var results = new System.Text.StringBuilder();
            results.AppendLine("=== TEST KẾT NỐI API ===");
            results.AppendLine($"API Base URL: {_apiBaseUrl}");
            results.AppendLine();

            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                // Test 1: GetDanhMuc
                results.AppendLine("--- Test 1: GetDanhMuc ---");
                var url1 = $"{_apiBaseUrl}GetDanhMuc";
                results.AppendLine($"URL: {url1}");

                var response1 = await httpClient.GetAsync(url1);
                results.AppendLine($"Status: {response1.StatusCode}");

                var content1 = await response1.Content.ReadAsStringAsync();
                results.AppendLine($"Content Length: {content1.Length}");
                results.AppendLine($"Content: {content1.Substring(0, Math.Min(500, content1.Length))}...");
                results.AppendLine();

                // Test 2: GetAllsanpham
                results.AppendLine("--- Test 2: GetAllsanpham ---");
                var url2 = $"{_apiBaseUrl}GetAllsanpham";
                results.AppendLine($"URL: {url2}");

                var response2 = await httpClient.GetAsync(url2);
                results.AppendLine($"Status: {response2.StatusCode}");

                var content2 = await response2.Content.ReadAsStringAsync();
                results.AppendLine($"Content Length: {content2.Length}");
                results.AppendLine($"Content: {content2.Substring(0, Math.Min(500, content2.Length))}...");
                results.AppendLine();

                // Test 3: GetSanPhamChiTiet với id=1
                results.AppendLine("--- Test 3: GetSanPhamChiTiet (id=1) ---");
                var url3 = $"{_apiBaseUrl}GetSanPhamChiTiet?id=1";
                results.AppendLine($"URL: {url3}");

                var response3 = await httpClient.GetAsync(url3);
                results.AppendLine($"Status: {response3.StatusCode}");

                var content3 = await response3.Content.ReadAsStringAsync();
                results.AppendLine($"Content: {content3}");
                results.AppendLine();

                results.AppendLine("=== TẤT CẢ TESTS HOÀN THÀNH ===");
            }
            catch (HttpRequestException ex)
            {
                results.AppendLine($"ERROR (HttpRequestException): {ex.Message}");
                results.AppendLine($"Stack Trace: {ex.StackTrace}");
            }
            catch (Exception ex)
            {
                results.AppendLine($"ERROR: {ex.Message}");
                results.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(results.ToString(), "text/plain; charset=utf-8");
        }
    }
}