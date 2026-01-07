using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000101 RID: 257
	[DataObject]
	public class NoitruPhanbuonggiuongController
	{
		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x00081374 File Offset: 0x0007F574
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

		// Token: 0x060021FC RID: 8700 RVA: 0x000813E4 File Offset: 0x0007F5E4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhanbuonggiuongCollection FetchAll()
		{
			NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new NoitruPhanbuonggiuongCollection();
			Query query = new Query(NoitruPhanbuonggiuong.Schema);
			noitruPhanbuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhanbuonggiuongCollection;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x00081418 File Offset: 0x0007F618
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhanbuonggiuongCollection FetchByID(object Id)
		{
			return new NoitruPhanbuonggiuongCollection().Where("id", Id).Load();
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x00081444 File Offset: 0x0007F644
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhanbuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new NoitruPhanbuonggiuongCollection();
			noitruPhanbuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhanbuonggiuongCollection;
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0008146C File Offset: 0x0007F66C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruPhanbuonggiuong>.Delete(Id) == 1;
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x00081488 File Offset: 0x0007F688
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruPhanbuonggiuong>.Destroy(Id) == 1;
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x000814A4 File Offset: 0x0007F6A4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, int? IdKhoachuyen, short? TrangthaiChuyen, short IdKhoanoitru, string MaLuotkham, short? IdBuong, short? IdGiuong, byte? KieuGiuong, byte TrangThai, DateTime NgayVaokhoa, DateTime? NgayKetthuc, short? IdBacsiChidinh, byte? NguonThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? TrangthaiHuy, DateTime? NgayThanhtoan, int? TrangthaiThanhtoan, int? DuyetBhyt, int? NoiTru, int? SoLuong, int? IdGia, decimal? DonGia, int? TuTuc, int? IdThanhtoan, int? IdKhoaRavien, int? TrangthaiRavien, decimal? BhytChitra, decimal? BnhanChitra, int? IdGoi, int? TrongGoi, int? IdNhanvienPhangiuong, DateTime? NgayPhangiuong, string NguoiPhangiuong, decimal? PhuThu, int? TrangthaiXacnhan, string TenHienthi, decimal? GiaGoc, int? IdKham, int? IdBenhLy, int? IdLoaiBg, string KieuThue, decimal? PhuThuNgoaigoi, int? IdChuyen, int? Stt, byte? CachtinhSoluong, byte? CachtinhGia, int? SoluongGio, byte? TrangthaiChotkhoa, byte? KhoatonghopChot, long? IdLichsuDoituongKcb, string MatheBhyt)
		{
			new NoitruPhanbuonggiuong
			{
				IdBenhnhan = IdBenhnhan,
				IdKhoachuyen = IdKhoachuyen,
				TrangthaiChuyen = TrangthaiChuyen,
				IdKhoanoitru = IdKhoanoitru,
				MaLuotkham = MaLuotkham,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				KieuGiuong = KieuGiuong,
				TrangThai = TrangThai,
				NgayVaokhoa = NgayVaokhoa,
				NgayKetthuc = NgayKetthuc,
				IdBacsiChidinh = IdBacsiChidinh,
				NguonThanhtoan = NguonThanhtoan,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				TrangthaiHuy = TrangthaiHuy,
				NgayThanhtoan = NgayThanhtoan,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				DuyetBhyt = DuyetBhyt,
				NoiTru = NoiTru,
				SoLuong = SoLuong,
				IdGia = IdGia,
				DonGia = DonGia,
				TuTuc = TuTuc,
				IdThanhtoan = IdThanhtoan,
				IdKhoaRavien = IdKhoaRavien,
				TrangthaiRavien = TrangthaiRavien,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				IdNhanvienPhangiuong = IdNhanvienPhangiuong,
				NgayPhangiuong = NgayPhangiuong,
				NguoiPhangiuong = NguoiPhangiuong,
				PhuThu = PhuThu,
				TrangthaiXacnhan = TrangthaiXacnhan,
				TenHienthi = TenHienthi,
				GiaGoc = GiaGoc,
				IdKham = IdKham,
				IdBenhLy = IdBenhLy,
				IdLoaiBg = IdLoaiBg,
				KieuThue = KieuThue,
				PhuThuNgoaigoi = PhuThuNgoaigoi,
				IdChuyen = IdChuyen,
				Stt = Stt,
				CachtinhSoluong = CachtinhSoluong,
				CachtinhGia = CachtinhGia,
				SoluongGio = SoluongGio,
				TrangthaiChotkhoa = TrangthaiChotkhoa,
				KhoatonghopChot = KhoatonghopChot,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt
			}.Save(this.UserName);
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000816A8 File Offset: 0x0007F8A8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, int? IdKhoachuyen, short? TrangthaiChuyen, short IdKhoanoitru, string MaLuotkham, short? IdBuong, short? IdGiuong, byte? KieuGiuong, byte TrangThai, DateTime NgayVaokhoa, DateTime? NgayKetthuc, short? IdBacsiChidinh, byte? NguonThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? TrangthaiHuy, DateTime? NgayThanhtoan, int? TrangthaiThanhtoan, int? DuyetBhyt, int? NoiTru, int? SoLuong, int? IdGia, decimal? DonGia, int? TuTuc, int? IdThanhtoan, int? IdKhoaRavien, int? TrangthaiRavien, decimal? BhytChitra, decimal? BnhanChitra, int? IdGoi, int? TrongGoi, int? IdNhanvienPhangiuong, DateTime? NgayPhangiuong, string NguoiPhangiuong, decimal? PhuThu, int? TrangthaiXacnhan, string TenHienthi, decimal? GiaGoc, int? IdKham, int? IdBenhLy, int? IdLoaiBg, string KieuThue, decimal? PhuThuNgoaigoi, int? IdChuyen, int? Stt, byte? CachtinhSoluong, byte? CachtinhGia, int? SoluongGio, byte? TrangthaiChotkhoa, byte? KhoatonghopChot, long? IdLichsuDoituongKcb, string MatheBhyt)
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
			noitruPhanbuonggiuong.MarkOld();
			noitruPhanbuonggiuong.IsLoaded = true;
			noitruPhanbuonggiuong.Id = Id;
			noitruPhanbuonggiuong.IdBenhnhan = IdBenhnhan;
			noitruPhanbuonggiuong.IdKhoachuyen = IdKhoachuyen;
			noitruPhanbuonggiuong.TrangthaiChuyen = TrangthaiChuyen;
			noitruPhanbuonggiuong.IdKhoanoitru = IdKhoanoitru;
			noitruPhanbuonggiuong.MaLuotkham = MaLuotkham;
			noitruPhanbuonggiuong.IdBuong = IdBuong;
			noitruPhanbuonggiuong.IdGiuong = IdGiuong;
			noitruPhanbuonggiuong.KieuGiuong = KieuGiuong;
			noitruPhanbuonggiuong.TrangThai = TrangThai;
			noitruPhanbuonggiuong.NgayVaokhoa = NgayVaokhoa;
			noitruPhanbuonggiuong.NgayKetthuc = NgayKetthuc;
			noitruPhanbuonggiuong.IdBacsiChidinh = IdBacsiChidinh;
			noitruPhanbuonggiuong.NguonThanhtoan = NguonThanhtoan;
			noitruPhanbuonggiuong.NguoiTao = NguoiTao;
			noitruPhanbuonggiuong.NgayTao = NgayTao;
			noitruPhanbuonggiuong.NguoiSua = NguoiSua;
			noitruPhanbuonggiuong.NgaySua = NgaySua;
			noitruPhanbuonggiuong.TrangthaiHuy = TrangthaiHuy;
			noitruPhanbuonggiuong.NgayThanhtoan = NgayThanhtoan;
			noitruPhanbuonggiuong.TrangthaiThanhtoan = TrangthaiThanhtoan;
			noitruPhanbuonggiuong.DuyetBhyt = DuyetBhyt;
			noitruPhanbuonggiuong.NoiTru = NoiTru;
			noitruPhanbuonggiuong.SoLuong = SoLuong;
			noitruPhanbuonggiuong.IdGia = IdGia;
			noitruPhanbuonggiuong.DonGia = DonGia;
			noitruPhanbuonggiuong.TuTuc = TuTuc;
			noitruPhanbuonggiuong.IdThanhtoan = IdThanhtoan;
			noitruPhanbuonggiuong.IdKhoaRavien = IdKhoaRavien;
			noitruPhanbuonggiuong.TrangthaiRavien = TrangthaiRavien;
			noitruPhanbuonggiuong.BhytChitra = BhytChitra;
			noitruPhanbuonggiuong.BnhanChitra = BnhanChitra;
			noitruPhanbuonggiuong.IdGoi = IdGoi;
			noitruPhanbuonggiuong.TrongGoi = TrongGoi;
			noitruPhanbuonggiuong.IdNhanvienPhangiuong = IdNhanvienPhangiuong;
			noitruPhanbuonggiuong.NgayPhangiuong = NgayPhangiuong;
			noitruPhanbuonggiuong.NguoiPhangiuong = NguoiPhangiuong;
			noitruPhanbuonggiuong.PhuThu = PhuThu;
			noitruPhanbuonggiuong.TrangthaiXacnhan = TrangthaiXacnhan;
			noitruPhanbuonggiuong.TenHienthi = TenHienthi;
			noitruPhanbuonggiuong.GiaGoc = GiaGoc;
			noitruPhanbuonggiuong.IdKham = IdKham;
			noitruPhanbuonggiuong.IdBenhLy = IdBenhLy;
			noitruPhanbuonggiuong.IdLoaiBg = IdLoaiBg;
			noitruPhanbuonggiuong.KieuThue = KieuThue;
			noitruPhanbuonggiuong.PhuThuNgoaigoi = PhuThuNgoaigoi;
			noitruPhanbuonggiuong.IdChuyen = IdChuyen;
			noitruPhanbuonggiuong.Stt = Stt;
			noitruPhanbuonggiuong.CachtinhSoluong = CachtinhSoluong;
			noitruPhanbuonggiuong.CachtinhGia = CachtinhGia;
			noitruPhanbuonggiuong.SoluongGio = SoluongGio;
			noitruPhanbuonggiuong.TrangthaiChotkhoa = TrangthaiChotkhoa;
			noitruPhanbuonggiuong.KhoatonghopChot = KhoatonghopChot;
			noitruPhanbuonggiuong.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			noitruPhanbuonggiuong.MatheBhyt = MatheBhyt;
			noitruPhanbuonggiuong.Save(this.UserName);
		}

		// Token: 0x0400072C RID: 1836
		private NoitruPhanbuonggiuong thisSchemaLoad = new NoitruPhanbuonggiuong();

		// Token: 0x0400072D RID: 1837
		private string userName = string.Empty;
	}
}
