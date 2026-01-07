using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000189 RID: 393
	[DataObject]
	public class NoitruPhanbuonggiuongController
	{
		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x000CC104 File Offset: 0x000CA304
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

		// Token: 0x06003587 RID: 13703 RVA: 0x000CC174 File Offset: 0x000CA374
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhanbuonggiuongCollection FetchAll()
		{
			NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new NoitruPhanbuonggiuongCollection();
			Query query = new Query(NoitruPhanbuonggiuong.Schema);
			noitruPhanbuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhanbuonggiuongCollection;
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x000CC1A8 File Offset: 0x000CA3A8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhanbuonggiuongCollection FetchByID(object Id)
		{
			return new NoitruPhanbuonggiuongCollection().Where("id", Id).Load();
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x000CC1D4 File Offset: 0x000CA3D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhanbuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new NoitruPhanbuonggiuongCollection();
			noitruPhanbuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhanbuonggiuongCollection;
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x000CC1FC File Offset: 0x000CA3FC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruPhanbuonggiuong>.Delete(Id) == 1;
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000CC218 File Offset: 0x000CA418
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruPhanbuonggiuong>.Destroy(Id) == 1;
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x000CC234 File Offset: 0x000CA434
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, int? IdKhoachuyen, short? TrangthaiChuyen, short IdKhoanoitru, string MaLuotkham, short? IdBuong, short? IdGiuong, byte? KieuGiuong, byte TrangThai, DateTime NgayVaokhoa, DateTime? NgayKetthuc, short? IdBacsiChidinh, byte? NguonThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? TrangthaiHuy, DateTime? NgayThanhtoan, int? TrangthaiThanhtoan, int? DuyetBhyt, int? NoiTru, decimal? SoLuong, int? IdGia, decimal? DonGia, int? TuTuc, int? IdThanhtoan, int? IdKhoaRavien, int? TrangthaiRavien, decimal? BhytChitra, decimal? BnhanChitra, int? IdGoi, int? TrongGoi, int? IdNhanvienPhangiuong, DateTime? NgayPhangiuong, string NguoiPhangiuong, decimal? PhuThu, int? TrangthaiXacnhan, string TenHienthi, decimal? GiaGoc, int? IdKham, int? IdBenhLy, int? IdLoaiBg, string KieuThue, decimal? PhuThuNgoaigoi, int? IdChuyen, int? Stt, byte? CachtinhSoluong, byte? CachtinhGia, int? SoluongGio, byte? TrangthaiChotkhoa, byte? KhoatonghopChot, long? IdLichsuDoituongKcb, string MatheBhyt, byte? IsGhepGiuong, decimal? SoLuongGhep)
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
				MatheBhyt = MatheBhyt,
				IsGhepGiuong = IsGhepGiuong,
				SoLuongGhep = SoLuongGhep
			}.Save(this.UserName);
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x000CC44C File Offset: 0x000CA64C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, int? IdKhoachuyen, short? TrangthaiChuyen, short IdKhoanoitru, string MaLuotkham, short? IdBuong, short? IdGiuong, byte? KieuGiuong, byte TrangThai, DateTime NgayVaokhoa, DateTime? NgayKetthuc, short? IdBacsiChidinh, byte? NguonThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? TrangthaiHuy, DateTime? NgayThanhtoan, int? TrangthaiThanhtoan, int? DuyetBhyt, int? NoiTru, decimal? SoLuong, int? IdGia, decimal? DonGia, int? TuTuc, int? IdThanhtoan, int? IdKhoaRavien, int? TrangthaiRavien, decimal? BhytChitra, decimal? BnhanChitra, int? IdGoi, int? TrongGoi, int? IdNhanvienPhangiuong, DateTime? NgayPhangiuong, string NguoiPhangiuong, decimal? PhuThu, int? TrangthaiXacnhan, string TenHienthi, decimal? GiaGoc, int? IdKham, int? IdBenhLy, int? IdLoaiBg, string KieuThue, decimal? PhuThuNgoaigoi, int? IdChuyen, int? Stt, byte? CachtinhSoluong, byte? CachtinhGia, int? SoluongGio, byte? TrangthaiChotkhoa, byte? KhoatonghopChot, long? IdLichsuDoituongKcb, string MatheBhyt, byte? IsGhepGiuong, decimal? SoLuongGhep)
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
			noitruPhanbuonggiuong.IsGhepGiuong = IsGhepGiuong;
			noitruPhanbuonggiuong.SoLuongGhep = SoLuongGhep;
			noitruPhanbuonggiuong.Save(this.UserName);
		}

		// Token: 0x04000B4D RID: 2893
		private NoitruPhanbuonggiuong thisSchemaLoad = new NoitruPhanbuonggiuong();

		// Token: 0x04000B4E RID: 2894
		private string userName = string.Empty;
	}
}
