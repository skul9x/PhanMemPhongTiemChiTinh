using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019A RID: 410
	[DataObject]
	public class SysTrinhkyController
	{
		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x000C16E0 File Offset: 0x000BF8E0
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

		// Token: 0x060030E6 RID: 12518 RVA: 0x000C1750 File Offset: 0x000BF950
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTrinhkyCollection FetchAll()
		{
			SysTrinhkyCollection sysTrinhkyCollection = new SysTrinhkyCollection();
			Query query = new Query(SysTrinhky.Schema);
			sysTrinhkyCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTrinhkyCollection;
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000C1784 File Offset: 0x000BF984
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTrinhkyCollection FetchByID(object ReportName)
		{
			return new SysTrinhkyCollection().Where("ReportName", ReportName).Load();
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000C17B0 File Offset: 0x000BF9B0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTrinhkyCollection FetchByQuery(Query qry)
		{
			SysTrinhkyCollection sysTrinhkyCollection = new SysTrinhkyCollection();
			sysTrinhkyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTrinhkyCollection;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000C17D8 File Offset: 0x000BF9D8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object ReportName)
		{
			return ActiveRecord<SysTrinhky>.Delete(ReportName) == 1;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000C17F4 File Offset: 0x000BF9F4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object ReportName)
		{
			return ActiveRecord<SysTrinhky>.Destroy(ReportName) == 1;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000C1810 File Offset: 0x000BFA10
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string ReportName, string ObjectName)
		{
			Query query = new Query(SysTrinhky.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("ReportName", ReportName).AND("ObjectName", ObjectName);
			query.Execute();
			return true;
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000C1858 File Offset: 0x000BFA58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string ReportName, string ObjectName, string Trinhky)
		{
			new SysTrinhky
			{
				ReportName = ReportName,
				ObjectName = ObjectName,
				Trinhky = Trinhky
			}.Save(this.UserName);
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000C1894 File Offset: 0x000BFA94
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string ReportName, string ObjectName, string Trinhky)
		{
			SysTrinhky sysTrinhky = new SysTrinhky();
			sysTrinhky.MarkOld();
			sysTrinhky.IsLoaded = true;
			sysTrinhky.ReportName = ReportName;
			sysTrinhky.ObjectName = ObjectName;
			sysTrinhky.Trinhky = Trinhky;
			sysTrinhky.Save(this.UserName);
		}

		// Token: 0x040008BD RID: 2237
		private SysTrinhky thisSchemaLoad = new SysTrinhky();

		// Token: 0x040008BE RID: 2238
		private string userName = string.Empty;
	}
}
