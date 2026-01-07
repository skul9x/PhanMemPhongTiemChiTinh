using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AA RID: 426
	[DataObject]
	public class TBiendongThuocController
	{
		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x000C7E68 File Offset: 0x000C6068
		protected string UserName
		{
			get
			{
				if (this.userName.Length == 0)
				{
					if (HttpContext.Current != null)
					{
						this.userName = HttpContext.Current.User.Identity.Name;
					}
					else
					{
						this.userName = Thread.CurrentPrincipal.Identity.Name;
					}
				}
				return this.userName;
			}
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x000C7ED8 File Offset: 0x000C60D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TBiendongThuocCollection FetchAll()
		{
			TBiendongThuocCollection tbiendongThuocCollection = new TBiendongThuocCollection();
			Query query = new Query(TBiendongThuoc.Schema);
			tbiendongThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tbiendongThuocCollection;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x000C7F0C File Offset: 0x000C610C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TBiendongThuocCollection FetchByID(object IdBiendong)
		{
			return new TBiendongThuocCollection().Where("id_biendong", IdBiendong).Load();
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x000C7F38 File Offset: 0x000C6138
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TBiendongThuocCollection FetchByQuery(Query qry)
		{
			TBiendongThuocCollection tbiendongThuocCollection = new TBiendongThuocCollection();
			tbiendongThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tbiendongThuocCollection;
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x000C7F60 File Offset: 0x000C6160
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBiendong)
		{
			return ActiveRecord<TBiendongThuoc>.Delete(IdBiendong) == 1;
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x000C7F7C File Offset: 0x000C617C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBiendong)
		{
			return ActiveRecord<TBiendongThuoc>.Destroy(IdBiendong) == 1;
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x000C7F98 File Offset: 0x000C6198
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieu, short? IdKho, int IdThuoc, DateTime? NgayHethan, int? SoLuong, int? SluongChia, decimal? DonGia, decimal? ThanhTien, decimal? PhuThu, int? IdPhieuChitiet, int? IdPhieu, int? Vat, string SoHoadon, string MaNhacungcap, byte? MaLoaiphieu, string TenLoaiphieu, DateTime? NgayHoadon, DateTime? NgayBiendong, short? IdNhanvien, string NguoiTao, DateTime? NgayTao, short? IdKhoaLinh, decimal? GiaBan, decimal? GiaNhap, string SoLo, long? IdThuockho, long? IdChuyen, string KieuThuocvattu, string MotaThem, string SoChungtuKemtheo, byte? Noitru, byte? QuayThuoc, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, byte? DuTru, DateTime? NgayNhap, string KieuBiendong, byte? ThuocVay, long? IdBenhnhan, short? IdDoituongKcb, string MaLuotkham, string SoDky, string SoQdinhthau)
		{
			new TBiendongThuoc
			{
				MaPhieu = MaPhieu,
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				NgayHethan = NgayHethan,
				SoLuong = SoLuong,
				SluongChia = SluongChia,
				DonGia = DonGia,
				ThanhTien = ThanhTien,
				PhuThu = PhuThu,
				IdPhieuChitiet = IdPhieuChitiet,
				IdPhieu = IdPhieu,
				Vat = Vat,
				SoHoadon = SoHoadon,
				MaNhacungcap = MaNhacungcap,
				MaLoaiphieu = MaLoaiphieu,
				TenLoaiphieu = TenLoaiphieu,
				NgayHoadon = NgayHoadon,
				NgayBiendong = NgayBiendong,
				IdNhanvien = IdNhanvien,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				IdKhoaLinh = IdKhoaLinh,
				GiaBan = GiaBan,
				GiaNhap = GiaNhap,
				SoLo = SoLo,
				IdThuockho = IdThuockho,
				IdChuyen = IdChuyen,
				KieuThuocvattu = KieuThuocvattu,
				MotaThem = MotaThem,
				SoChungtuKemtheo = SoChungtuKemtheo,
				Noitru = Noitru,
				QuayThuoc = QuayThuoc,
				GiaBhyt = GiaBhyt,
				GiaBhytCu = GiaBhytCu,
				GiaPhuthuDungtuyen = GiaPhuthuDungtuyen,
				GiaPhuthuTraituyen = GiaPhuthuTraituyen,
				DuTru = DuTru,
				NgayNhap = NgayNhap,
				KieuBiendong = KieuBiendong,
				ThuocVay = ThuocVay,
				IdBenhnhan = IdBenhnhan,
				IdDoituongKcb = IdDoituongKcb,
				MaLuotkham = MaLuotkham,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau
			}.Save(this.UserName);
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x000C814C File Offset: 0x000C634C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdBiendong, string MaPhieu, short? IdKho, int IdThuoc, DateTime? NgayHethan, int? SoLuong, int? SluongChia, decimal? DonGia, decimal? ThanhTien, decimal? PhuThu, int? IdPhieuChitiet, int? IdPhieu, int? Vat, string SoHoadon, string MaNhacungcap, byte? MaLoaiphieu, string TenLoaiphieu, DateTime? NgayHoadon, DateTime? NgayBiendong, short? IdNhanvien, string NguoiTao, DateTime? NgayTao, short? IdKhoaLinh, decimal? GiaBan, decimal? GiaNhap, string SoLo, long? IdThuockho, long? IdChuyen, string KieuThuocvattu, string MotaThem, string SoChungtuKemtheo, byte? Noitru, byte? QuayThuoc, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, byte? DuTru, DateTime? NgayNhap, string KieuBiendong, byte? ThuocVay, long? IdBenhnhan, short? IdDoituongKcb, string MaLuotkham, string SoDky, string SoQdinhthau)
		{
			TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
			tbiendongThuoc.MarkOld();
			tbiendongThuoc.IsLoaded = true;
			tbiendongThuoc.IdBiendong = IdBiendong;
			tbiendongThuoc.MaPhieu = MaPhieu;
			tbiendongThuoc.IdKho = IdKho;
			tbiendongThuoc.IdThuoc = IdThuoc;
			tbiendongThuoc.NgayHethan = NgayHethan;
			tbiendongThuoc.SoLuong = SoLuong;
			tbiendongThuoc.SluongChia = SluongChia;
			tbiendongThuoc.DonGia = DonGia;
			tbiendongThuoc.ThanhTien = ThanhTien;
			tbiendongThuoc.PhuThu = PhuThu;
			tbiendongThuoc.IdPhieuChitiet = IdPhieuChitiet;
			tbiendongThuoc.IdPhieu = IdPhieu;
			tbiendongThuoc.Vat = Vat;
			tbiendongThuoc.SoHoadon = SoHoadon;
			tbiendongThuoc.MaNhacungcap = MaNhacungcap;
			tbiendongThuoc.MaLoaiphieu = MaLoaiphieu;
			tbiendongThuoc.TenLoaiphieu = TenLoaiphieu;
			tbiendongThuoc.NgayHoadon = NgayHoadon;
			tbiendongThuoc.NgayBiendong = NgayBiendong;
			tbiendongThuoc.IdNhanvien = IdNhanvien;
			tbiendongThuoc.NguoiTao = NguoiTao;
			tbiendongThuoc.NgayTao = NgayTao;
			tbiendongThuoc.IdKhoaLinh = IdKhoaLinh;
			tbiendongThuoc.GiaBan = GiaBan;
			tbiendongThuoc.GiaNhap = GiaNhap;
			tbiendongThuoc.SoLo = SoLo;
			tbiendongThuoc.IdThuockho = IdThuockho;
			tbiendongThuoc.IdChuyen = IdChuyen;
			tbiendongThuoc.KieuThuocvattu = KieuThuocvattu;
			tbiendongThuoc.MotaThem = MotaThem;
			tbiendongThuoc.SoChungtuKemtheo = SoChungtuKemtheo;
			tbiendongThuoc.Noitru = Noitru;
			tbiendongThuoc.QuayThuoc = QuayThuoc;
			tbiendongThuoc.GiaBhyt = GiaBhyt;
			tbiendongThuoc.GiaBhytCu = GiaBhytCu;
			tbiendongThuoc.GiaPhuthuDungtuyen = GiaPhuthuDungtuyen;
			tbiendongThuoc.GiaPhuthuTraituyen = GiaPhuthuTraituyen;
			tbiendongThuoc.DuTru = DuTru;
			tbiendongThuoc.NgayNhap = NgayNhap;
			tbiendongThuoc.KieuBiendong = KieuBiendong;
			tbiendongThuoc.ThuocVay = ThuocVay;
			tbiendongThuoc.IdBenhnhan = IdBenhnhan;
			tbiendongThuoc.IdDoituongKcb = IdDoituongKcb;
			tbiendongThuoc.MaLuotkham = MaLuotkham;
			tbiendongThuoc.SoDky = SoDky;
			tbiendongThuoc.SoQdinhthau = SoQdinhthau;
			tbiendongThuoc.Save(this.UserName);
		}

		// Token: 0x04000911 RID: 2321
		private TBiendongThuoc thisSchemaLoad = new TBiendongThuoc();

		// Token: 0x04000912 RID: 2322
		private string userName = string.Empty;
	}
}
