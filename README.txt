HUONG DAN CHAY WEBSITE TIN TUC MVC CO DANG NHAP / DANG KY / SQL SERVER

1. Giai nen file NewsMvcLogin.zip.
2. Mo Visual Studio 2022 hoac 2026.
3. Chon Open a project or solution.
4. Mo file NewsMvcLogin.csproj.
5. Kiem tra chuoi ket noi trong appsettings.json:
   "Server=.;Database=NewsMvcLoginDb;Trusted_Connection=True;TrustServerCertificate=True;"

Neu may ban dung SQL Server Express, doi thanh:
   "Server=.\\SQLEXPRESS;Database=NewsMvcLoginDb;Trusted_Connection=True;TrustServerCertificate=True;"

6. Mo Tools > NuGet Package Manager > Package Manager Console.
7. Chay 2 lenh:
   Add-Migration InitialCreate
   Update-Database

8. Nhan Ctrl + F5 de chay website.
9. Vao Dang ky de tao tai khoan, sau do Dang nhap.

CAC PHAN QUAN TRONG CAN HIEU
- Models/UserAccount.cs: bang Users trong database.
- Models/RegisterViewModel.cs: du lieu form dang ky.
- Models/LoginViewModel.cs: du lieu form dang nhap.
- Data/AppDbContext.cs: ket noi Entity Framework Core voi SQL Server.
- Controllers/AccountController.cs: xu ly dang ky, dang nhap, dang xuat.
- Program.cs: cau hinh DbContext, Cookie Authentication.
- Views/Account/Register.cshtml: giao dien dang ky.
- Views/Account/Login.cshtml: giao dien dang nhap.

BAO MAT CO BAN
- Mat khau duoc hash bang PasswordHasher, khong luu plain text.
- Form co ValidateAntiForgeryToken chong CSRF co ban.
- Co validation cho email, mat khau va xac nhan mat khau.
- Trang Details yeu cau dang nhap bang [Authorize].
