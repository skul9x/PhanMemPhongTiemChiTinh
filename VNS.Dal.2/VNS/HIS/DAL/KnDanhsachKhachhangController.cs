using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012D RID: 301
	[DataObject]
	public class KnDanhsachKhachhangController
	{
		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x0009DECC File Offset: 0x0009C0CC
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

		// Token: 0x06002934 RID: 10548 RVA: 0x0009DF3C File Offset: 0x0009C13C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KnDanhsachKhachhangCollection FetchAll()
		{
			KnDanhsachKhachhangCollection knDanhsachKhachhangCollection = new KnDanhsachKhachhangCollection();
			Query query = new Query(KnDanhsachKhachhang.Schema);
			knDanhsachKhachhangCollection.LoadAndCloseReader(query.ExecuteReader());
			return knDanhsachKhachhangCollection;
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x0009DF70 File Offset: 0x0009C170
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDanhsachKhachhangCollection FetchByID(object IdKhachhang)
		{
			return new KnDanhsachKhachhangCollection().Where("id_khachhang", IdKhachhang).Load();
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x0009DF9C File Offset: 0x0009C19C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDanhsachKhachhangCollection FetchByQuery(Query qry)
		{
			KnDanhsachKhachhangCollection knDanhsachKhachhangCollection = new KnDanhsachKhachhangCollection();
			knDanhsachKhachhangCollection.LoadAndCloseReader(qry.ExecuteReader());
			return knDanhsachKhachhangCollection;
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x0009DFC4 File Offset: 0x0009C1C4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhachhang)
		{
			return ActiveRecord<KnDanhsachKhachhang>.Delete(IdKhachhang) == 1;
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x0009DFE0 File Offset: 0x0009C1E0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhachhang)
		{
			return ActiveRecord<KnDanhsachKhachhang>.Destroy(IdKhachhang) == 1;
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x0009DFFC File Offset: 0x0009C1FC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string TenKhachhang, string DiaChi, string NguoiLienhe, string DienThoai, string Email, string Fax, short? SolanDky, string MotaThem, DateTime? NgayDangky, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			new KnDanhsachKhachhang
			{
				TenKhachhang = TenKhachhang,
				DiaChi = DiaChi,
				NguoiLienhe = NguoiLienhe,
				DienThoai = DienThoai,
				Email = Email,
				Fax = Fax,
				SolanDky = SolanDky,
				MotaThem = MotaThem,
				NgayDangky = NgayDangky,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua
			}.Save(this.UserName);
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x0009E0A4 File Offset: 0x0009C2A4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKhachhang, string TenKhachhang, string DiaChi, string NguoiLienhe, string DienThoai, string Email, string Fax, short? SolanDky, string MotaThem, DateTime? NgayDangky, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			KnDanhsachKhachhang knDanhsachKhachhang = new KnDanhsachKhachhang();
			knDanhsachKhachhang.MarkOld();
			knDanhsachKhachhang.IsLoaded = true;
			knDanhsachKhachhang.IdKhachhang = IdKhachhang;
			knDanhsachKhachhang.TenKhachhang = TenKhachhang;
			knDanhsachKhachhang.DiaChi = DiaChi;
			knDanhsachKhachhang.NguoiLienhe = NguoiLienhe;
			knDanhsachKhachhang.DienThoai = DienThoai;
			knDanhsachKhachhang.Email = Email;
			knDanhsachKhachhang.Fax = Fax;
			knDanhsachKhachhang.SolanDky = SolanDky;
			knDanhsachKhachhang.MotaThem = MotaThem;
			knDanhsachKhachhang.NgayDangky = NgayDangky;
			knDanhsachKhachhang.NguoiTao = NguoiTao;
			knDanhsachKhachhang.NgayTao = NgayTao;
			knDanhsachKhachhang.NguoiSua = NguoiSua;
			knDanhsachKhachhang.NgaySua = NgaySua;
			knDanhsachKhachhang.IpMaytao = IpMaytao;
			knDanhsachKhachhang.IpMaysua = IpMaysua;
			knDanhsachKhachhang.Save(this.UserName);
		}

		// Token: 0x040008E7 RID: 2279
		private KnDanhsachKhachhang thisSchemaLoad = new KnDanhsachKhachhang();

		// Token: 0x040008E8 RID: 2280
		private string userName = string.Empty;
	}
}
