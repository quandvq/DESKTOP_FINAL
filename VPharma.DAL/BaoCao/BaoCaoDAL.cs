using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class BaoCaoDAL
    {
        private static VPharmaDataContext TaoContext()
        {
            return new VPharmaDataContext(
                ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString);
        }

       
        public List<DoanhThuDTO> LayBanHang(DateTime tu, DateTime truocNgay, string trangThai)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from h in db.HoaDons
                            where h.NgayLap >= tu && h.NgayLap < truocNgay && h.TrangThai == trangThai
                            group h by h.NgayLap.Date into g
                            select new DoanhThuDTO
                            {
                                Ngay = g.Key,
                                SoHoaDon = g.Count(),
                                DoanhThu = g.Sum(x => x.TongThanhToan)
                            };
                return query.ToList();
            }
        }

     
        public List<DoanhThuDTO> LayTraHang(DateTime tu, DateTime truocNgay)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from p in db.PhieuTraHangs
                            where p.NgayTra >= tu && p.NgayTra < truocNgay
                            group p by p.NgayTra.Date into g
                            select new DoanhThuDTO
                            {
                                Ngay = g.Key,
                                TraHang = g.Sum(x => x.TongTienHoan)
                            };
                return query.ToList();
            }
        }

        public List<BaoCaoNhanVienDTO> LayTheoNhanVien(DateTime tu, DateTime truocNgay, string trangThai)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from h in db.HoaDons
                            join nv in db.NhanViens on h.MaNhanVien equals nv.MaNhanVien
                            where h.NgayLap >= tu && h.NgayLap < truocNgay && h.TrangThai == trangThai
                            group h by new { nv.MaNhanVien, nv.HoTen } into g
                            orderby g.Sum(x => x.TongThanhToan) descending
                            select new BaoCaoNhanVienDTO
                            {
                                TenNhanVien = g.Key.HoTen,
                                SoHoaDon = g.Count(),
                                DoanhThu = g.Sum(x => x.TongThanhToan)
                            };
                return query.ToList();
            }
        }

        
        public List<BaoCaoBanChayDTO> LayBanChay(DateTime tu, DateTime truocNgay, string trangThai)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from ct in db.ChiTietHoaDons
                            join h in db.HoaDons on ct.MaHoaDon equals h.MaHoaDon
                            join l in db.LoHangs on ct.MaLo equals l.MaLo
                            join s in db.SanPhams on l.MaSanPham equals s.MaSanPham
                            where h.NgayLap >= tu && h.NgayLap < truocNgay && h.TrangThai == trangThai
                            group ct by new { s.MaSanPham, s.TenSanPham } into g
                            orderby g.Sum(x => x.SoLuong - x.SoLuongDaTra) descending
                            select new BaoCaoBanChayDTO
                            {
                                TenSanPham = g.Key.TenSanPham,
                                SoLuongBan = g.Sum(x => x.SoLuong - x.SoLuongDaTra),
                                DoanhThu = g.Sum(x => (x.SoLuong - x.SoLuongDaTra) * x.DonGia)
                            };
                return query.Take(20).ToList();
            }
        }

        public List<BaoCaoTonKhoDTO> LayTonKho()
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from l in db.LoHangs
                            join s in db.SanPhams on l.MaSanPham equals s.MaSanPham
                            where l.SoLuongTon > 0
                            orderby l.HanSuDung
                            select new BaoCaoTonKhoDTO
                            {
                                TenSanPham = s.TenSanPham,
                                SoLo = l.SoLo,
                                HanSuDung = l.HanSuDung,
                                SoLuongTon = l.SoLuongTon,
                                GiaTri = l.SoLuongTon * l.GiaNhap
                            };
                return query.ToList();
            }
        }

        public List<BaoCaoNhapHangDTO> LayNhapHang(DateTime tu, DateTime truocNgay)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                var query = from p in db.PhieuNhaps
                            join n in db.NhaCungCaps on p.MaNCC equals n.MaNCC
                            where p.NgayNhap >= tu && p.NgayNhap < truocNgay
                            group p by new { n.MaNCC, n.TenNCC } into g
                            orderby g.Sum(x => x.TongTien) descending
                            select new BaoCaoNhapHangDTO
                            {
                                TenNCC = g.Key.TenNCC,
                                SoPhieu = g.Count(),
                                TongTien = g.Sum(x => x.TongTien)
                            };
                return query.ToList();
            }
        }

        public string LayThamSo(string maThamSo)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                return (from t in db.ThamSoHeThongs
                        where t.MaThamSo == maThamSo
                        select t.GiaTri).FirstOrDefault();
            }
        }
    }
}
