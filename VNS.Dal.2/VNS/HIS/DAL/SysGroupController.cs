using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E6 RID: 486
	[DataObject]
	public class SysGroupController
	{
		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x0010A680 File Offset: 0x00108880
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

		// Token: 0x06003FD7 RID: 16343 RVA: 0x0010A6F0 File Offset: 0x001088F0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupCollection FetchAll()
		{
			SysGroupCollection sysGroupCollection = new SysGroupCollection();
			Query query = new Query(SysGroup.Schema);
			sysGroupCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupCollection;
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x0010A724 File Offset: 0x00108924
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupCollection FetchByID(object BranchID)
		{
			return new SysGroupCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x06003FD9 RID: 16345 RVA: 0x0010A750 File Offset: 0x00108950
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupCollection FetchByQuery(Query qry)
		{
			SysGroupCollection sysGroupCollection = new SysGroupCollection();
			sysGroupCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupCollection;
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x0010A778 File Offset: 0x00108978
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroup>.Delete(BranchID) == 1;
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x0010A794 File Offset: 0x00108994
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroup>.Destroy(BranchID) == 1;
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x0010A7B0 File Offset: 0x001089B0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID)
		{
			Query query = new Query(SysGroup.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID);
			query.Execute();
			return true;
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x0010A7FC File Offset: 0x001089FC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, string GroupName, short IsAdmin, string Desc)
		{
			new SysGroup
			{
				BranchID = BranchID,
				GroupName = GroupName,
				IsAdmin = IsAdmin,
				Desc = Desc
			}.Save(this.UserName);
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x0010A840 File Offset: 0x00108A40
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string BranchID, int GroupID, string GroupName, short IsAdmin, string Desc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.MarkOld();
			sysGroup.IsLoaded = true;
			sysGroup.BranchID = BranchID;
			sysGroup.GroupID = GroupID;
			sysGroup.GroupName = GroupName;
			sysGroup.IsAdmin = IsAdmin;
			sysGroup.Desc = Desc;
			sysGroup.Save(this.UserName);
		}

		// Token: 0x04000C47 RID: 3143
		private SysGroup thisSchemaLoad = new SysGroup();

		// Token: 0x04000C48 RID: 3144
		private string userName = string.Empty;
	}
}
