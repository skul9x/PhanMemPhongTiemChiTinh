using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007D RID: 125
	[DataObject]
	public class DmucPhikemtheoController
	{
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00027940 File Offset: 0x00025B40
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

		// Token: 0x06000C10 RID: 3088 RVA: 0x000279B0 File Offset: 0x00025BB0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucPhikemtheoCollection FetchAll()
		{
			DmucPhikemtheoCollection dmucPhikemtheoCollection = new DmucPhikemtheoCollection();
			Query query = new Query(DmucPhikemtheo.Schema);
			dmucPhikemtheoCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucPhikemtheoCollection;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000279E4 File Offset: 0x00025BE4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucPhikemtheoCollection FetchByID(object IdKhoakcb)
		{
			return new DmucPhikemtheoCollection().Where("id_khoakcb", IdKhoakcb).Load();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00027A10 File Offset: 0x00025C10
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucPhikemtheoCollection FetchByQuery(Query qry)
		{
			DmucPhikemtheoCollection dmucPhikemtheoCollection = new DmucPhikemtheoCollection();
			dmucPhikemtheoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucPhikemtheoCollection;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00027A38 File Offset: 0x00025C38
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhoakcb)
		{
			return ActiveRecord<DmucPhikemtheo>.Delete(IdKhoakcb) == 1;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00027A54 File Offset: 0x00025C54
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhoakcb)
		{
			return ActiveRecord<DmucPhikemtheo>.Destroy(IdKhoakcb) == 1;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00027A70 File Offset: 0x00025C70
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			Query query = new Query(DmucPhikemtheo.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdKhoakcb", IdKhoakcb).AND("IdPhikemtheo", IdPhikemtheo).AND("IdPhikemtheongoaigio", IdPhikemtheongoaigio);
			query.Execute();
			return true;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00027AD0 File Offset: 0x00025CD0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			new DmucPhikemtheo
			{
				IdKhoakcb = IdKhoakcb,
				IdPhikemtheo = IdPhikemtheo,
				IdPhikemtheongoaigio = IdPhikemtheongoaigio
			}.Save(this.UserName);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00027B0C File Offset: 0x00025D0C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			DmucPhikemtheo dmucPhikemtheo = new DmucPhikemtheo();
			dmucPhikemtheo.MarkOld();
			dmucPhikemtheo.IsLoaded = true;
			dmucPhikemtheo.IdKhoakcb = IdKhoakcb;
			dmucPhikemtheo.IdPhikemtheo = IdPhikemtheo;
			dmucPhikemtheo.IdPhikemtheongoaigio = IdPhikemtheongoaigio;
			dmucPhikemtheo.Save(this.UserName);
		}

		// Token: 0x04000278 RID: 632
		private DmucPhikemtheo thisSchemaLoad = new DmucPhikemtheo();

		// Token: 0x04000279 RID: 633
		private string userName = string.Empty;
	}
}
