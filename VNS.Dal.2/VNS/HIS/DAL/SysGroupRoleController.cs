using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EA RID: 490
	[DataObject]
	public class SysGroupRoleController
	{
		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x0010B238 File Offset: 0x00109438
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

		// Token: 0x06004023 RID: 16419 RVA: 0x0010B2A8 File Offset: 0x001094A8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupRoleCollection FetchAll()
		{
			SysGroupRoleCollection sysGroupRoleCollection = new SysGroupRoleCollection();
			Query query = new Query(SysGroupRole.Schema);
			sysGroupRoleCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupRoleCollection;
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x0010B2DC File Offset: 0x001094DC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupRoleCollection FetchByID(object BranchID)
		{
			return new SysGroupRoleCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x06004025 RID: 16421 RVA: 0x0010B308 File Offset: 0x00109508
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupRoleCollection FetchByQuery(Query qry)
		{
			SysGroupRoleCollection sysGroupRoleCollection = new SysGroupRoleCollection();
			sysGroupRoleCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupRoleCollection;
		}

		// Token: 0x06004026 RID: 16422 RVA: 0x0010B330 File Offset: 0x00109530
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroupRole>.Delete(BranchID) == 1;
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x0010B34C File Offset: 0x0010954C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroupRole>.Destroy(BranchID) == 1;
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x0010B368 File Offset: 0x00109568
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID, int RoleID, int ParentRoleID)
		{
			Query query = new Query(SysGroupRole.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID).AND("RoleID", RoleID).AND("ParentRoleID", ParentRoleID);
			query.Execute();
			return true;
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x0010B3D4 File Offset: 0x001095D4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, int GroupID, int RoleID, int ParentRoleID)
		{
			new SysGroupRole
			{
				BranchID = BranchID,
				GroupID = GroupID,
				RoleID = RoleID,
				ParentRoleID = ParentRoleID
			}.Save(this.UserName);
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x0010B418 File Offset: 0x00109618
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string BranchID, int GroupID, int RoleID, int ParentRoleID)
		{
			SysGroupRole sysGroupRole = new SysGroupRole();
			sysGroupRole.MarkOld();
			sysGroupRole.IsLoaded = true;
			sysGroupRole.BranchID = BranchID;
			sysGroupRole.GroupID = GroupID;
			sysGroupRole.RoleID = RoleID;
			sysGroupRole.ParentRoleID = ParentRoleID;
			sysGroupRole.Save(this.UserName);
		}

		// Token: 0x04000C4D RID: 3149
		private SysGroupRole thisSchemaLoad = new SysGroupRole();

		// Token: 0x04000C4E RID: 3150
		private string userName = string.Empty;
	}
}
