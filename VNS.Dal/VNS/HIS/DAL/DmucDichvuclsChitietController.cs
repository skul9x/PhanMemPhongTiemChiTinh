using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002D RID: 45
	[DataObject]
	public class DmucDichvuclsChitietController
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000F744 File Offset: 0x0000D944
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

		// Token: 0x06000448 RID: 1096 RVA: 0x0000F7B4 File Offset: 0x0000D9B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvuclsChitietCollection FetchAll()
		{
			DmucDichvuclsChitietCollection dmucDichvuclsChitietCollection = new DmucDichvuclsChitietCollection();
			Query query = new Query(DmucDichvuclsChitiet.Schema);
			dmucDichvuclsChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvuclsChitietCollection;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000F7E8 File Offset: 0x0000D9E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclsChitietCollection FetchByID(object IdChitietdichvu)
		{
			return new DmucDichvuclsChitietCollection().Where("id_chitietdichvu", IdChitietdichvu).Load();
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000F814 File Offset: 0x0000DA14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclsChitietCollection FetchByQuery(Query qry)
		{
			DmucDichvuclsChitietCollection dmucDichvuclsChitietCollection = new DmucDichvuclsChitietCollection();
			dmucDichvuclsChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvuclsChitietCollection;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000F83C File Offset: 0x0000DA3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietdichvu)
		{
			return ActiveRecord<DmucDichvuclsChitiet>.Delete(IdChitietdichvu) == 1;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000F858 File Offset: 0x0000DA58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietdichvu)
		{
			return ActiveRecord<DmucDichvuclsChitiet>.Destroy(IdChitietdichvu) == 1;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000F874 File Offset: 0x0000DA74
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaChitietdichvu, string TenChitietdichvu, string TenChitietdichvuBhyt, short IdDichvu, string MaDonvitinh, string BinhthuongNam, string BinhthuongNu, byte? TrangThai, byte? HienThi, decimal? DonGia, string MotaThem, int? SttHthi, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoathuchien, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChitiet, int? IdCha, int? IdVungkhaosat, string Bodypart, string ViewPosition, string MauChuan, string MauCanhan, byte? LaChiphithem, int? SoluongChitieu, string MaPhuongphapthu, string KihieuDinhtinhDat, string IdCamchidinhchungphieu, byte? SingleService, string MaChitietdichvuBhyt, string NhomInphoiBHYT, byte? LaDvuKiemnghiem)
		{
			new DmucDichvuclsChitiet
			{
				MaChitietdichvu = MaChitietdichvu,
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
				MaChitietdichvuBhyt = MaChitietdichvuBhyt,
				NhomInphoiBHYT = NhomInphoiBHYT,
				LaDvuKiemnghiem = LaDvuKiemnghiem
			}.Save(this.UserName);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000FA04 File Offset: 0x0000DC04
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChitietdichvu, string MaChitietdichvu, string TenChitietdichvu, string TenChitietdichvuBhyt, short IdDichvu, string MaDonvitinh, string BinhthuongNam, string BinhthuongNu, byte? TrangThai, byte? HienThi, decimal? DonGia, string MotaThem, int? SttHthi, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoathuchien, byte? TuTuc, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? CoChitiet, int? IdCha, int? IdVungkhaosat, string Bodypart, string ViewPosition, string MauChuan, string MauCanhan, byte? LaChiphithem, int? SoluongChitieu, string MaPhuongphapthu, string KihieuDinhtinhDat, string IdCamchidinhchungphieu, byte? SingleService, string MaChitietdichvuBhyt, string NhomInphoiBHYT, byte? LaDvuKiemnghiem)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.MarkOld();
			dmucDichvuclsChitiet.IsLoaded = true;
			dmucDichvuclsChitiet.IdChitietdichvu = IdChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvu = MaChitietdichvu;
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
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = MaChitietdichvuBhyt;
			dmucDichvuclsChitiet.NhomInphoiBHYT = NhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = LaDvuKiemnghiem;
			dmucDichvuclsChitiet.Save(this.UserName);
		}

		// Token: 0x04000136 RID: 310
		private DmucDichvuclsChitiet thisSchemaLoad = new DmucDichvuclsChitiet();

		// Token: 0x04000137 RID: 311
		private string userName = string.Empty;
	}
}
