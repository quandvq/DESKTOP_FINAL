# Quy ước làm việc nhóm VPharma

## 1. Nhánh

| Nhánh | Mục đích |
|---|---|
| `main` | Luôn build được và demo được |
| `develop` | Nhánh tích hợp, mọi tính năng được merge vào đây trước |
| `feature/<ten-man-hinh>` | Mỗi màn hình một nhánh, tách ra từ `develop` (ví dụ `feature/frm-ban-hang`) |

```bash
git checkout develop
git pull
git checkout -b feature/frm-ban-hang
```

## 2. Commit

Định dạng:

```
<loai>(<TenForm>): <mô tả tiếng Việt, bắt đầu bằng động từ>
```

Loại:

| Loại | Dùng khi |
|---|---|
| `feat` | Thêm chức năng |
| `fix` | Sửa lỗi |
| `refactor` | Sửa lại code, không đổi chức năng |
| `style` | Sửa giao diện, định dạng code |
| `docs` | Sửa tài liệu |
| `chore` | Cấu hình, việc lặt vặt |
| `db` | Thay đổi script SQL hoặc CSDL |

Ví dụ:

```
feat(FrmBanHang): thêm giỏ hàng và tính tổng tiền
fix(FrmDangNhap): sửa lỗi không báo khi sai mật khẩu
```

Phần dùng chung thì dùng các scope `Core`, `DataProvider`, `DTO`, `SQL`. Ví dụ: `db(SQL): thêm bảng KhuyenMai`.

Quy tắc:

- Mỗi commit chỉ chứa thay đổi của **một màn hình**: Form và các file BLL, DAL, DTO đi kèm. Không gom nhiều màn hình vào một commit.
- Trước khi commit:
  - Build solution **0 lỗi**.
  - Kiểm tra **không có `App.config`** trong danh sách file sắp commit.

## 3. Merge

- Merge `feature/*` vào `develop` qua **Pull Request**, cần **ít nhất 1 người review**.
- Chỉ merge `develop` vào `main` khi đã **demo được**.

## 4. Phần dùng chung

`DataProvider`, các script SQL chung (`VPharma.DAL\SQL\`) và các lớp DTO **chỉ người phụ trách Core được sửa** (xem bảng phân công trong README). Cần thay đổi thì báo người phụ trách.

### Giao diện (ThemeManager)

Toàn bộ màu, font và style nằm trong `VPharma.GUI\Shared\Themes\ThemeManager.cs`. **Không tự đặt màu, font trong từng form.**

- Form nghiệp vụ kế thừa `ModuleFormBase`: theme chung được áp tự động khi form mở (mọi nút về kiểu Secondary). Tô nút chính và nút nguy hiểm bằng cách ghi đè `ApplyTheme()`:

  ```csharp
  protected override void ApplyTheme()
  {
      ThemeManager.StyleButton(btnLuu, ThemeManager.ButtonKind.Primary);
      ThemeManager.StyleButton(btnXoa, ThemeManager.ButtonKind.Danger);
  }
  ```

  **Không gọi `StyleButton` trong constructor**: theme chung áp sau constructor sẽ đưa nút về kiểu Secondary.
- `FrmDangNhap`, `FrmDoiMatKhau` (không kế thừa `ModuleFormBase`): trong constructor, sau `InitializeComponent()`, gọi `ThemeManager.ApplyForm(this)` rồi mới `StyleButton`. Trong Designer đặt Font của form là **Segoe UI 10** để form không bị co giãn khi chạy.
- `FrmChinh`: gọi `ThemeManager.StyleMenuButton(btn, true)` cho mục đang mở và `false` cho các mục còn lại mỗi khi mở form con.
- Dashboard: `ThemeManager.StyleKpiCard(pnlThe, lblTieuDe, lblGiaTri)`.
- Nhãn trạng thái: `ThemeManager.StyleStatus(lblTrangThai, AppConstants.TrangThaiDaThanhToan)`. Dùng hằng số trong `AppConstants`, không gõ tay chuỗi trạng thái. Trạng thái mới thì báo người phụ trách Core thêm vào `AppConstants`.
- `ApplyForm` đặt bảng thành không thêm dòng, chọn một dòng, cột giãn hết bề ngang. Bảng nào cần khác thì đặt lại trong `ApplyTheme()`.

## 5. Kéo code và đổi nhánh

- Lưu hết file trước khi `pull` hoặc đổi nhánh.
- Nếu thay đổi có đụng tới file `.csproj` hoặc `.sln`, hãy **đóng solution trong Visual Studio** trước khi `pull` hoặc đổi nhánh, rồi mở lại sau đó.
- Khi thêm file mới, hãy thêm bằng Visual Studio (Add → New Item / Class) để file được ghi vào `.csproj`. Nếu không, máy khác sẽ không build được.
