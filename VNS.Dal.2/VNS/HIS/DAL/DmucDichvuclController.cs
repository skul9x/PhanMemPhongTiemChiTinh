using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002D RID: 45
	[DataObject]
	public class DmucDichvuclController
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000E124 File Offset: 0x0000C324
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

		// Token: 0x0600041E RID: 1054 RVA: 0x0000E194 File Offset: 0x0000C394
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvuclCollection FetchAll()
		{
			DmucDichvuclCollection dmucDichvuclCollection = new DmucDichvuclCollection();
			Query query = new Query(DmucDichvucl.Schema);
			dmucDichvuclCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvuclCollection;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclCollection FetchByID(object IdDichvu)
		{
			return new DmucDichvuclCollection().Where("id_dichvu", IdDichvu).Load();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclCollection FetchByQuery(Query qry)
		{
			DmucDichvuclCollection dmucDichvuclCollection = new DmucDichvuclCollection();
			dmucDichvuclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvuclCollection;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000E21C File Offset: 0x0000C41C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvu)
		{
			return ActiveRecord<DmucDichvucl>.Delete(IdDichvu) == 1;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000E238 File Offset: 0x0000C438
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvu)
		{
			return ActiveRecord<DmucDichvucl>.Destroy(IdDichvu) == 1;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000E254 File Offset: 0x0000C454
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string IdLoaidichvu, string MaDichvu, string TenDichvu, decimal DonGia, byte TrangThai, short? DichvuKtc, short SttHthi, byte? HienthiChitiet, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, string NhomInCls, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? IdVungkhaosat, int? ThetichToithieu, byte? TinhthetichTheochitieu, string MaDonvichitieu, byte? CoSosanh, string MaQuychuanSosanh, byte? SongayTraketqua, string MaBhyt, string TenBhyt, string NhomInphoiBHYT, byte? LaDvuKiemnghiem)
		{
			new DmucDichvucl
			{
				IdLoaidichvu = IdLoaidichvu,
				MaDichvu = MaDichvu,
				TenDichvu = TenDichvu,
				DonGia = DonGia,
				TrangThai = TrangThai,
				DichvuKtc = DichvuKtc,
				SttHthi = SttHthi,
				HienthiChitiet = HienthiChitiet,
				IdKhoaThuchien = IdKhoaThuchien,
				IdPhongThuchien = IdPhongThuchien,
				ChiDan = ChiDan,
				NhomBaocao = NhomBaocao,
				NhomInCls = NhomInCls,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IdVungkhaosat = IdVungkhaosat,
				ThetichToithieu = ThetichToithieu,
				TinhthetichTheochitieu = TinhthetichTheochitieu,
				MaDonvichitieu = MaDonvichitieu,
				CoSosanh = CoSosanh,
				MaQuychuanSosanh = MaQuychuanSosanh,
				SongayTraketqua = SongayTraketqua,
				MaBhyt = MaBhyt,
				TenBhyt = TenBhyt,
				NhomInphoiBHYT = NhomInphoiBHYT,
				LaDvuKiemnghiem = LaDvuKiemnghiem
			}.Save(this.UserName);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000E378 File Offset: 0x0000C578
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdDichvu, string IdLoaidichvu, string MaDichvu, string TenDichvu, decimal DonGia, byte TrangThai, short? DichvuKtc, short SttHthi, byte? HienthiChitiet, short? IdKhoaThuchien, short? IdPhongThuchien, string ChiDan, string NhomBaocao, string NhomInCls, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? IdVungkhaosat, int? ThetichToithieu, byte? TinhthetichTheochitieu, string MaDonvichitieu, byte? CoSosanh, string MaQuychuanSosanh, byte? SongayTraketqua, string MaBhyt, string TenBhyt, string NhomInphoiBHYT, byte? LaDvuKiemnghiem)
		{
			DmucDichvucl dmucDichvucl = new DmucDichvucl();
			dmucDichvucl.MarkOld();
			dmucDichvucl.IsLoaded = true;
			dmucDichvucl.IdDichvu = IdDichvu;
			dmucDichvucl.IdLoaidichvu = IdLoaidichvu;
			dmucDichvucl.MaDichvu = MaDichvu;
			dmucDichvucl.TenDichvu = TenDichvu;
			dmucDichvucl.DonGia = DonGia;
			dmucDichvucl.TrangThai = TrangThai;
			dmucDichvucl.DichvuKtc = DichvuKtc;
			dmucDichvucl.SttHthi = SttHthi;
			dmucDichvucl.HienthiChitiet = HienthiChitiet;
			dmucDichvucl.IdKhoaThuchien = IdKhoaThuchien;
			dmucDichvucl.IdPhongThuchien = IdPhongThuchien;
			dmucDichvucl.ChiDan = ChiDan;
			dmucDichvucl.NhomBaocao = NhomBaocao;
			dmucDichvucl.NhomInCls = NhomInCls;
			dmucDichvucl.MotaThem = MotaThem;
			dmucDichvucl.NguoiTao = NguoiTao;
			dmucDichvucl.NgayTao = NgayTao;
			dmucDichvucl.NguoiSua = NguoiSua;
			dmucDichvucl.NgaySua = NgaySua;
			dmucDichvucl.IdVungkhaosat = IdVungkhaosat;
			dmucDichvucl.ThetichToithieu = ThetichToithieu;
			dmucDichvucl.TinhthetichTheochitieu = TinhthetichTheochitieu;
			dmucDichvucl.MaDonvichitieu = MaDonvichitieu;
			dmucDichvucl.CoSosanh = CoSosanh;
			dmucDichvucl.MaQuychuanSosanh = MaQuychuanSosanh;
			dmucDichvucl.SongayTraketqua = SongayTraketqua;
			dmucDichvucl.MaBhyt = MaBhyt;
			dmucDichvucl.TenBhyt = TenBhyt;
			dmucDichvucl.NhomInphoiBHYT = NhomInphoiBHYT;
			dmucDichvucl.LaDvuKiemnghiem = LaDvuKiemnghiem;
			dmucDichvucl.Save(this.UserName);
		}

		// Token: 0x0400014E RID: 334
		private DmucDichvucl thisSchemaLoad = new DmucDichvucl();

		// Token: 0x0400014F RID: 335
		private string userName = string.Empty;
	}
}
