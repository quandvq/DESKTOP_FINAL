using System.Collections.Generic;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class DashboardBLL : BaseBLL
    {
        private readonly DashboardDAL _dal = new DashboardDAL();

        public ServiceResult<List<string>> LayQuyenTheoVaiTro(int maVaiTro)
        {
            return Try(() =>
            {
                var ds = _dal.LayQuyenTheoVaiTro(maVaiTro);
                return ServiceResult<List<string>>.Ok(ds, "Thành công");
            });
        }

        public ServiceResult<DashboardThongKeDTO> LayThongKeTongQuan()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                var data = _dal.LayThongKeTongQuan(ngayCanhBao);
                return ServiceResult<DashboardThongKeDTO>.Ok(data, "Thành công");
            });
        }

        public ServiceResult<List<DoanhThuNgayDTO>> LayDoanhThu7NgayGanNhat()
        {
            return Try(() =>
            {
                var data = _dal.LayDoanhThu7NgayGanNhat();
                return ServiceResult<List<DoanhThuNgayDTO>>.Ok(data, "Thành công");
            });
        }

        public ServiceResult<List<CanhBaoKhoDTO>> LayDanhSachCanhBaoKho()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                var data = _dal.LayDanhSachCanhBaoKho(ngayCanhBao);
                return ServiceResult<List<CanhBaoKhoDTO>>.Ok(data, "Thành công");
            });
        }
    }
}