using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000081 RID: 129
	[DataObject]
	public class DmucThuocController
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0002AD2C File Offset: 0x00028F2C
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

		// Token: 0x06000CDD RID: 3293 RVA: 0x0002AD9C File Offset: 0x00028F9C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucThuocCollection FetchAll()
		{
			DmucThuocCollection dmucThuocCollection = new DmucThuocCollection();
			Query query = new Query(DmucThuoc.Schema);
			dmucThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucThuocCollection;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0002ADD0 File Offset: 0x00028FD0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucThuocCollection FetchByID(object IdThuoc)
		{
			return new DmucThuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0002ADFC File Offset: 0x00028FFC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucThuocCollection FetchByQuery(Query qry)
		{
			DmucThuocCollection dmucThuocCollection = new DmucThuocCollection();
			dmucThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucThuocCollection;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0002AE24 File Offset: 0x00029024
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<DmucThuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0002AE40 File Offset: 0x00029040
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<DmucThuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0002AE5C File Offset: 0x0002905C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaThuoc, string MaQD40, string MaQDTinh, string QD31, short IdLoaithuoc, byte TinhChat, string TenThuoc, string TenBhyt, decimal DonGia, string MaDonvitinh, string MotaThem, string HoatChat, string HamLuong, string HangSanxuat, string SoDangky, string NuocSanxuat, byte TrangThai, string DangBaoche, short? GioihanKedon, int? DonviBut, string KieuThuocvattu, string NoitruNgoaitru, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChiathuoc, int? SluongChia, decimal? DongiaChia, string MaDvichia, string NguoiTao, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, string KieuBiendong, string CachSudung, byte? SingleService, int? SluongVuottran, string LastActionName, decimal? GiaDv, string CongBo, string IdNhathau, string LoaiThau, string NhomThau, int? IdHoatchat, string CanhBao)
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
				GiaDv = GiaDv,
				CongBo = CongBo,
				IdNhathau = IdNhathau,
				LoaiThau = LoaiThau,
				NhomThau = NhomThau,
				IdHoatchat = IdHoatchat,
				CanhBao = CanhBao
			}.Save(this.UserName);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0002B018 File Offset: 0x00029218
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdThuoc, string MaThuoc, string MaQD40, string MaQDTinh, string QD31, short IdLoaithuoc, byte TinhChat, string TenThuoc, string TenBhyt, decimal DonGia, string MaDonvitinh, string MotaThem, string HoatChat, string HamLuong, string HangSanxuat, string SoDangky, string NuocSanxuat, byte TrangThai, string DangBaoche, short? GioihanKedon, int? DonviBut, string KieuThuocvattu, string NoitruNgoaitru, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChiathuoc, int? SluongChia, decimal? DongiaChia, string MaDvichia, string NguoiTao, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, string KieuBiendong, string CachSudung, byte? SingleService, int? SluongVuottran, string LastActionName, decimal? GiaDv, string CongBo, string IdNhathau, string LoaiThau, string NhomThau, int? IdHoatchat, string CanhBao)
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
			dmucThuoc.CongBo = CongBo;
			dmucThuoc.IdNhathau = IdNhathau;
			dmucThuoc.LoaiThau = LoaiThau;
			dmucThuoc.NhomThau = NhomThau;
			dmucThuoc.IdHoatchat = IdHoatchat;
			dmucThuoc.CanhBao = CanhBao;
			dmucThuoc.Save(this.UserName);
		}

		// Token: 0x040002A9 RID: 681
		private DmucThuoc thisSchemaLoad = new DmucThuoc();

		// Token: 0x040002AA RID: 682
		private string userName = string.Empty;
	}
}
