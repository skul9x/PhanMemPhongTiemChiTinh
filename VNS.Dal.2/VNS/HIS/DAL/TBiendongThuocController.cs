using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023E RID: 574
	[DataObject]
	public class TBiendongThuocController
	{
		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x060047D6 RID: 18390 RVA: 0x00122370 File Offset: 0x00120570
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

		// Token: 0x060047D7 RID: 18391 RVA: 0x001223E0 File Offset: 0x001205E0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TBiendongThuocCollection FetchAll()
		{
			TBiendongThuocCollection tbiendongThuocCollection = new TBiendongThuocCollection();
			Query query = new Query(TBiendongThuoc.Schema);
			tbiendongThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tbiendongThuocCollection;
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x00122414 File Offset: 0x00120614
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TBiendongThuocCollection FetchByID(object IdBiendong)
		{
			return new TBiendongThuocCollection().Where("id_biendong", IdBiendong).Load();
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x00122440 File Offset: 0x00120640
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TBiendongThuocCollection FetchByQuery(Query qry)
		{
			TBiendongThuocCollection tbiendongThuocCollection = new TBiendongThuocCollection();
			tbiendongThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tbiendongThuocCollection;
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x00122468 File Offset: 0x00120668
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBiendong)
		{
			return ActiveRecord<TBiendongThuoc>.Delete(IdBiendong) == 1;
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x00122484 File Offset: 0x00120684
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBiendong)
		{
			return ActiveRecord<TBiendongThuoc>.Destroy(IdBiendong) == 1;
		}

		// Token: 0x060047DC RID: 18396 RVA: 0x001224A0 File Offset: 0x001206A0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieu, short? IdKho, int IdThuoc, DateTime? NgayHethan, decimal? SoLuong, decimal? SluongChia, decimal? DonGia, decimal? ThanhTien, decimal? PhuThu, int? IdPhieuChitiet, int? IdPhieu, int? Vat, string SoHoadon, string MaNhacungcap, byte? MaLoaiphieu, string TenLoaiphieu, DateTime? NgayHoadon, DateTime? NgayBiendong, short? IdNhanvien, string NguoiTao, DateTime? NgayTao, short? IdKhoaLinh, decimal? GiaBan, decimal? GiaNhap, string SoLo, long? IdThuockho, long? IdChuyen, string KieuThuocvattu, string MotaThem, string SoChungtuKemtheo, byte? Noitru, byte? QuayThuoc, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, byte? DuTru, DateTime? NgayNhap, string KieuBiendong, byte? ThuocVay, long? IdBenhnhan, short? IdDoituongKcb, string MaLuotkham, string SoDky, string SoQdinhthau)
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

		// Token: 0x060047DD RID: 18397 RVA: 0x00122654 File Offset: 0x00120854
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdBiendong, string MaPhieu, short? IdKho, int IdThuoc, DateTime? NgayHethan, decimal? SoLuong, decimal? SluongChia, decimal? DonGia, decimal? ThanhTien, decimal? PhuThu, int? IdPhieuChitiet, int? IdPhieu, int? Vat, string SoHoadon, string MaNhacungcap, byte? MaLoaiphieu, string TenLoaiphieu, DateTime? NgayHoadon, DateTime? NgayBiendong, short? IdNhanvien, string NguoiTao, DateTime? NgayTao, short? IdKhoaLinh, decimal? GiaBan, decimal? GiaNhap, string SoLo, long? IdThuockho, long? IdChuyen, string KieuThuocvattu, string MotaThem, string SoChungtuKemtheo, byte? Noitru, byte? QuayThuoc, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, byte? DuTru, DateTime? NgayNhap, string KieuBiendong, byte? ThuocVay, long? IdBenhnhan, short? IdDoituongKcb, string MaLuotkham, string SoDky, string SoQdinhthau)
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

		// Token: 0x04000D4D RID: 3405
		private TBiendongThuoc thisSchemaLoad = new TBiendongThuoc();

		// Token: 0x04000D4E RID: 3406
		private string userName = string.Empty;
	}
}
