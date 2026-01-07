using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000171 RID: 369
	[DataObject]
	public class NoitruBienbanHoichanController
	{
		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x000C0284 File Offset: 0x000BE484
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

		// Token: 0x06003251 RID: 12881 RVA: 0x000C02F4 File Offset: 0x000BE4F4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruBienbanHoichanCollection FetchAll()
		{
			NoitruBienbanHoichanCollection noitruBienbanHoichanCollection = new NoitruBienbanHoichanCollection();
			Query query = new Query(NoitruBienbanHoichan.Schema);
			noitruBienbanHoichanCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruBienbanHoichanCollection;
		}

		// Token: 0x06003252 RID: 12882 RVA: 0x000C0328 File Offset: 0x000BE528
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruBienbanHoichanCollection FetchByID(object Id)
		{
			return new NoitruBienbanHoichanCollection().Where("id", Id).Load();
		}

		// Token: 0x06003253 RID: 12883 RVA: 0x000C0354 File Offset: 0x000BE554
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruBienbanHoichanCollection FetchByQuery(Query qry)
		{
			NoitruBienbanHoichanCollection noitruBienbanHoichanCollection = new NoitruBienbanHoichanCollection();
			noitruBienbanHoichanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruBienbanHoichanCollection;
		}

		// Token: 0x06003254 RID: 12884 RVA: 0x000C037C File Offset: 0x000BE57C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruBienbanHoichan>.Delete(Id) == 1;
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x000C0398 File Offset: 0x000BE598
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruBienbanHoichan>.Destroy(Id) == 1;
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x000C03B4 File Offset: 0x000BE5B4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, int? IdBuong, int? IdGiuong, string ChanDoan, string ChuToa, string ThuKy, string ThanhVien, DateTime? NgayLap, string TomtatQtrinh, string Ketluan, string HuongDtri, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMaytao, string IpMaysua)
		{
			new NoitruBienbanHoichan
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				ChanDoan = ChanDoan,
				ChuToa = ChuToa,
				ThuKy = ThuKy,
				ThanhVien = ThanhVien,
				NgayLap = NgayLap,
				TomtatQtrinh = TomtatQtrinh,
				Ketluan = Ketluan,
				HuongDtri = HuongDtri,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua
			}.Save(this.UserName);
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000C0474 File Offset: 0x000BE674
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, int? IdBuong, int? IdGiuong, string ChanDoan, string ChuToa, string ThuKy, string ThanhVien, DateTime? NgayLap, string TomtatQtrinh, string Ketluan, string HuongDtri, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMaytao, string IpMaysua)
		{
			NoitruBienbanHoichan noitruBienbanHoichan = new NoitruBienbanHoichan();
			noitruBienbanHoichan.MarkOld();
			noitruBienbanHoichan.IsLoaded = true;
			noitruBienbanHoichan.Id = Id;
			noitruBienbanHoichan.IdBenhnhan = IdBenhnhan;
			noitruBienbanHoichan.MaLuotkham = MaLuotkham;
			noitruBienbanHoichan.IdBuong = IdBuong;
			noitruBienbanHoichan.IdGiuong = IdGiuong;
			noitruBienbanHoichan.ChanDoan = ChanDoan;
			noitruBienbanHoichan.ChuToa = ChuToa;
			noitruBienbanHoichan.ThuKy = ThuKy;
			noitruBienbanHoichan.ThanhVien = ThanhVien;
			noitruBienbanHoichan.NgayLap = NgayLap;
			noitruBienbanHoichan.TomtatQtrinh = TomtatQtrinh;
			noitruBienbanHoichan.Ketluan = Ketluan;
			noitruBienbanHoichan.HuongDtri = HuongDtri;
			noitruBienbanHoichan.NgayTao = NgayTao;
			noitruBienbanHoichan.NguoiTao = NguoiTao;
			noitruBienbanHoichan.NgaySua = NgaySua;
			noitruBienbanHoichan.NguoiSua = NguoiSua;
			noitruBienbanHoichan.IpMaytao = IpMaytao;
			noitruBienbanHoichan.IpMaysua = IpMaysua;
			noitruBienbanHoichan.Save(this.UserName);
		}

		// Token: 0x04000AAD RID: 2733
		private NoitruBienbanHoichan thisSchemaLoad = new NoitruBienbanHoichan();

		// Token: 0x04000AAE RID: 2734
		private string userName = string.Empty;
	}
}
