using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014E RID: 334
	[DataObject]
	public class SysAdministratorController
	{
		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000AF6E4 File Offset: 0x000AD8E4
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

		// Token: 0x06002A7F RID: 10879 RVA: 0x000AF754 File Offset: 0x000AD954
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysAdministratorCollection FetchAll()
		{
			SysAdministratorCollection sysAdministratorCollection = new SysAdministratorCollection();
			Query query = new Query(SysAdministrator.Schema);
			sysAdministratorCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysAdministratorCollection;
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000AF788 File Offset: 0x000AD988
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysAdministratorCollection FetchByID(object PkSAdminID)
		{
			return new SysAdministratorCollection().Where("PK_sAdminID", PkSAdminID).Load();
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x000AF7B4 File Offset: 0x000AD9B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysAdministratorCollection FetchByQuery(Query qry)
		{
			SysAdministratorCollection sysAdministratorCollection = new SysAdministratorCollection();
			sysAdministratorCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysAdministratorCollection;
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000AF7DC File Offset: 0x000AD9DC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSAdminID)
		{
			return ActiveRecord<SysAdministrator>.Delete(PkSAdminID) == 1;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000AF7F8 File Offset: 0x000AD9F8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSAdminID)
		{
			return ActiveRecord<SysAdministrator>.Destroy(PkSAdminID) == 1;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000AF814 File Offset: 0x000ADA14
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string PkSAdminID, string FpSBranchID)
		{
			Query query = new Query(SysAdministrator.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkSAdminID", PkSAdminID).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x000AF85C File Offset: 0x000ADA5C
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

		// Token: 0x06002A86 RID: 10886 RVA: 0x000AF8B0 File Offset: 0x000ADAB0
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

		// Token: 0x04000806 RID: 2054
		private SysAdministrator thisSchemaLoad = new SysAdministrator();

		// Token: 0x04000807 RID: 2055
		private string userName = string.Empty;
	}
}
