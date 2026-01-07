using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022E RID: 558
	[DataObject]
	public class SysUserController
	{
		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x0011C190 File Offset: 0x0011A390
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

		// Token: 0x06004607 RID: 17927 RVA: 0x0011C200 File Offset: 0x0011A400
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysUserCollection FetchAll()
		{
			SysUserCollection sysUserCollection = new SysUserCollection();
			Query query = new Query(SysUser.Schema);
			sysUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysUserCollection;
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x0011C234 File Offset: 0x0011A434
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserCollection FetchByID(object PkSuid)
		{
			return new SysUserCollection().Where("PK_sUID", PkSuid).Load();
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x0011C260 File Offset: 0x0011A460
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserCollection FetchByQuery(Query qry)
		{
			SysUserCollection sysUserCollection = new SysUserCollection();
			sysUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysUserCollection;
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x0011C288 File Offset: 0x0011A488
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSuid)
		{
			return ActiveRecord<SysUser>.Delete(PkSuid) == 1;
		}

		// Token: 0x0600460B RID: 17931 RVA: 0x0011C2A4 File Offset: 0x0011A4A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSuid)
		{
			return ActiveRecord<SysUser>.Destroy(PkSuid) == 1;
		}

		// Token: 0x0600460C RID: 17932 RVA: 0x0011C2C0 File Offset: 0x0011A4C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string PkSuid, string FpSBranchID)
		{
			Query query = new Query(SysUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkSuid", PkSuid).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x0011C308 File Offset: 0x0011A508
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

		// Token: 0x0600460E RID: 17934 RVA: 0x0011C378 File Offset: 0x0011A578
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

		// Token: 0x04000CFF RID: 3327
		private SysUser thisSchemaLoad = new SysUser();

		// Token: 0x04000D00 RID: 3328
		private string userName = string.Empty;
	}
}
