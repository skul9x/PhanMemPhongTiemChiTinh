using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000069 RID: 105
	[DataObject]
	public class DmucThuocController
	{
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00022C00 File Offset: 0x00020E00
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

		// Token: 0x06000A49 RID: 2633 RVA: 0x00022C70 File Offset: 0x00020E70
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucThuocCollection FetchAll()
		{
			DmucThuocCollection dmucThuocCollection = new DmucThuocCollection();
			Query query = new Query(DmucThuoc.Schema);
			dmucThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucThuocCollection;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00022CA4 File Offset: 0x00020EA4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucThuocCollection FetchByID(object IdThuoc)
		{
			return new DmucThuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00022CD0 File Offset: 0x00020ED0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucThuocCollection FetchByQuery(Query qry)
		{
			DmucThuocCollection dmucThuocCollection = new DmucThuocCollection();
			dmucThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucThuocCollection;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00022CF8 File Offset: 0x00020EF8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<DmucThuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00022D14 File Offset: 0x00020F14
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<DmucThuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00022D30 File Offset: 0x00020F30
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaThuoc, string MaQD40, string MaQDTinh, string QD31, short IdLoaithuoc, byte TinhChat, string TenThuoc, string TenBhyt, decimal DonGia, string MaDonvitinh, string MotaThem, string HoatChat, string HamLuong, string HangSanxuat, string SoDangky, string NuocSanxuat, byte TrangThai, string DangBaoche, short? GioihanKedon, int? DonviBut, string KieuThuocvattu, string NoitruNgoaitru, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChiathuoc, int? SluongChia, decimal? DongiaChia, string MaDvichia, string NguoiTao, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, string KieuBiendong, string CachSudung, byte? SingleService, int? SluongVuottran, string LastActionName, decimal? GiaDv)
		{
			new DmucThuoc
			{
				MaThuoc = MaThuoc,
				MaQD40 = MaQD40,
				MaQDTinh = MaQDTinh,
				QD31 = QD31,
				IdLoaithuoc = IdLoaithuoc,
				TinhChat = TinhChat,
				TenThuoc = TenThuoc,
				TenBhyt = TenBhyt,
				DonGia = DonGia,
				MaDonvitinh = MaDonvitinh,
				MotaThem = MotaThem,
				HoatChat = HoatChat,
				HamLuong = HamLuong,
				HangSanxuat = HangSanxuat,
				SoDangky = SoDangky,
				NuocSanxuat = NuocSanxuat,
				TrangThai = TrangThai,
				DangBaoche = DangBaoche,
				GioihanKedon = GioihanKedon,
				DonviBut = DonviBut,
				KieuThuocvattu = KieuThuocvattu,
				NoitruNgoaitru = NoitruNgoaitru,
				TuTuc = TuTuc,
				GiaBhyt = GiaBhyt,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				CoChiathuoc = CoChiathuoc,
				SluongChia = SluongChia,
				DongiaChia = DongiaChia,
				MaDvichia = MaDvichia,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				KieuBiendong = KieuBiendong,
				CachSudung = CachSudung,
				SingleService = SingleService,
				SluongVuottran = SluongVuottran,
				LastActionName = LastActionName,
				GiaDv = GiaDv
			}.Save(this.UserName);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00022EB8 File Offset: 0x000210B8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdThuoc, string MaThuoc, string MaQD40, string MaQDTinh, string QD31, short IdLoaithuoc, byte TinhChat, string TenThuoc, string TenBhyt, decimal DonGia, string MaDonvitinh, string MotaThem, string HoatChat, string HamLuong, string HangSanxuat, string SoDangky, string NuocSanxuat, byte TrangThai, string DangBaoche, short? GioihanKedon, int? DonviBut, string KieuThuocvattu, string NoitruNgoaitru, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChiathuoc, int? SluongChia, decimal? DongiaChia, string MaDvichia, string NguoiTao, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, string KieuBiendong, string CachSudung, byte? SingleService, int? SluongVuottran, string LastActionName, decimal? GiaDv)
		{
			DmucThuoc dmucThuoc = new DmucThuoc();
			dmucThuoc.MarkOld();
			dmucThuoc.IsLoaded = true;
			dmucThuoc.IdThuoc = IdThuoc;
			dmucThuoc.MaThuoc = MaThuoc;
			dmucThuoc.MaQD40 = MaQD40;
			dmucThuoc.MaQDTinh = MaQDTinh;
			dmucThuoc.QD31 = QD31;
			dmucThuoc.IdLoaithuoc = IdLoaithuoc;
			dmucThuoc.TinhChat = TinhChat;
			dmucThuoc.TenThuoc = TenThuoc;
			dmucThuoc.TenBhyt = TenBhyt;
			dmucThuoc.DonGia = DonGia;
			dmucThuoc.MaDonvitinh = MaDonvitinh;
			dmucThuoc.MotaThem = MotaThem;
			dmucThuoc.HoatChat = HoatChat;
			dmucThuoc.HamLuong = HamLuong;
			dmucThuoc.HangSanxuat = HangSanxuat;
			dmucThuoc.SoDangky = SoDangky;
			dmucThuoc.NuocSanxuat = NuocSanxuat;
			dmucThuoc.TrangThai = TrangThai;
			dmucThuoc.DangBaoche = DangBaoche;
			dmucThuoc.GioihanKedon = GioihanKedon;
			dmucThuoc.DonviBut = DonviBut;
			dmucThuoc.KieuThuocvattu = KieuThuocvattu;
			dmucThuoc.NoitruNgoaitru = NoitruNgoaitru;
			dmucThuoc.TuTuc = TuTuc;
			dmucThuoc.GiaBhyt = GiaBhyt;
			dmucThuoc.PhuthuDungtuyen = PhuthuDungtuyen;
			dmucThuoc.PhuthuTraituyen = PhuthuTraituyen;
			dmucThuoc.CoChiathuoc = CoChiathuoc;
			dmucThuoc.SluongChia = SluongChia;
			dmucThuoc.DongiaChia = DongiaChia;
			dmucThuoc.MaDvichia = MaDvichia;
			dmucThuoc.NguoiTao = NguoiTao;
			dmucThuoc.NgayTao = NgayTao;
			dmucThuoc.NgaySua = NgaySua;
			dmucThuoc.NguoiSua = NguoiSua;
			dmucThuoc.KieuBiendong = KieuBiendong;
			dmucThuoc.CachSudung = CachSudung;
			dmucThuoc.SingleService = SingleService;
			dmucThuoc.SluongVuottran = SluongVuottran;
			dmucThuoc.LastActionName = LastActionName;
			dmucThuoc.GiaDv = GiaDv;
			dmucThuoc.Save(this.UserName);
		}

		// Token: 0x04000219 RID: 537
		private DmucThuoc thisSchemaLoad = new DmucThuoc();

		// Token: 0x0400021A RID: 538
		private string userName = string.Empty;
	}
}
