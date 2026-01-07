using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C1 RID: 193
	[DataObject]
	public class KcbLuotkhamController
	{
		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x00062D8C File Offset: 0x00060F8C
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

		// Token: 0x060019CA RID: 6602 RVA: 0x00062DFC File Offset: 0x00060FFC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLuotkhamCollection FetchAll()
		{
			KcbLuotkhamCollection kcbLuotkhamCollection = new KcbLuotkhamCollection();
			Query query = new Query(KcbLuotkham.Schema);
			kcbLuotkhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLuotkhamCollection;
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x00062E30 File Offset: 0x00061030
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLuotkhamCollection FetchByID(object MaLuotkham)
		{
			return new KcbLuotkhamCollection().Where("ma_luotkham", MaLuotkham).Load();
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x00062E5C File Offset: 0x0006105C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLuotkhamCollection FetchByQuery(Query qry)
		{
			KcbLuotkhamCollection kcbLuotkhamCollection = new KcbLuotkhamCollection();
			kcbLuotkhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLuotkhamCollection;
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x00062E84 File Offset: 0x00061084
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<KcbLuotkham>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00062EA0 File Offset: 0x000610A0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<KcbLuotkham>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00062EBC File Offset: 0x000610BC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long IdBenhnhan, DateTime NgayTiepdon, string NguoiTiepdon, int Tuoi, byte LoaiTuoi, short IdDoituongKcb, string MadoituongGia, string MaDoituongKcb, byte? IdLoaidoituongKcb, decimal? PtramBhytGoc, decimal? PtramBhyt, string MatheBhyt, DateTime? NgaybatdauBhyt, DateTime? NgayketthucBhyt, string NoicapBhyt, string MaNoicapBhyt, string MaDoituongBhyt, int? MaQuyenloi, string NoiDongtrusoKcbbd, string MaKcbbd, byte? DungTuyen, string Cmt, DateTime? NgayThanhtoan, decimal? LuongCoban, int? TrangthaiCapcuu, string TrieuChung, string ChanDoan, string KetLuan, string HuongDieutri, string MabenhChinh, string MabenhPhu, byte HienthiBaocao, string SoBenhAn, int? SongayDieutri, short? IdKhoatiepnhan, short? SolanKham, int? SttKham, byte? Noitru, string MaKhoaThuchien, string ChandoanKemtheo, string NguoiKetthuc, DateTime? NgayKetthuc, string LydoKetthuc, string DiaChi, string DiachiBhyt, short? IdBenhvienDen, short? IdBenhvienDi, byte? TthaiChuyenden, byte? TthaiChuyendi, short? IdBacsiChuyenvien, byte? TrangthaiNgoaitru, byte TrangthaiNoitru, byte Locked, byte? TthaiThopNoitru, byte? TthaiThanhtoannoitru, long? IdNhapvien, DateTime? NgayNhapvien, DateTime? NgayRavien, int? SoRavien, string MotaNhapvien, long? IdRavien, short? IdKhoanoitru, short? IdBuong, short? IdGiuong, DateTime? NgayKedon, DateTime? NgayNhanthuoc, DateTime? NgayNhanketquaCls, string NoiGioithieu, byte? BoVien, string Email, string NhomBenhnhan, byte? GiayBhyt, string MadtuongSinhsong, string IpMaytao, string IpMaysua, string TenMaytao, long? IdLichsuDoituongKcb, string TenMaysua, byte? CachTao, string KieuKham, byte? TraKQPhongchuyenmon, byte? TraKQFax, byte? TraKQMail, byte? TraKQEmail, byte? SosanhQcvn, string MotaThem, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string LastActionName)
		{
			new KcbLuotkham
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				NgayTiepdon = NgayTiepdon,
				NguoiTiepdon = NguoiTiepdon,
				Tuoi = Tuoi,
				LoaiTuoi = LoaiTuoi,
				IdDoituongKcb = IdDoituongKcb,
				MadoituongGia = MadoituongGia,
				MaDoituongKcb = MaDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				MatheBhyt = MatheBhyt,
				NgaybatdauBhyt = NgaybatdauBhyt,
				NgayketthucBhyt = NgayketthucBhyt,
				NoicapBhyt = NoicapBhyt,
				MaNoicapBhyt = MaNoicapBhyt,
				MaDoituongBhyt = MaDoituongBhyt,
				MaQuyenloi = MaQuyenloi,
				NoiDongtrusoKcbbd = NoiDongtrusoKcbbd,
				MaKcbbd = MaKcbbd,
				DungTuyen = DungTuyen,
				Cmt = Cmt,
				NgayThanhtoan = NgayThanhtoan,
				LuongCoban = LuongCoban,
				TrangthaiCapcuu = TrangthaiCapcuu,
				TrieuChung = TrieuChung,
				ChanDoan = ChanDoan,
				KetLuan = KetLuan,
				HuongDieutri = HuongDieutri,
				MabenhChinh = MabenhChinh,
				MabenhPhu = MabenhPhu,
				HienthiBaocao = HienthiBaocao,
				SoBenhAn = SoBenhAn,
				SongayDieutri = SongayDieutri,
				IdKhoatiepnhan = IdKhoatiepnhan,
				SolanKham = SolanKham,
				SttKham = SttKham,
				Noitru = Noitru,
				MaKhoaThuchien = MaKhoaThuchien,
				ChandoanKemtheo = ChandoanKemtheo,
				NguoiKetthuc = NguoiKetthuc,
				NgayKetthuc = NgayKetthuc,
				LydoKetthuc = LydoKetthuc,
				DiaChi = DiaChi,
				DiachiBhyt = DiachiBhyt,
				IdBenhvienDen = IdBenhvienDen,
				IdBenhvienDi = IdBenhvienDi,
				TthaiChuyenden = TthaiChuyenden,
				TthaiChuyendi = TthaiChuyendi,
				IdBacsiChuyenvien = IdBacsiChuyenvien,
				TrangthaiNgoaitru = TrangthaiNgoaitru,
				TrangthaiNoitru = TrangthaiNoitru,
				Locked = Locked,
				TthaiThopNoitru = TthaiThopNoitru,
				TthaiThanhtoannoitru = TthaiThanhtoannoitru,
				IdNhapvien = IdNhapvien,
				NgayNhapvien = NgayNhapvien,
				NgayRavien = NgayRavien,
				SoRavien = SoRavien,
				MotaNhapvien = MotaNhapvien,
				IdRavien = IdRavien,
				IdKhoanoitru = IdKhoanoitru,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				NgayKedon = NgayKedon,
				NgayNhanthuoc = NgayNhanthuoc,
				NgayNhanketquaCls = NgayNhanketquaCls,
				NoiGioithieu = NoiGioithieu,
				BoVien = BoVien,
				Email = Email,
				NhomBenhnhan = NhomBenhnhan,
				GiayBhyt = GiayBhyt,
				MadtuongSinhsong = MadtuongSinhsong,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				TenMaysua = TenMaysua,
				CachTao = CachTao,
				KieuKham = KieuKham,
				TraKQPhongchuyenmon = TraKQPhongchuyenmon,
				TraKQFax = TraKQFax,
				TraKQMail = TraKQMail,
				TraKQEmail = TraKQEmail,
				SosanhQcvn = SosanhQcvn,
				MotaThem = MotaThem,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				LastActionName = LastActionName
			}.Save(this.UserName);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00063218 File Offset: 0x00061418
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaLuotkham, long IdBenhnhan, DateTime NgayTiepdon, string NguoiTiepdon, int Tuoi, byte LoaiTuoi, short IdDoituongKcb, string MadoituongGia, string MaDoituongKcb, byte? IdLoaidoituongKcb, decimal? PtramBhytGoc, decimal? PtramBhyt, string MatheBhyt, DateTime? NgaybatdauBhyt, DateTime? NgayketthucBhyt, string NoicapBhyt, string MaNoicapBhyt, string MaDoituongBhyt, int? MaQuyenloi, string NoiDongtrusoKcbbd, string MaKcbbd, byte? DungTuyen, string Cmt, DateTime? NgayThanhtoan, decimal? LuongCoban, int? TrangthaiCapcuu, string TrieuChung, string ChanDoan, string KetLuan, string HuongDieutri, string MabenhChinh, string MabenhPhu, byte HienthiBaocao, string SoBenhAn, int? SongayDieutri, short? IdKhoatiepnhan, short? SolanKham, int? SttKham, byte? Noitru, string MaKhoaThuchien, string ChandoanKemtheo, string NguoiKetthuc, DateTime? NgayKetthuc, string LydoKetthuc, string DiaChi, string DiachiBhyt, short? IdBenhvienDen, short? IdBenhvienDi, byte? TthaiChuyenden, byte? TthaiChuyendi, short? IdBacsiChuyenvien, byte? TrangthaiNgoaitru, byte TrangthaiNoitru, byte Locked, byte? TthaiThopNoitru, byte? TthaiThanhtoannoitru, long? IdNhapvien, DateTime? NgayNhapvien, DateTime? NgayRavien, int? SoRavien, string MotaNhapvien, long? IdRavien, short? IdKhoanoitru, short? IdBuong, short? IdGiuong, DateTime? NgayKedon, DateTime? NgayNhanthuoc, DateTime? NgayNhanketquaCls, string NoiGioithieu, byte? BoVien, string Email, string NhomBenhnhan, byte? GiayBhyt, string MadtuongSinhsong, string IpMaytao, string IpMaysua, string TenMaytao, long? IdLichsuDoituongKcb, string TenMaysua, byte? CachTao, string KieuKham, byte? TraKQPhongchuyenmon, byte? TraKQFax, byte? TraKQMail, byte? TraKQEmail, byte? SosanhQcvn, string MotaThem, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string LastActionName)
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			kcbLuotkham.MarkOld();
			kcbLuotkham.IsLoaded = true;
			kcbLuotkham.MaLuotkham = MaLuotkham;
			kcbLuotkham.IdBenhnhan = IdBenhnhan;
			kcbLuotkham.NgayTiepdon = NgayTiepdon;
			kcbLuotkham.NguoiTiepdon = NguoiTiepdon;
			kcbLuotkham.Tuoi = Tuoi;
			kcbLuotkham.LoaiTuoi = LoaiTuoi;
			kcbLuotkham.IdDoituongKcb = IdDoituongKcb;
			kcbLuotkham.MadoituongGia = MadoituongGia;
			kcbLuotkham.MaDoituongKcb = MaDoituongKcb;
			kcbLuotkham.IdLoaidoituongKcb = IdLoaidoituongKcb;
			kcbLuotkham.PtramBhytGoc = PtramBhytGoc;
			kcbLuotkham.PtramBhyt = PtramBhyt;
			kcbLuotkham.MatheBhyt = MatheBhyt;
			kcbLuotkham.NgaybatdauBhyt = NgaybatdauBhyt;
			kcbLuotkham.NgayketthucBhyt = NgayketthucBhyt;
			kcbLuotkham.NoicapBhyt = NoicapBhyt;
			kcbLuotkham.MaNoicapBhyt = MaNoicapBhyt;
			kcbLuotkham.MaDoituongBhyt = MaDoituongBhyt;
			kcbLuotkham.MaQuyenloi = MaQuyenloi;
			kcbLuotkham.NoiDongtrusoKcbbd = NoiDongtrusoKcbbd;
			kcbLuotkham.MaKcbbd = MaKcbbd;
			kcbLuotkham.DungTuyen = DungTuyen;
			kcbLuotkham.Cmt = Cmt;
			kcbLuotkham.NgayThanhtoan = NgayThanhtoan;
			kcbLuotkham.LuongCoban = LuongCoban;
			kcbLuotkham.TrangthaiCapcuu = TrangthaiCapcuu;
			kcbLuotkham.TrieuChung = TrieuChung;
			kcbLuotkham.ChanDoan = ChanDoan;
			kcbLuotkham.KetLuan = KetLuan;
			kcbLuotkham.HuongDieutri = HuongDieutri;
			kcbLuotkham.MabenhChinh = MabenhChinh;
			kcbLuotkham.MabenhPhu = MabenhPhu;
			kcbLuotkham.HienthiBaocao = HienthiBaocao;
			kcbLuotkham.SoBenhAn = SoBenhAn;
			kcbLuotkham.SongayDieutri = SongayDieutri;
			kcbLuotkham.IdKhoatiepnhan = IdKhoatiepnhan;
			kcbLuotkham.SolanKham = SolanKham;
			kcbLuotkham.SttKham = SttKham;
			kcbLuotkham.Noitru = Noitru;
			kcbLuotkham.MaKhoaThuchien = MaKhoaThuchien;
			kcbLuotkham.ChandoanKemtheo = ChandoanKemtheo;
			kcbLuotkham.NguoiKetthuc = NguoiKetthuc;
			kcbLuotkham.NgayKetthuc = NgayKetthuc;
			kcbLuotkham.LydoKetthuc = LydoKetthuc;
			kcbLuotkham.DiaChi = DiaChi;
			kcbLuotkham.DiachiBhyt = DiachiBhyt;
			kcbLuotkham.IdBenhvienDen = IdBenhvienDen;
			kcbLuotkham.IdBenhvienDi = IdBenhvienDi;
			kcbLuotkham.TthaiChuyenden = TthaiChuyenden;
			kcbLuotkham.TthaiChuyendi = TthaiChuyendi;
			kcbLuotkham.IdBacsiChuyenvien = IdBacsiChuyenvien;
			kcbLuotkham.TrangthaiNgoaitru = TrangthaiNgoaitru;
			kcbLuotkham.TrangthaiNoitru = TrangthaiNoitru;
			kcbLuotkham.Locked = Locked;
			kcbLuotkham.TthaiThopNoitru = TthaiThopNoitru;
			kcbLuotkham.TthaiThanhtoannoitru = TthaiThanhtoannoitru;
			kcbLuotkham.IdNhapvien = IdNhapvien;
			kcbLuotkham.NgayNhapvien = NgayNhapvien;
			kcbLuotkham.NgayRavien = NgayRavien;
			kcbLuotkham.SoRavien = SoRavien;
			kcbLuotkham.MotaNhapvien = MotaNhapvien;
			kcbLuotkham.IdRavien = IdRavien;
			kcbLuotkham.IdKhoanoitru = IdKhoanoitru;
			kcbLuotkham.IdBuong = IdBuong;
			kcbLuotkham.IdGiuong = IdGiuong;
			kcbLuotkham.NgayKedon = NgayKedon;
			kcbLuotkham.NgayNhanthuoc = NgayNhanthuoc;
			kcbLuotkham.NgayNhanketquaCls = NgayNhanketquaCls;
			kcbLuotkham.NoiGioithieu = NoiGioithieu;
			kcbLuotkham.BoVien = BoVien;
			kcbLuotkham.Email = Email;
			kcbLuotkham.NhomBenhnhan = NhomBenhnhan;
			kcbLuotkham.GiayBhyt = GiayBhyt;
			kcbLuotkham.MadtuongSinhsong = MadtuongSinhsong;
			kcbLuotkham.IpMaytao = IpMaytao;
			kcbLuotkham.IpMaysua = IpMaysua;
			kcbLuotkham.TenMaytao = TenMaytao;
			kcbLuotkham.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbLuotkham.TenMaysua = TenMaysua;
			kcbLuotkham.CachTao = CachTao;
			kcbLuotkham.KieuKham = KieuKham;
			kcbLuotkham.TraKQPhongchuyenmon = TraKQPhongchuyenmon;
			kcbLuotkham.TraKQFax = TraKQFax;
			kcbLuotkham.TraKQMail = TraKQMail;
			kcbLuotkham.TraKQEmail = TraKQEmail;
			kcbLuotkham.SosanhQcvn = SosanhQcvn;
			kcbLuotkham.MotaThem = MotaThem;
			kcbLuotkham.NgayTao = NgayTao;
			kcbLuotkham.NguoiTao = NguoiTao;
			kcbLuotkham.NgaySua = NgaySua;
			kcbLuotkham.NguoiSua = NguoiSua;
			kcbLuotkham.LastActionName = LastActionName;
			kcbLuotkham.Save(this.UserName);
		}

		// Token: 0x040005A1 RID: 1441
		private KcbLuotkham thisSchemaLoad = new KcbLuotkham();

		// Token: 0x040005A2 RID: 1442
		private string userName = string.Empty;
	}
}
