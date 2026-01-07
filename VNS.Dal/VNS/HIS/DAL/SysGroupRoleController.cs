using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000162 RID: 354
	[DataObject]
	public class SysGroupRoleController
	{
		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06002C0A RID: 11274 RVA: 0x000B3690 File Offset: 0x000B1890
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

		// Token: 0x06002C0B RID: 11275 RVA: 0x000B3700 File Offset: 0x000B1900
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupRoleCollection FetchAll()
		{
			SysGroupRoleCollection sysGroupRoleCollection = new SysGroupRoleCollection();
			Query query = new Query(SysGroupRole.Schema);
			sysGroupRoleCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupRoleCollection;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000B3734 File Offset: 0x000B1934
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupRoleCollection FetchByID(object BranchID)
		{
			return new SysGroupRoleCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000B3760 File Offset: 0x000B1960
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupRoleCollection FetchByQuery(Query qry)
		{
			SysGroupRoleCollection sysGroupRoleCollection = new SysGroupRoleCollection();
			sysGroupRoleCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupRoleCollection;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x000B3788 File Offset: 0x000B1988
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroupRole>.Delete(BranchID) == 1;
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000B37A4 File Offset: 0x000B19A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroupRole>.Destroy(BranchID) == 1;
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x000B37C0 File Offset: 0x000B19C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID, int RoleID, int ParentRoleID)
		{
			Query query = new Query(SysGroupRole.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID).AND("RoleID", RoleID).AND("ParentRoleID", ParentRoleID);
			query.Execute();
			return true;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000B382C File Offset: 0x000B1A2C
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

		// Token: 0x06002C12 RID: 11282 RVA: 0x000B3870 File Offset: 0x000B1A70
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

		// Token: 0x0400082A RID: 2090
		private SysGroupRole thisSchemaLoad = new SysGroupRole();

		// Token: 0x0400082B RID: 2091
		private string userName = string.Empty;
	}
}
