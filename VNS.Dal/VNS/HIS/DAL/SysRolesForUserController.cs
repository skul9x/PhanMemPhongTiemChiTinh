using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000182 RID: 386
	[DataObject]
	public class SysRolesForUserController
	{
		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x000BC3FC File Offset: 0x000BA5FC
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

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000BC46C File Offset: 0x000BA66C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysRolesForUserCollection FetchAll()
		{
			SysRolesForUserCollection sysRolesForUserCollection = new SysRolesForUserCollection();
			Query query = new Query(SysRolesForUser.Schema);
			sysRolesForUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysRolesForUserCollection;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000BC4A0 File Offset: 0x000BA6A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRolesForUserCollection FetchByID(object SUID)
		{
			return new SysRolesForUserCollection().Where("sUID", SUID).Load();
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000BC4CC File Offset: 0x000BA6CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRolesForUserCollection FetchByQuery(Query qry)
		{
			SysRolesForUserCollection sysRolesForUserCollection = new SysRolesForUserCollection();
			sysRolesForUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysRolesForUserCollection;
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000BC4F4 File Offset: 0x000BA6F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SUID)
		{
			return ActiveRecord<SysRolesForUser>.Delete(SUID) == 1;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000BC510 File Offset: 0x000BA710
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SUID)
		{
			return ActiveRecord<SysRolesForUser>.Destroy(SUID) == 1;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000BC52C File Offset: 0x000BA72C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string SUID, long IRoleID, long IParentRoleID, string FpSBranchID)
		{
			Query query = new Query(SysRolesForUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("SUID", SUID).AND("IRoleID", IRoleID).AND("IParentRoleID", IParentRoleID).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000BC594 File Offset: 0x000BA794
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

		// Token: 0x06002F00 RID: 12032 RVA: 0x000BC5D8 File Offset: 0x000BA7D8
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

		// Token: 0x0400088B RID: 2187
		private SysRolesForUser thisSchemaLoad = new SysRolesForUser();

		// Token: 0x0400088C RID: 2188
		private string userName = string.Empty;
	}
}
