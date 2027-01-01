Chạy test theo các bước sau.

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