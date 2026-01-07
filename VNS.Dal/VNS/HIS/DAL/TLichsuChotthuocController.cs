using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BA RID: 442
	[DataObject]
	public class TLichsuChotthuocController
	{
		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x000CC668 File Offset: 0x000CA868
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

		// Token: 0x0600343A RID: 13370 RVA: 0x000CC6D8 File Offset: 0x000CA8D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuChotthuocCollection FetchAll()
		{
			TLichsuChotthuocCollection tlichsuChotthuocCollection = new TLichsuChotthuocCollection();
			Query query = new Query(TLichsuChotthuoc.Schema);
			tlichsuChotthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuChotthuocCollection;
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x000CC70C File Offset: 0x000CA90C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuChotthuocCollection FetchByID(object IdChot)
		{
			return new TLichsuChotthuocCollection().Where("id_chot", IdChot).Load();
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000CC738 File Offset: 0x000CA938
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuChotthuocCollection FetchByQuery(Query qry)
		{
			TLichsuChotthuocCollection tlichsuChotthuocCollection = new TLichsuChotthuocCollection();
			tlichsuChotthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuChotthuocCollection;
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000CC760 File Offset: 0x000CA960
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChot)
		{
			return ActiveRecord<TLichsuChotthuoc>.Delete(IdChot) == 1;
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x000CC77C File Offset: 0x000CA97C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChot)
		{
			return ActiveRecord<TLichsuChotthuoc>.Destroy(IdChot) == 1;
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x000CC798 File Offset: 0x000CA998
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(DateTime NgayChot, string NguoiChot, byte? Noitru)
		{
			new TLichsuChotthuoc
			{
				NgayChot = NgayChot,
				NguoiChot = NguoiChot,
				Noitru = Noitru
			}.Save(this.UserName);
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000CC7D4 File Offset: 0x000CA9D4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChot, DateTime NgayChot, string NguoiChot, byte? Noitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.MarkOld();
			tlichsuChotthuoc.IsLoaded = true;
			tlichsuChotthuoc.IdChot = IdChot;
			tlichsuChotthuoc.NgayChot = NgayChot;
			tlichsuChotthuoc.NguoiChot = NguoiChot;
			tlichsuChotthuoc.Noitru = Noitru;
			tlichsuChotthuoc.Save(this.UserName);
		}

		// Token: 0x04000940 RID: 2368
		private TLichsuChotthuoc thisSchemaLoad = new TLichsuChotthuoc();

		// Token: 0x04000941 RID: 2369
		private string userName = string.Empty;
	}
}
