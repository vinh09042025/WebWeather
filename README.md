# 🌦️ WebWeather — Ứng dụng Tra cứu Thời tiết

Ứng dụng web tra cứu thời tiết theo thành phố, hiển thị thông tin nhiệt độ, độ ẩm, trạng thái thời tiết và đưa ra **gợi ý thông minh** bằng tiếng Việt dựa trên điều kiện thời tiết hiện tại.

## Tính năng chính

- **Tra cứu thời tiết** — Nhập tên thành phố để xem nhiệt độ, độ ẩm, trạng thái và icon thời tiết (dữ liệu từ OpenWeatherMap API)
- **Gợi ý thông minh** — Tự động đưa ra lời khuyên dựa trên điều kiện thời tiết:
  - Trời mưa → "Nhớ mang ô"
  - Nhiệt độ < 10°C → "Mặc áo khoác dày"
  - Nhiệt độ > 30°C → "Uống nhiều nước"
  - Nhiều mây → "Thời tiết dễ chịu"
- **Lịch sử tìm kiếm** — Lưu lại 20 lần tra cứu gần nhất (tên thành phố, nhiệt độ, trạng thái, thời gian)
- **Giao diện tiếng Việt** — Toàn bộ UI hiển thị bằng tiếng Việt, giao diện thân thiện

## Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Framework | ASP.NET Core Razor Pages (.NET 10) |
| Ngôn ngữ | C# |
| Database | SQLite (Entity Framework Core 9.0) |
| API thời tiết | OpenWeatherMap API |
| Frontend | Bootstrap 5, Bootstrap Icons, jQuery |

## Cấu trúc dự án

```
WebWeather/
├── Models/
│   ├── WeatherResponse.cs        # DTO ánh xạ dữ liệu từ OpenWeatherMap API
│   ├── CitySearchHistory.cs      # Entity lưu lịch sử tìm kiếm
│   ├── Recommendation.cs         # Logic gợi ý dựa trên thời tiết
│   └── UserPreference.cs         # Entity tùy chọn người dùng
├── Data/
│   └── ApplicationDbContext.cs   # EF Core DbContext
├── Services/
│   ├── IWeatherService.cs        # Interface service thời tiết
│   └── WeatherService.cs         # Gọi OpenWeatherMap API
├── Pages/
│   ├── Index.cshtml              # Trang chính: tra cứu thời tiết
│   ├── History.cshtml            # Trang lịch sử tìm kiếm
│   └── Shared/
│       └── _Layout.cshtml        # Layout chung (navbar, footer)
└── wwwroot/                      # Static files (CSS, JS, thư viện)
```

## Yêu cầu

- [.NET 10 SDK](https://dotnet.microsoft.com/download) trở lên
- API Key từ [OpenWeatherMap](https://openweathermap.org/api)

## Cài đặt và chạy

1. **Clone dự án**
   ```bash
   git clone <repository-url>
   cd WebWeather
   ```

2. **Cấu hình API Key**

   Mở file `WebWeather/appsettings.json` và cập nhật API Key của bạn:
   ```json
   {
     "OpenWeatherMap": {
       "ApiKey": "YOUR_API_KEY_HERE"
     }
   }
   ```

3. **Chạy ứng dụng**
   ```bash
   cd WebWeather
   dotnet run
   ```

4. **Truy cập**

   Mở trình duyệt và truy cập: `http://localhost:5164`

## Ảnh minh họa

> _Thêm ảnh chụp màn hình ứng dụng tại đây_

## Giấy phép

Dự án được phát triển cho mục đích học tập và nghiên cứu.
