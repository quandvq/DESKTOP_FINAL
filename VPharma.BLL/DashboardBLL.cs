using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class DashboardBLL : BaseBLL
    {
        public const int MAU_DO = 1;
        public const int MAU_CAM = 2;
        public const int MAU_VANG = 3;
        public const int NGAY_HAN_GAP = 30;

        private readonly DashboardDAL _dal = new DashboardDAL();

        public string LayThongTinKetNoi()
        {
            return _dal.LayThongTinKetNoi();
        }

        public ServiceResult<List<string>> LayQuyenTheoVaiTro(int maVaiTro)
        {
            return Try(() => ServiceResult<List<string>>.Ok(_dal.LayQuyenTheoVaiTro(maVaiTro), "Thành công"));
        }

        public ServiceResult<DashboardThongKeDTO> LayThongKeTongQuan()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                var tk = _dal.LayDuLieuThongKeTho(DateTime.Today, ngayCanhBao);

                if (tk.DoanhThuHomQua > 0)
                    tk.PhanTramSoVoiHomQua = (double)((tk.DoanhThuHomNay - tk.DoanhThuHomQua) / tk.DoanhThuHomQua * 100);
                else
                    tk.PhanTramSoVoiHomQua = tk.DoanhThuHomNay > 0 ? 100 : 0;

                return ServiceResult<DashboardThongKeDTO>.Ok(tk, "Thành công");
            });
        }

        public ServiceResult<List<DoanhThuNgayDTO>> LayDoanhThu7NgayGanNhat()
        {
            return Try(() =>
            {
                DateTime homNay = DateTime.Today;
                var map = _dal.LayDoanhThu7NgayTho(homNay);
                var ds = new List<DoanhThuNgayDTO>();

                for (int i = 6; i >= 0; i--)
                {
                    DateTime ngay = homNay.AddDays(-i);
                    ds.Add(new DoanhThuNgayDTO
                    {
                        Ngay = ngay,
                        ThuHienThi = DoiThuTiengViet(ngay.DayOfWeek),
                        DoanhThu = map.ContainsKey(ngay) ? map[ngay] : 0
                    });
                }

                return ServiceResult<List<DoanhThuNgayDTO>>.Ok(ds, "Thành công");
            });
        }

        public ServiceResult<List<CanhBaoKhoDTO>> LayDanhSachCanhBaoKho()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                int hanGap = Math.Min(NGAY_HAN_GAP, ngayCanhBao);
                var ds = _dal.LayDuLieuCanhBaoTho(DateTime.Today, ngayCanhBao);

                foreach (var item in ds)
                {
                    if (item.LoaiCanhBao == "HET_HAN")
                    {
                        item.TrangThaiCanhBao = "Đã hết hạn";
                        item.MauCanhBao = MAU_DO;
                    }
                    else if (item.LoaiCanhBao == "SAP_HET_HAN")
                    {
                        item.TrangThaiCanhBao = "Còn " + item.SoNgayConLai + " ngày";
                        item.MauCanhBao = item.SoNgayConLai <= hanGap ? MAU_CAM : MAU_VANG;
                    }
                    else
                    {
                        item.TrangThaiCanhBao = item.SoLuongTon == 0
                            ? "Hết hàng"
                            : "Sắp hết hàng (tối thiểu " + item.MucTonToiThieu + ")";
                        item.MauCanhBao = item.SoLuongTon == 0 ? MAU_DO : MAU_CAM;
                    }
                }

                // Đỏ trước -> Cam -> Vàng; cùng màu thì lô có hạn gần nhất lên trước (null xuống sau)
                var ketQua = ds
                    .OrderBy(x => x.MauCanhBao)
                    .ThenBy(x => x.HanSuDung ?? DateTime.MaxValue)
                    .Take(15)
                    .ToList();

                return ServiceResult<List<CanhBaoKhoDTO>>.Ok(ketQua, "Thành công");
            });
        }

        private string DoiThuTiengViet(DayOfWeek thu)
        {
            switch (thu)
            {
                case DayOfWeek.Monday: return "T2";
                case DayOfWeek.Tuesday: return "T3";
                case DayOfWeek.Wednesday: return "T4";
                case DayOfWeek.Thursday: return "T5";
                case DayOfWeek.Friday: return "T6";
                case DayOfWeek.Saturday: return "T7";
                default: return "CN";
            }
        }
    }
}