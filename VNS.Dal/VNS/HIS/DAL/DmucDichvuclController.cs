using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000029 RID: 41
	[DataObject]
	public class DmucDichvuclController
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000C680 File Offset: 0x0000A880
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

		// Token: 0x0600038B RID: 907 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvuclCollection FetchAll()
		{
			DmucDichvuclCollection dmucDichvuclCollection = new DmucDichvuclCollection();
			Query query = new Query(DmucDichvucl.Schema);
			dmucDichvuclCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvuclCollection;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000C724 File Offset: 0x0000A924
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclCollection FetchByID(object IdDichvu)
		{
			return new DmucDichvuclCollection().Where("id_dichvu", IdDichvu).Load();
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000C750 File Offset: 0x0000A950
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvuclCollection FetchByQuery(Query qry)
		{
			DmucDichvuclCollection dmucDichvuclCollection = new DmucDichvuclCollection();
			dmucDichvuclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvuclCollection;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000C778 File Offset: 0x0000A978
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvu)
		{
			return ActiveRecord<DmucDichvucl>.Delete(IdDichvu) == 1;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000C794 File Offset: 0x0000A994
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvu)
		{
			return ActiveRecord<DmucDichvucl>.Destroy(IdDichvu) == 1;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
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

		// Token: 0x06000391 RID: 913 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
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

		// Token: 0x0400010A RID: 266
		private DmucDichvucl thisSchemaLoad = new DmucDichvucl();

		// Token: 0x0400010B RID: 267
		private string userName = string.Empty;
	}
}
