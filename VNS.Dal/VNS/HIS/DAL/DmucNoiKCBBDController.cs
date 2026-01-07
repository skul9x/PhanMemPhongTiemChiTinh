using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000061 RID: 97
	[DataObject]
	public class DmucNoiKCBBDController
	{
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0001F310 File Offset: 0x0001D510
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

		// Token: 0x06000946 RID: 2374 RVA: 0x0001F380 File Offset: 0x0001D580
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNoiKCBBDCollection FetchAll()
		{
			DmucNoiKCBBDCollection dmucNoiKCBBDCollection = new DmucNoiKCBBDCollection();
			Query query = new Query(DmucNoiKCBBD.Schema);
			dmucNoiKCBBDCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNoiKCBBDCollection;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0001F3B4 File Offset: 0x0001D5B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNoiKCBBDCollection FetchByID(object IdKcbbd)
		{
			return new DmucNoiKCBBDCollection().Where("id_kcbbd", IdKcbbd).Load();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0001F3E0 File Offset: 0x0001D5E0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNoiKCBBDCollection FetchByQuery(Query qry)
		{
			DmucNoiKCBBDCollection dmucNoiKCBBDCollection = new DmucNoiKCBBDCollection();
			dmucNoiKCBBDCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNoiKCBBDCollection;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0001F408 File Offset: 0x0001D608
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKcbbd)
		{
			return ActiveRecord<DmucNoiKCBBD>.Delete(IdKcbbd) == 1;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0001F424 File Offset: 0x0001D624
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKcbbd)
		{
			return ActiveRecord<DmucNoiKCBBD>.Destroy(IdKcbbd) == 1;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0001F440 File Offset: 0x0001D640
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDiachinh, string MaKcbbd, string TenKcbbd, short? SttHthi, string MotaThem, string DiaChi)
		{
			new DmucNoiKCBBD
			{
				MaDiachinh = MaDiachinh,
				MaKcbbd = MaKcbbd,
				TenKcbbd = TenKcbbd,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				DiaChi = DiaChi
			}.Save(this.UserName);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0001F494 File Offset: 0x0001D694
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdKcbbd, string MaDiachinh, string MaKcbbd, string TenKcbbd, short? SttHthi, string MotaThem, string DiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.MarkOld();
			dmucNoiKCBBD.IsLoaded = true;
			dmucNoiKCBBD.IdKcbbd = IdKcbbd;
			dmucNoiKCBBD.MaDiachinh = MaDiachinh;
			dmucNoiKCBBD.MaKcbbd = MaKcbbd;
			dmucNoiKCBBD.TenKcbbd = TenKcbbd;
			dmucNoiKCBBD.SttHthi = SttHthi;
			dmucNoiKCBBD.MotaThem = MotaThem;
			dmucNoiKCBBD.DiaChi = DiaChi;
			dmucNoiKCBBD.Save(this.UserName);
		}

		// Token: 0x040001E9 RID: 489
		private DmucNoiKCBBD thisSchemaLoad = new DmucNoiKCBBD();

		// Token: 0x040001EA RID: 490
		private string userName = string.Empty;
	}
}
