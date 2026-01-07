using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000212 RID: 530
	[DataObject]
	public class SysRolesForUserController
	{
		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x00115E64 File Offset: 0x00114064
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

		// Token: 0x060043BF RID: 17343 RVA: 0x00115ED4 File Offset: 0x001140D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysRolesForUserCollection FetchAll()
		{
			SysRolesForUserCollection sysRolesForUserCollection = new SysRolesForUserCollection();
			Query query = new Query(SysRolesForUser.Schema);
			sysRolesForUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysRolesForUserCollection;
		}

		// Token: 0x060043C0 RID: 17344 RVA: 0x00115F08 File Offset: 0x00114108
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRolesForUserCollection FetchByID(object SUID)
		{
			return new SysRolesForUserCollection().Where("sUID", SUID).Load();
		}

		// Token: 0x060043C1 RID: 17345 RVA: 0x00115F34 File Offset: 0x00114134
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRolesForUserCollection FetchByQuery(Query qry)
		{
			SysRolesForUserCollection sysRolesForUserCollection = new SysRolesForUserCollection();
			sysRolesForUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysRolesForUserCollection;
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x00115F5C File Offset: 0x0011415C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SUID)
		{
			return ActiveRecord<SysRolesForUser>.Delete(SUID) == 1;
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x00115F78 File Offset: 0x00114178
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SUID)
		{
			return ActiveRecord<SysRolesForUser>.Destroy(SUID) == 1;
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x00115F94 File Offset: 0x00114194
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string SUID, long IRoleID, long IParentRoleID, string FpSBranchID)
		{
			Query query = new Query(SysRolesForUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("SUID", SUID).AND("IRoleID", IRoleID).AND("IParentRoleID", IParentRoleID).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x00115FFC File Offset: 0x001141FC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SUID, long IRoleID, long IParentRoleID, string FpSBranchID)
		{
			new SysRolesForUser
			{
				SUID = SUID,
				IRoleID = IRoleID,
				IParentRoleID = IParentRoleID,
				FpSBranchID = FpSBranchID
			}.Save(this.UserName);
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x00116040 File Offset: 0x00114240
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string SUID, long IRoleID, long IParentRoleID, string FpSBranchID)
		{
			SysRolesForUser sysRolesForUser = new SysRolesForUser();
			sysRolesForUser.MarkOld();
			sysRolesForUser.IsLoaded = true;
			sysRolesForUser.SUID = SUID;
			sysRolesForUser.IRoleID = IRoleID;
			sysRolesForUser.IParentRoleID = IParentRoleID;
			sysRolesForUser.FpSBranchID = FpSBranchID;
			sysRolesForUser.Save(this.UserName);
		}

		// Token: 0x04000CC2 RID: 3266
		private SysRolesForUser thisSchemaLoad = new SysRolesForUser();

		// Token: 0x04000CC3 RID: 3267
		private string userName = string.Empty;
	}
}
