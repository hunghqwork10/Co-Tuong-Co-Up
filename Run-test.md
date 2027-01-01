## Chạy test theo các bước sau.

1. Dọn `dotnet` đang treo (nếu có) bằng PowerShell:
   ```powershell
   Get-Process dotnet | Stop-Process -Force
   ```

2. Chạy test từ thư mục dự án (giờ có sẵn test project `tests/Co-Tuong-Co-Up.Game.Tests`):
   - Toàn solution (build + chạy tất cả):
     ```powershell
     dotnet test Co-Tuong-Co-Up.slnx
     ```
   - Hoặc chỉ test project:
     ```powershell
     dotnet test tests/Co-Tuong-Co-Up.Game.Tests/Co-Tuong-Co-Up.Game.Tests.csproj
     ```

`dotnet test` tự build, nên không cần build trước. Kết quả mong đợi: `Passed! - Failed: 0, Passed: 6, Skipped: 0, Total: 6` (6 test xUnit). Nếu build có warning/error (bất thường), hãy dọn `dotnet` và chạy lại `dotnet build` trước.

## Cách chạy project (server + client):

**1. Server** (ASP.NET Core, listen trên `http://localhost:5002` — do `builder.WebHost.UseUrls` trong `server/Program.cs`):
```powershell
dotnet run --project server
```
Kiểm tra: mở `http://localhost:5002` → thấy `{"status":"ok"}`; API game tại `/api/games`.

**2. Client** (Blazor, mặc định listen trên `http://localhost:5050`):
```powershell
dotnet run --project client
```
Mở `http://localhost:5050`, tạo game, chọn cờ, click ô đích để di chuyển.

Lưu ý:
- Cần chạy song song cả server và client (client gọi server qua `XiangqiServer` HttpClient với base `http://localhost:5002`).
- Nếu port đã bị dùng, dọn `dotnet` trước bằng `Get-Process dotnet | Stop-Process -Force`, rồi chạy lại.
- Client có `UseHttpsRedirection()`; nếu mở bằng `http` mà bị redirect sang `https`, chạy client với `ASPNETCORE_URLS=http://localhost:5050 dotnet run --project client`.

## `dotnet watch` tự restart project khi code thay đổi. Hai trường hợp:

**1. Cài `dotnet watch`** (nếu chưa cài; từ .NET 6 SDK thường đã có sẵn):
```powershell
dotnet tool install --global dotnet-watch
```

**2. Chạy từng project với watch** (mỗi terminal riêng):
```powershell
dotnet watch run --project server
dotnet watch run --project client
```

Lưu ý:
- Server vẫn listen trên `http://localhost:5002` (do `UseUrls` trong `server/Program.cs`); client trên `http://localhost:5050`.
- Watch chỉ theo dõi thay đổi của chính project đó; nếu sửa shared file (VD: `XiangqiGame.cs` khi server rebuild ảnh hưởng client qua ref), cần restart client hoặc chạy cả hai từ solution.
- Nếu port bị chiếm, trước đó dọn `dotnet` bằng `Get-Process dotnet | Stop-Process -Force`.