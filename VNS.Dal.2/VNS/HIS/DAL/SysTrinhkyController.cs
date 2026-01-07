using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022A RID: 554
	[DataObject]
	public class SysTrinhkyController
	{
		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x060045AB RID: 17835 RVA: 0x0011B148 File Offset: 0x00119348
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

		// Token: 0x060045AC RID: 17836 RVA: 0x0011B1B8 File Offset: 0x001193B8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTrinhkyCollection FetchAll()
		{
			SysTrinhkyCollection sysTrinhkyCollection = new SysTrinhkyCollection();
			Query query = new Query(SysTrinhky.Schema);
			sysTrinhkyCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTrinhkyCollection;
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x0011B1EC File Offset: 0x001193EC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTrinhkyCollection FetchByID(object ReportName)
		{
			return new SysTrinhkyCollection().Where("ReportName", ReportName).Load();
		}

		// Token: 0x060045AE RID: 17838 RVA: 0x0011B218 File Offset: 0x00119418
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTrinhkyCollection FetchByQuery(Query qry)
		{
			SysTrinhkyCollection sysTrinhkyCollection = new SysTrinhkyCollection();
			sysTrinhkyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTrinhkyCollection;
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x0011B240 File Offset: 0x00119440
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object ReportName)
		{
			return ActiveRecord<SysTrinhky>.Delete(ReportName) == 1;
		}

		// Token: 0x060045B0 RID: 17840 RVA: 0x0011B25C File Offset: 0x0011945C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object ReportName)
		{
			return ActiveRecord<SysTrinhky>.Destroy(ReportName) == 1;
		}

		// Token: 0x060045B1 RID: 17841 RVA: 0x0011B278 File Offset: 0x00119478
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string ReportName, string ObjectName)
		{
			Query query = new Query(SysTrinhky.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("ReportName", ReportName).AND("ObjectName", ObjectName);
			query.Execute();
			return true;
		}

		// Token: 0x060045B2 RID: 17842 RVA: 0x0011B2C0 File Offset: 0x001194C0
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

		// Token: 0x060045B3 RID: 17843 RVA: 0x0011B2FC File Offset: 0x001194FC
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

		// Token: 0x04000CF4 RID: 3316
		private SysTrinhky thisSchemaLoad = new SysTrinhky();

		// Token: 0x04000CF5 RID: 3317
		private string userName = string.Empty;
	}
}
