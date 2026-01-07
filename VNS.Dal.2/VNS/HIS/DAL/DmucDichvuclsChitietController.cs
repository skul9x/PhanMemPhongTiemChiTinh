using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000031 RID: 49
	[DataObject]
	public class DmucDichvuclsChitietController
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00011C28 File Offset: 0x0000FE28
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

		// Token: 0x060004FC RID: 1276 RVA: 0x00011C98 File Offset: 0x0000FE98
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvuclsChitietCollection FetchAll()
		{
			DmucDichvuclsChitietCollection dmucDichvuclsChitietCollection = new DmucDichvuclsChitietCollection();
			Query query = new Query(DmucDichvuclsChitiet.Schema);
			dmucDichvuclsChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvuclsChitietCollection;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00011CCC File Offset: 0x0000FECC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclsChitietCollection FetchByID(object IdChitietdichvu)
		{
			return new DmucDichvuclsChitietCollection().Where("id_chitietdichvu", IdChitietdichvu).Load();
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00011CF8 File Offset: 0x0000FEF8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclsChitietCollection FetchByQuery(Query qry)
		{
			DmucDichvuclsChitietCollection dmucDichvuclsChitietCollection = new DmucDichvuclsChitietCollection();
			dmucDichvuclsChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvuclsChitietCollection;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00011D20 File Offset: 0x0000FF20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietdichvu)
		{
			return ActiveRecord<DmucDichvuclsChitiet>.Delete(IdChitietdichvu) == 1;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00011D3C File Offset: 0x0000FF3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietdichvu)
		{
			return ActiveRecord<DmucDichvuclsChitiet>.Destroy(IdChitietdichvu) == 1;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00011D58 File Offset: 0x0000FF58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaChitietdichvu, string MaChitietdichvuBhyt, string MaQd, string SttDmbhyt, string TenChitietdichvu, string TenChitietdichvuBhyt, short IdDichvu, string MaDonvitinh, string BinhthuongNam, string BinhthuongNu, byte? TrangThai, byte? HienThi, decimal? DonGia, string MotaThem, int? SttHthi, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoathuchien, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChitiet, int? IdCha, int? IdVungkhaosat, string Bodypart, string ViewPosition, string MauChuan, string MauCanhan, byte? LaChiphithem, int? SoluongChitieu, string MaPhuongphapthu, string KihieuDinhtinhDat, string IdCamchidinhchungphieu, byte? SingleService, string NhomInphoiBHYT, byte? LaDvuKiemnghiem, string LoaiPttt, string PpVocam, DateTime? NgayBatdau, DateTime? NgayCongbo, DateTime? NgayKetthuc, string XmlMadichvu, string XmlMachiso, string XmlTenchiso, string XmlMamay)
		{
			new DmucDichvuclsChitiet
			{
				MaChitietdichvu = MaChitietdichvu,
				MaChitietdichvuBhyt = MaChitietdichvuBhyt,
				MaQd = MaQd,
				SttDmbhyt = SttDmbhyt,
				TenChitietdichvu = TenChitietdichvu,
				TenChitietdichvuBhyt = TenChitietdichvuBhyt,
				IdDichvu = IdDichvu,
				MaDonvitinh = MaDonvitinh,
				BinhthuongNam = BinhthuongNam,
				BinhthuongNu = BinhthuongNu,
				TrangThai = TrangThai,
				HienThi = HienThi,
				DonGia = DonGia,
				MotaThem = MotaThem,
				SttHthi = SttHthi,
				IdKhoaThuchien = IdKhoaThuchien,
				IdPhongThuchien = IdPhongThuchien,
				ChiDan = ChiDan,
				NhomBaocao = NhomBaocao,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				MaKhoathuchien = MaKhoathuchien,
				TuTuc = TuTuc,
				GiaBhyt = GiaBhyt,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				CoChitiet = CoChitiet,
				IdCha = IdCha,
				IdVungkhaosat = IdVungkhaosat,
				Bodypart = Bodypart,
				ViewPosition = ViewPosition,
				MauChuan = MauChuan,
				MauCanhan = MauCanhan,
				LaChiphithem = LaChiphithem,
				SoluongChitieu = SoluongChitieu,
				MaPhuongphapthu = MaPhuongphapthu,
				KihieuDinhtinhDat = KihieuDinhtinhDat,
				IdCamchidinhchungphieu = IdCamchidinhchungphieu,
				SingleService = SingleService,
				NhomInphoiBHYT = NhomInphoiBHYT,
				LaDvuKiemnghiem = LaDvuKiemnghiem,
				LoaiPttt = LoaiPttt,
				PpVocam = PpVocam,
				NgayBatdau = NgayBatdau,
				NgayCongbo = NgayCongbo,
				NgayKetthuc = NgayKetthuc,
				XmlMadichvu = XmlMadichvu,
				XmlMachiso = XmlMachiso,
				XmlTenchiso = XmlTenchiso,
				XmlMamay = XmlMamay
			}.Save(this.UserName);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00011F4C File Offset: 0x0001014C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChitietdichvu, string MaChitietdichvu, string MaChitietdichvuBhyt, string MaQd, string SttDmbhyt, string TenChitietdichvu, string TenChitietdichvuBhyt, short IdDichvu, string MaDonvitinh, string BinhthuongNam, string BinhthuongNu, byte? TrangThai, byte? HienThi, decimal? DonGia, string MotaThem, int? SttHthi, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoathuchien, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChitiet, int? IdCha, int? IdVungkhaosat, string Bodypart, string ViewPosition, string MauChuan, string MauCanhan, byte? LaChiphithem, int? SoluongChitieu, string MaPhuongphapthu, string KihieuDinhtinhDat, string IdCamchidinhchungphieu, byte? SingleService, string NhomInphoiBHYT, byte? LaDvuKiemnghiem, string LoaiPttt, string PpVocam, DateTime? NgayBatdau, DateTime? NgayCongbo, DateTime? NgayKetthuc, string XmlMadichvu, string XmlMachiso, string XmlTenchiso, string XmlMamay)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.MarkOld();
			dmucDichvuclsChitiet.IsLoaded = true;
			dmucDichvuclsChitiet.IdChitietdichvu = IdChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvu = MaChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = MaChitietdichvuBhyt;
			dmucDichvuclsChitiet.MaQd = MaQd;
			dmucDichvuclsChitiet.SttDmbhyt = SttDmbhyt;
			dmucDichvuclsChitiet.TenChitietdichvu = TenChitietdichvu;
			dmucDichvuclsChitiet.TenChitietdichvuBhyt = TenChitietdichvuBhyt;
			dmucDichvuclsChitiet.IdDichvu = IdDichvu;
			dmucDichvuclsChitiet.MaDonvitinh = MaDonvitinh;
			dmucDichvuclsChitiet.BinhthuongNam = BinhthuongNam;
			dmucDichvuclsChitiet.BinhthuongNu = BinhthuongNu;
			dmucDichvuclsChitiet.TrangThai = TrangThai;
			dmucDichvuclsChitiet.HienThi = HienThi;
			dmucDichvuclsChitiet.DonGia = DonGia;
			dmucDichvuclsChitiet.MotaThem = MotaThem;
			dmucDichvuclsChitiet.SttHthi = SttHthi;
			dmucDichvuclsChitiet.IdKhoaThuchien = IdKhoaThuchien;
			dmucDichvuclsChitiet.IdPhongThuchien = IdPhongThuchien;
			dmucDichvuclsChitiet.ChiDan = ChiDan;
			dmucDichvuclsChitiet.NhomBaocao = NhomBaocao;
			dmucDichvuclsChitiet.NgayTao = NgayTao;
			dmucDichvuclsChitiet.NguoiTao = NguoiTao;
			dmucDichvuclsChitiet.NgaySua = NgaySua;
			dmucDichvuclsChitiet.NguoiSua = NguoiSua;
			dmucDichvuclsChitiet.MaKhoathuchien = MaKhoathuchien;
			dmucDichvuclsChitiet.TuTuc = TuTuc;
			dmucDichvuclsChitiet.GiaBhyt = GiaBhyt;
			dmucDichvuclsChitiet.PhuthuDungtuyen = PhuthuDungtuyen;
			dmucDichvuclsChitiet.PhuthuTraituyen = PhuthuTraituyen;
			dmucDichvuclsChitiet.CoChitiet = CoChitiet;
			dmucDichvuclsChitiet.IdCha = IdCha;
			dmucDichvuclsChitiet.IdVungkhaosat = IdVungkhaosat;
			dmucDichvuclsChitiet.Bodypart = Bodypart;
			dmucDichvuclsChitiet.ViewPosition = ViewPosition;
			dmucDichvuclsChitiet.MauChuan = MauChuan;
			dmucDichvuclsChitiet.MauCanhan = MauCanhan;
			dmucDichvuclsChitiet.LaChiphithem = LaChiphithem;
			dmucDichvuclsChitiet.SoluongChitieu = SoluongChitieu;
			dmucDichvuclsChitiet.MaPhuongphapthu = MaPhuongphapthu;
			dmucDichvuclsChitiet.KihieuDinhtinhDat = KihieuDinhtinhDat;
			dmucDichvuclsChitiet.IdCamchidinhchungphieu = IdCamchidinhchungphieu;
			dmucDichvuclsChitiet.SingleService = SingleService;
			dmucDichvuclsChitiet.NhomInphoiBHYT = NhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = LaDvuKiemnghiem;
			dmucDichvuclsChitiet.LoaiPttt = LoaiPttt;
			dmucDichvuclsChitiet.PpVocam = PpVocam;
			dmucDichvuclsChitiet.NgayBatdau = NgayBatdau;
			dmucDichvuclsChitiet.NgayCongbo = NgayCongbo;
			dmucDichvuclsChitiet.NgayKetthuc = NgayKetthuc;
			dmucDichvuclsChitiet.XmlMadichvu = XmlMadichvu;
			dmucDichvuclsChitiet.XmlMachiso = XmlMachiso;
			dmucDichvuclsChitiet.XmlTenchiso = XmlTenchiso;
			dmucDichvuclsChitiet.XmlMamay = XmlMamay;
			dmucDichvuclsChitiet.Save(this.UserName);
		}

		// Token: 0x04000185 RID: 389
		private DmucDichvuclsChitiet thisSchemaLoad = new DmucDichvuclsChitiet();

		// Token: 0x04000186 RID: 390
		private string userName = string.Empty;
	}
}
