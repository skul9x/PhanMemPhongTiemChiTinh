using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019E RID: 414
	[DataObject]
	public class SysUserController
	{
		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x000C2728 File Offset: 0x000C0928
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

		// Token: 0x06003141 RID: 12609 RVA: 0x000C2798 File Offset: 0x000C0998
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysUserCollection FetchAll()
		{
			SysUserCollection sysUserCollection = new SysUserCollection();
			Query query = new Query(SysUser.Schema);
			sysUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysUserCollection;
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x000C27CC File Offset: 0x000C09CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserCollection FetchByID(object PkSuid)
		{
			return new SysUserCollection().Where("PK_sUID", PkSuid).Load();
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x000C27F8 File Offset: 0x000C09F8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserCollection FetchByQuery(Query qry)
		{
			SysUserCollection sysUserCollection = new SysUserCollection();
			sysUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysUserCollection;
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x000C2820 File Offset: 0x000C0A20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSuid)
		{
			return ActiveRecord<SysUser>.Delete(PkSuid) == 1;
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x000C283C File Offset: 0x000C0A3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSuid)
		{
			return ActiveRecord<SysUser>.Destroy(PkSuid) == 1;
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x000C2858 File Offset: 0x000C0A58
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string PkSuid, string FpSBranchID)
		{
			Query query = new Query(SysUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkSuid", PkSuid).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x000C28A0 File Offset: 0x000C0AA0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string PkSuid, string FpSBranchID, string SPwd, string SFullName, string SDepart, DateTime? TDateCreated, short? ISecurityLevel, string SDesc, string DelegateUser)
		{
			new SysUser
			{
				PkSuid = PkSuid,
				FpSBranchID = FpSBranchID,
				SPwd = SPwd,
				SFullName = SFullName,
				SDepart = SDepart,
				TDateCreated = TDateCreated,
				ISecurityLevel = ISecurityLevel,
				SDesc = SDesc,
				DelegateUser = DelegateUser
			}.Save(this.UserName);
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x000C2910 File Offset: 0x000C0B10
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string PkSuid, string FpSBranchID, string SPwd, string SFullName, string SDepart, DateTime? TDateCreated, short? ISecurityLevel, string SDesc, string DelegateUser)
		{
			SysUser sysUser = new SysUser();
			sysUser.MarkOld();
			sysUser.IsLoaded = true;
			sysUser.PkSuid = PkSuid;
			sysUser.FpSBranchID = FpSBranchID;
			sysUser.SPwd = SPwd;
			sysUser.SFullName = SFullName;
			sysUser.SDepart = SDepart;
			sysUser.TDateCreated = TDateCreated;
			sysUser.ISecurityLevel = ISecurityLevel;
			sysUser.SDesc = SDesc;
			sysUser.DelegateUser = DelegateUser;
			sysUser.Save(this.UserName);
		}

		// Token: 0x040008C8 RID: 2248
		private SysUser thisSchemaLoad = new SysUser();

		// Token: 0x040008C9 RID: 2249
		private string userName = string.Empty;
	}
}
