using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
{
    public class XuatHuyDAL
    {
        private static VPharmaDataContext TaoContext()
        {
            return new VPharmaDataContext(
                ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString);
        }

     
        public List<LoHangDTO> LayLoConTon()
        {
            using (VPharmaDataContext db = TaoContext())
            {
                
                var query = from l in db.LoHangs
                            join s in db.SanPhams on l.MaSanPham equals s.MaSanPham
                            where l.SoLuongTon > 0
                            orderby l.HanSuDung
                            select new LoHangDTO
                            {
                                MaLo = l.MaLo,
                                SoLo = l.SoLo,
                                TenSanPham = s.TenSanPham,
                                HanSuDung = l.HanSuDung,
                                GiaNhap = l.GiaNhap,
                                SoLuongTon = l.SoLuongTon
                            };

               
                return query.ToList();
            }
        }

       
        public string LaySoPhieuMoi()
        {
            using (VPharmaDataContext db = TaoContext())
            {
                if (!db.PhieuXuatHuys.Any())
                    return "XH" + 1.ToString("D5");

               
                string soLonNhat = db.PhieuXuatHuys.Max(p => p.SoPhieu);
                int so = int.Parse(soLonNhat.Substring(2)); // bỏ chữ "XH"

                return "XH" + (so + 1).ToString("D5");
            }
        }

      
        public void LuuPhieu(string soPhieu, DateTime ngayLap, int maNhanVien, string ghiChu,
                             decimal tongGiaTri, List<ChiTietHuyDTO> dsHuy)
        {
            using (VPharmaDataContext db = TaoContext())
            {
                PhieuXuatHuy phieu = new PhieuXuatHuy();
                phieu.SoPhieu = soPhieu;
                phieu.NgayLap = ngayLap;
                phieu.MaNhanVien = maNhanVien;
                phieu.TongGiaTri = tongGiaTri;
                phieu.GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();

                foreach (ChiTietHuyDTO dong in dsHuy)
                {
                    ChiTietXuatHuy chiTiet = new ChiTietXuatHuy();
                    chiTiet.MaLo = dong.MaLo;
                    chiTiet.SoLuong = dong.SoLuong;
                    chiTiet.GiaNhap = dong.GiaNhap;
                    chiTiet.LyDo = dong.LyDo;

                    TruTon(db, dong.MaLo, dong.SoLuong);
                    phieu.ChiTietXuatHuys.Add(chiTiet);
                }

                db.PhieuXuatHuys.InsertOnSubmit(phieu);
                db.SubmitChanges();
            }
        }

        private static void TruTon(VPharmaDataContext db, int maLo, int soLuong)
        {
            LoHang lo = (from l in db.LoHangs
                         where l.MaLo == maLo
                         select l).Single<LoHang>();

          
            if (lo.SoLuongTon < soLuong)
                throw new InvalidOperationException("Số lượng hủy vượt quá tồn của lô.");

            lo.SoLuongTon -= soLuong;
        }
    }
}
