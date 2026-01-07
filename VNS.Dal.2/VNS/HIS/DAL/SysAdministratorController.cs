using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D6 RID: 470
	[DataObject]
	public class SysAdministratorController
	{
		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06003E96 RID: 16022 RVA: 0x0010728C File Offset: 0x0010548C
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

		// Token: 0x06003E97 RID: 16023 RVA: 0x001072FC File Offset: 0x001054FC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysAdministratorCollection FetchAll()
		{
			SysAdministratorCollection sysAdministratorCollection = new SysAdministratorCollection();
			Query query = new Query(SysAdministrator.Schema);
			sysAdministratorCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysAdministratorCollection;
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x00107330 File Offset: 0x00105530
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysAdministratorCollection FetchByID(object PkSAdminID)
		{
			return new SysAdministratorCollection().Where("PK_sAdminID", PkSAdminID).Load();
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x0010735C File Offset: 0x0010555C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysAdministratorCollection FetchByQuery(Query qry)
		{
			SysAdministratorCollection sysAdministratorCollection = new SysAdministratorCollection();
			sysAdministratorCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysAdministratorCollection;
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x00107384 File Offset: 0x00105584
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSAdminID)
		{
			return ActiveRecord<SysAdministrator>.Delete(PkSAdminID) == 1;
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x001073A0 File Offset: 0x001055A0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSAdminID)
		{
			return ActiveRecord<SysAdministrator>.Destroy(PkSAdminID) == 1;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x001073BC File Offset: 0x001055BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string PkSAdminID, string FpSBranchID)
		{
			Query query = new Query(SysAdministrator.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkSAdminID", PkSAdminID).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x00107404 File Offset: 0x00105604
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string PkSAdminID, string FpSBranchID, string PkSCreator, string SPWD, int? IMonth, int? IYear)
		{
			new SysAdministrator
			{
				PkSAdminID = PkSAdminID,
				FpSBranchID = FpSBranchID,
				PkSCreator = PkSCreator,
				SPWD = SPWD,
				IMonth = IMonth,
				IYear = IYear
			}.Save(this.UserName);
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x00107458 File Offset: 0x00105658
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string PkSAdminID, string FpSBranchID, string PkSCreator, string SPWD, int? IMonth, int? IYear)
		{
			SysAdministrator sysAdministrator = new SysAdministrator();
			sysAdministrator.MarkOld();
			sysAdministrator.IsLoaded = true;
			sysAdministrator.PkSAdminID = PkSAdminID;
			sysAdministrator.FpSBranchID = FpSBranchID;
			sysAdministrator.PkSCreator = PkSCreator;
			sysAdministrator.SPWD = SPWD;
			sysAdministrator.IMonth = IMonth;
			sysAdministrator.IYear = IYear;
			sysAdministrator.Save(this.UserName);
		}

		// Token: 0x04000C29 RID: 3113
		private SysAdministrator thisSchemaLoad = new SysAdministrator();

		// Token: 0x04000C2A RID: 3114
		private string userName = string.Empty;
	}
}
