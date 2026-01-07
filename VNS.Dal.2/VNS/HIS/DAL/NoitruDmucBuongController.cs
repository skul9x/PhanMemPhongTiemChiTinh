using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000179 RID: 377
	[DataObject]
	public class NoitruDmucBuongController
	{
		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06003313 RID: 13075 RVA: 0x000C2920 File Offset: 0x000C0B20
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

		// Token: 0x06003314 RID: 13076 RVA: 0x000C2990 File Offset: 0x000C0B90
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruDmucBuongCollection FetchAll()
		{
			NoitruDmucBuongCollection noitruDmucBuongCollection = new NoitruDmucBuongCollection();
			Query query = new Query(NoitruDmucBuong.Schema);
			noitruDmucBuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruDmucBuongCollection;
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x000C29C4 File Offset: 0x000C0BC4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucBuongCollection FetchByID(object IdBuong)
		{
			return new NoitruDmucBuongCollection().Where("id_buong", IdBuong).Load();
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x000C29F0 File Offset: 0x000C0BF0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucBuongCollection FetchByQuery(Query qry)
		{
			NoitruDmucBuongCollection noitruDmucBuongCollection = new NoitruDmucBuongCollection();
			noitruDmucBuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruDmucBuongCollection;
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x000C2A18 File Offset: 0x000C0C18
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBuong)
		{
			return ActiveRecord<NoitruDmucBuong>.Delete(IdBuong) == 1;
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x000C2A34 File Offset: 0x000C0C34
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBuong)
		{
			return ActiveRecord<NoitruDmucBuong>.Destroy(IdBuong) == 1;
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x000C2A50 File Offset: 0x000C0C50
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBuong, string TenBuong, short IdKhoanoitru, int DonGia, string MotaThem, byte? TrangThai, short? SttHthi)
		{
			new NoitruDmucBuong
			{
				MaBuong = MaBuong,
				TenBuong = TenBuong,
				IdKhoanoitru = IdKhoanoitru,
				DonGia = DonGia,
				MotaThem = MotaThem,
				TrangThai = TrangThai,
				SttHthi = SttHthi
			}.Save(this.UserName);
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x000C2AB0 File Offset: 0x000C0CB0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdBuong, string MaBuong, string TenBuong, short IdKhoanoitru, int DonGia, string MotaThem, byte? TrangThai, short? SttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.MarkOld();
			noitruDmucBuong.IsLoaded = true;
			noitruDmucBuong.IdBuong = IdBuong;
			noitruDmucBuong.MaBuong = MaBuong;
			noitruDmucBuong.TenBuong = TenBuong;
			noitruDmucBuong.IdKhoanoitru = IdKhoanoitru;
			noitruDmucBuong.DonGia = DonGia;
			noitruDmucBuong.MotaThem = MotaThem;
			noitruDmucBuong.TrangThai = TrangThai;
			noitruDmucBuong.SttHthi = SttHthi;
			noitruDmucBuong.Save(this.UserName);
		}

		// Token: 0x04000AC8 RID: 2760
		private NoitruDmucBuong thisSchemaLoad = new NoitruDmucBuong();

		// Token: 0x04000AC9 RID: 2761
		private string userName = string.Empty;
	}
}
