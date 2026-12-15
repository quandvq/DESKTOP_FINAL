# VPharma

Phần mềm quản lý nhà thuốc VPharma, viết bằng C# WinForms (.NET Framework 4.8) theo mô hình 3 lớp, dùng SQL Server.

## Cấu trúc solution

| Project | Vai trò |
|---|---|
| `VPharma.GUI` | Giao diện WinForms (các Form theo từng module) |
| `VPharma.BLL` | Xử lý nghiệp vụ, kiểm tra dữ liệu |
| `VPharma.DAL` | Truy cập dữ liệu qua `DataProvider`, chứa script SQL trong `SQL\` |
| `VPharma.DTO` | Các lớp dữ liệu truyền giữa các tầng |

Luồng gọi: GUI → BLL → DAL → SQL Server. DTO được dùng chung cho cả ba tầng.

Mỗi tầng chia thư mục theo module: `BanHang`, `BaoCao`, `HeThong`, `KhachHang`, `Kho`, `KhuyenMai`, `NhanVien`, `SanPham`.

## Yêu cầu

- Visual Studio 2022 hoặc Visual Studio Insiders (workload .NET desktop development, có thành phần Git for Windows)
- .NET Framework 4.8
- SQL Server (Express trở lên) và SQL Server Management Studio

## Cài đặt và chạy

1. Clone repo về máy (xem [Dùng Git trong Visual Studio Insiders](#dùng-git-trong-visual-studio-insiders)).
2. Tạo cơ sở dữ liệu `VPharmaDB`: mở SSMS và chạy lần lượt các script trong `VPharma.DAL\SQL\`:
   1. `01_Schema.sql`: tạo CSDL và các bảng
   2. `02_SeedData.sql`: nạp dữ liệu mẫu
   3. `03_TruyVanBaoCao.sql`: các truy vấn báo cáo

   Muốn làm lại từ đầu thì chạy `00_ResetDatabase.sql` trước (**sẽ xóa toàn bộ dữ liệu**).
3. Chép `VPharma.GUI\App.config.example` thành `VPharma.GUI\App.config`, rồi sửa `Data Source` trong chuỗi kết nối `VPharmaConn` theo SQL Server trên máy mình (ví dụ `.\SQLEXPRESS` hoặc `localhost`).
   **Không commit `App.config`**: file này đã nằm trong `.gitignore`.
4. Mở `VPharma.sln` trong Visual Studio, đặt `VPharma.GUI` làm Startup Project, rồi bấm F5.

## Dùng Git trong Visual Studio Insiders

### 1. Cài Git

Git đi kèm Visual Studio, chỉ cần bật lên trong Installer:

1. Mở **Visual Studio Installer**, ở dòng Visual Studio Insiders bấm **Modify**.
2. Sang tab **Individual components**, tìm `Git`, tick **Git for Windows**.
3. Bấm **Modify** để cài, xong thì mở lại Visual Studio.

Kiểm tra: mở **Tools → Command Line → Developer PowerShell**, gõ `git --version`. Hiện số phiên bản là được.

> Nếu muốn dùng Git ngoài Visual Studio (terminal, VS Code), cài thêm bản đầy đủ tại <https://git-scm.com/download/win>, cứ để mặc định và bấm Next.

### 2. Thiết lập lần đầu

1. **Đăng nhập GitHub**: **File → Account Settings → Add** (mục *GitHub accounts*), đăng nhập bằng tài khoản GitHub đã được mời vào repo.
2. **Tên và email** cho commit: **Tools → Options → Source Control → Git Global Settings**, điền **User name** và **Email** (nên trùng email GitHub), bấm **OK**.

   Hoặc gõ trong terminal:

   ```bash
   git config --global user.name "Ten Cua Ban"
   git config --global user.email "email@example.com"
   ```

### 3. Clone repo

1. **Git → Clone Repository...** (hoặc ở cửa sổ khởi động chọn **Clone a repository**).
2. **Repository location**: `https://github.com/quandvq/DESKTOP_FINAL.git`
3. **Path**: chọn thư mục lưu trên máy, bấm **Clone**.
4. Clone xong, mở `VPharma.sln` trong **Solution Explorer** (nếu đang ở chế độ Folder View thì bấm nút **Switch Views** và chọn `VPharma.sln`).

### 4. Tạo nhánh để làm việc

Không code thẳng trên `main`. Theo [CONTRIBUTING.md](CONTRIBUTING.md), mỗi màn hình một nhánh tách từ `develop`:

1. Góc dưới bên phải thanh trạng thái có tên nhánh hiện tại. Bấm vào, chọn `develop` để chuyển sang.
2. **Git → Pull** để lấy code mới nhất.
3. Bấm lại vào tên nhánh → **New Branch...**, đặt tên `feature/<ten-man-hinh>` (ví dụ `feature/frm-ban-hang`), **Based on** là `develop`, tick **Checkout branch**, bấm **Create**.

### 5. Commit và Push (đẩy code lên)

1. Mở cửa sổ **Git Changes**: **View → Git Changes** (hoặc `Ctrl+0, Ctrl+G`).
2. Xem danh sách file đã sửa. **Kiểm tra không có `App.config`.**
3. Bấm dấu **+** cạnh từng file (hoặc cạnh *Changes* để chọn tất cả) để đưa vào *Staged Changes*.
4. Gõ nội dung commit theo quy ước, ví dụ `feat(FrmBanHang): thêm giỏ hàng và tính tổng tiền`.
5. Bấm **Commit Staged**.
6. Bấm nút **Push** (mũi tên ↑) trên cùng cửa sổ Git Changes, hoặc **Git → Push**. Lần đầu push một nhánh mới, Visual Studio sẽ tự tạo nhánh đó trên GitHub.
7. Lên GitHub, tạo **Pull Request** từ nhánh của mình vào `develop` để người khác review.

> Có thể bấm mũi tên cạnh nút Commit và chọn **Commit Staged and Push** để làm bước 5 và 6 một lần.

### 6. Pull (kéo code mới về)

Nên pull **trước khi bắt đầu làm** và **trước khi push**:

1. Lưu hết file (`Ctrl+Shift+S`). Nếu có người sửa `.csproj` hoặc `.sln`, đóng solution trước.
2. **Git → Pull**, hoặc bấm nút **Pull** (mũi tên ↓) trong cửa sổ Git Changes.
3. Muốn lấy code mới của `develop` vào nhánh mình đang làm: **Git → Manage Branches**, chuột phải vào `origin/develop` → **Merge 'origin/develop' into '<nhánh của bạn>'**.

Các nút khác hay dùng:

| Nút | Tác dụng |
|---|---|
| **Fetch** | Chỉ kiểm tra trên GitHub có gì mới, chưa đổi code trên máy |
| **Pull** | Lấy code mới về và gộp vào nhánh hiện tại |
| **Push** | Đẩy các commit trên máy lên GitHub |
| **Sync** | Pull rồi Push liền một lượt |

### 7. Khi bị xung đột (conflict)

**Fetch không bao giờ gây conflict**: Fetch chỉ tải thông tin mới về, chưa đụng vào code trên máy. Conflict chỉ xảy ra khi **Pull** hoặc **Merge**.

#### Vì sao làm hai form khác nhau mà vẫn bị trùng dòng?

Hai form nằm ở file khác nhau nhưng vẫn dùng chung vài file. Hay gặp nhất là `VPharma.GUI.csproj`: mỗi lần thêm form, Visual Studio ghi thêm dòng vào đó. Nếu hai người cùng thêm vào một chỗ, Git không biết dòng nào đứng trước nên báo conflict:

```xml
<Compile Include="Shared\UiHelpers.cs" />
<Compile Include="BanHang\FrmBanHang.cs" />     <!-- bạn thêm -->
<Compile Include="KhachHang\FrmKhachHang.cs" /> <!-- người kia thêm, cùng chỗ -->
```

Các file khác cũng hay dính: `.sln`, `Program.cs`, các file dùng chung trong `Shared\`.

#### Cách xử lý

File bị conflict hiện trong mục *Unmerged Changes* của Git Changes:

1. Bấm đúp vào file để mở **Merge Editor**.
2. Chọn phần giữ lại:
   - **File `.csproj`, `.sln`: gần như luôn tick cả Incoming lẫn Current**, vì form của cả hai người đều cần có trong project. Kiểm tra khung **Result** có đủ dòng của cả hai và không có dòng nào lặp lại.
   - **File code `.cs`**: nếu hai người sửa cùng một hàm thì đọc kỹ rồi tick bên **Incoming** (của người khác) hoặc **Current** (của mình), có thể sửa tay ở khung **Result**.
3. Bấm **Accept Merge**, làm vậy cho từng file.
4. Đóng solution rồi mở lại, build thấy **0 lỗi** rồi mới commit và push.

Nếu Visual Studio báo không load được project, khả năng cao là `.csproj` còn sót các dòng `<<<<<<<`, `=======`, `>>>>>>>`: mở file bằng Notepad, xóa các dòng đó (giữ lại nội dung của cả hai bên) rồi mở lại solution.

Không chắc thì hỏi người viết đoạn code kia trước khi chọn, đừng xóa bừa code của người khác.

#### Cách để ít bị conflict

- **Commit trước rồi mới Pull.** Không Pull khi còn file sửa dở chưa commit.
- **Pull thường xuyên**, ví dụ mỗi sáng hoặc trước khi bắt đầu code, để mỗi lần chỉ phải xử lý ít thay đổi.
- **Mỗi người làm trên nhánh `feature/...` riêng**, conflict chỉ xuất hiện lúc merge vào `develop`, không làm hỏng code đang viết.
- **Không sửa file dùng chung** (`DataProvider`, DTO, script SQL) nếu không phụ trách Core.
- **Thêm file bằng Visual Studio** (Add → New Item / Class), không copy file thẳng vào thư mục.

## Phân công

| Thành viên | Phụ trách |
|---|---|
| _(điền tên)_ | Core: `DataProvider`, script SQL chung, DTO |
| _(điền tên)_ | _(module/màn hình)_ |

## Quy ước làm việc nhóm

Xem [CONTRIBUTING.md](CONTRIBUTING.md).
