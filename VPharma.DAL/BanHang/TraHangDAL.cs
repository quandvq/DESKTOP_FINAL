using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Linq;
using System.Linq;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class TraHangDAL
    {
        private static VPharmaDataContext TaoContext()
        {
            return new VPharmaDataContext(
                ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString);
        }

        public string LayThamSo(string maThamSo, string macDinh)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                string giaTri = (from t in db.ThamSoHeThongs
                                 where t.MaThamSo == maThamSo
                                 select t.GiaTri).FirstOrDefault();
                return giaTri ?? macDinh;
            }
        }

 

        public HoaDonTraDTO LayHoaDon(string soHoaDon)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                HoaDon hd = (from h in db.HoaDons
                             where h.SoHoaDon == soHoaDon
                             select h).SingleOrDefault<HoaDon>(); 

                if (hd == null) return null;

                string tenKhach = "Khách lẻ";
                if (hd.MaKhachHang != null)
                {
                    tenKhach = (from k in db.KhachHangs
                                where k.MaKhachHang == hd.MaKhachHang
                                select k.HoTen).Single();
                }

                return new HoaDonTraDTO
                {
                    MaHoaDon = hd.MaHoaDon,
                    SoHoaDon = hd.SoHoaDon,
                    NgayLap = hd.NgayLap,
                    MaKhachHang = hd.MaKhachHang,
                    TenKhachHang = tenKhach,
                    TrangThai = hd.TrangThai
                };
            }
        }

        public List<ChiTietTraDTO> LayChiTiet(int maHoaDon)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from ct in db.ChiTietHoaDons
                            join l in db.LoHangs on ct.MaLo equals l.MaLo
                            join s in db.SanPhams on l.MaSanPham equals s.MaSanPham
                            where ct.MaHoaDon == maHoaDon
                            orderby ct.MaCTHD
                            select new
                            {
                                ct.MaCTHD,
                                ct.MaLo,
                                s.TenSanPham,
                                s.LaThuocKeDon,
                                ct.SoLuong,
                                ct.SoLuongDaTra,
                                ThanhTien = ct.SoLuong * ct.DonGia - ((decimal?)ct.TienGiam ?? 0)
                            };
                var dsDong = query.ToList();

                decimal tongCacDong = dsDong.Sum(d => d.ThanhTien);
                decimal khachDaTra = (from h in db.HoaDons
                                      where h.MaHoaDon == maHoaDon
                                      select h.TongThanhToan).Single();

                List<ChiTietTraDTO> ketQua = new List<ChiTietTraDTO>();
                foreach (var d in dsDong)
                {
                    
                    decimal tienThucTra = 0;
                    if (tongCacDong > 0)
                        tienThucTra = d.ThanhTien * khachDaTra / tongCacDong;

                    ketQua.Add(new ChiTietTraDTO
                    {
                        MaCTHD = d.MaCTHD,
                        MaLo = d.MaLo,
                        TenSanPham = d.TenSanPham,
                        KeDon = d.LaThuocKeDon,
                        DaMua = d.SoLuong,
                        DaTra = d.SoLuongDaTra,
                        DonGiaHoan = Math.Round(tienThucTra / d.SoLuong, 4)
                    });
                }
                return ketQua;
            }
        }

       

        public string LuuPhieuTra(HoaDonTraDTO hd, List<ChiTietTraDTO> dsTra, string lyDo,
                                  decimal tongTienHoan, int diemThuHoi, int maNhanVien, string tinhTrangNguyenVen)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                PhieuTraHang phieu = new PhieuTraHang();
                phieu.SoPhieu = TaoSoPhieu(db);
                phieu.MaHoaDon = hd.MaHoaDon;
                phieu.MaNhanVien = maNhanVien;
                phieu.NgayTra = DateTime.Now;
                phieu.TongTienHoan = tongTienHoan;
                phieu.DiemThuHoi = diemThuHoi;
                phieu.LyDo = lyDo;

                foreach (ChiTietTraDTO dong in dsTra)
                {
                    bool nguyenVen = dong.TinhTrang == tinhTrangNguyenVen;

                    ChiTietTraHang chiTiet = new ChiTietTraHang();
                    chiTiet.MaCTHD = dong.MaCTHD;
                    chiTiet.SoLuongTra = dong.SoLuongTra;
                    chiTiet.TienHoan = dong.TienHoan;
                    chiTiet.TinhTrangHang = dong.TinhTrang;
                    chiTiet.DaNhapLaiKho = nguyenVen;
                    phieu.ChiTietTraHangs.Add(chiTiet);

                    TangSoLuongDaTra(db, dong);
                    if (nguyenVen) CongTon(db, dong.MaLo, dong.SoLuongTra);
                }

                if (hd.MaKhachHang != null) TruDiem(db, hd.MaKhachHang.Value, diemThuHoi);

                db.PhieuTraHangs.InsertOnSubmit(phieu);
                try
                {
                    db.SubmitChanges(); 
                }
                catch (ChangeConflictException)
                {
                    throw new InvalidOperationException("Dữ liệu vừa được thay đổi ở nơi khác. Hãy tra cứu lại hóa đơn.");
                }
                return phieu.SoPhieu;
            }
        }

        private static string TaoSoPhieu(VPharmaDataContext db)
        {
            if (!db.PhieuTraHangs.Any())
                return "TH00001";

            string soLonNhat = db.PhieuTraHangs.Max(p => p.SoPhieu);
            int so = int.Parse(soLonNhat.Substring(2)); 
            return "TH" + (so + 1).ToString("D5");
        }

        private static void TangSoLuongDaTra(VPharmaDataContext db, ChiTietTraDTO dong)
        {
            ChiTietHoaDon ct = (from c in db.ChiTietHoaDons
                                where c.MaCTHD == dong.MaCTHD
                                select c).Single<ChiTietHoaDon>();

            if (ct.SoLuongDaTra + dong.SoLuongTra > ct.SoLuong)
                throw new InvalidOperationException("Số lượng trả của \"" + dong.TenSanPham + "\" vượt quá số đã mua.");

            ct.SoLuongDaTra += dong.SoLuongTra;
        }

        private static void CongTon(VPharmaDataContext db, int maLo, int soLuong)
        {
            LoHang lo = (from l in db.LoHangs
                         where l.MaLo == maLo
                         select l).Single<LoHang>();

            lo.SoLuongTon += soLuong;
        }

        private static void TruDiem(VPharmaDataContext db, int maKhachHang, int diem)
        {
            KhachHang kh = (from k in db.KhachHangs
                            where k.MaKhachHang == maKhachHang
                            select k).Single<KhachHang>();

            kh.DiemTichLuy = Math.Max(0, kh.DiemTichLuy - diem); 
        }
    }
}
