using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FE RID: 510
	[DataObject]
	public class SysManagementUnitController
	{
		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x00110758 File Offset: 0x0010E958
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

		// Token: 0x060041F3 RID: 16883 RVA: 0x001107C8 File Offset: 0x0010E9C8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysManagementUnitCollection FetchAll()
		{
			SysManagementUnitCollection sysManagementUnitCollection = new SysManagementUnitCollection();
			Query query = new Query(SysManagementUnit.Schema);
			sysManagementUnitCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysManagementUnitCollection;
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x001107FC File Offset: 0x0010E9FC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysManagementUnitCollection FetchByID(object PkSBranchID)
		{
			return new SysManagementUnitCollection().Where("PK_sBranchID", PkSBranchID).Load();
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x00110828 File Offset: 0x0010EA28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysManagementUnitCollection FetchByQuery(Query qry)
		{
			SysManagementUnitCollection sysManagementUnitCollection = new SysManagementUnitCollection();
			sysManagementUnitCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysManagementUnitCollection;
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x00110850 File Offset: 0x0010EA50
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSBranchID)
		{
			return ActiveRecord<SysManagementUnit>.Delete(PkSBranchID) == 1;
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x0011086C File Offset: 0x0010EA6C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSBranchID)
		{
			return ActiveRecord<SysManagementUnit>.Destroy(PkSBranchID) == 1;
		}

		// Token: 0x060041F8 RID: 16888 RVA: 0x00110888 File Offset: 0x0010EA88
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string PkSBranchID, string SName, string SParentBranchName, string FpSUpBranchID, int? IntLevel, string SAddress, string SPhone, string SBussinessPhone, string SHotPhone, string SDutyPhone, string SFAX, string SEMAIL, string STaxCode, string SAccountID, string SRepresentative, string SPosition, string SProxyNumber, DateTime? TDateMandate, string SMandateUnitName, string SMandateUnitAddress, DateTime? TInvalidDate, DateTime? TInputDate, string STyper, string SBankCode, string SLandSurveyUnitCode, string Website, byte[] Logo)
		{
			new SysManagementUnit
			{
				PkSBranchID = PkSBranchID,
				SName = SName,
				SParentBranchName = SParentBranchName,
				FpSUpBranchID = FpSUpBranchID,
				IntLevel = IntLevel,
				SAddress = SAddress,
				SPhone = SPhone,
				SBussinessPhone = SBussinessPhone,
				SHotPhone = SHotPhone,
				SDutyPhone = SDutyPhone,
				SFAX = SFAX,
				SEMAIL = SEMAIL,
				STaxCode = STaxCode,
				SAccountID = SAccountID,
				SRepresentative = SRepresentative,
				SPosition = SPosition,
				SProxyNumber = SProxyNumber,
				TDateMandate = TDateMandate,
				SMandateUnitName = SMandateUnitName,
				SMandateUnitAddress = SMandateUnitAddress,
				TInvalidDate = TInvalidDate,
				TInputDate = TInputDate,
				STyper = STyper,
				SBankCode = SBankCode,
				SLandSurveyUnitCode = SLandSurveyUnitCode,
				Website = Website,
				Logo = Logo
			}.Save(this.UserName);
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x0011099C File Offset: 0x0010EB9C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string PkSBranchID, string SName, string SParentBranchName, string FpSUpBranchID, int? IntLevel, string SAddress, string SPhone, string SBussinessPhone, string SHotPhone, string SDutyPhone, string SFAX, string SEMAIL, string STaxCode, string SAccountID, string SRepresentative, string SPosition, string SProxyNumber, DateTime? TDateMandate, string SMandateUnitName, string SMandateUnitAddress, DateTime? TInvalidDate, DateTime? TInputDate, string STyper, string SBankCode, string SLandSurveyUnitCode, string Website, byte[] Logo)
		{
			SysManagementUnit sysManagementUnit = new SysManagementUnit();
			sysManagementUnit.MarkOld();
			sysManagementUnit.IsLoaded = true;
			sysManagementUnit.PkSBranchID = PkSBranchID;
			sysManagementUnit.SName = SName;
			sysManagementUnit.SParentBranchName = SParentBranchName;
			sysManagementUnit.FpSUpBranchID = FpSUpBranchID;
			sysManagementUnit.IntLevel = IntLevel;
			sysManagementUnit.SAddress = SAddress;
			sysManagementUnit.SPhone = SPhone;
			sysManagementUnit.SBussinessPhone = SBussinessPhone;
			sysManagementUnit.SHotPhone = SHotPhone;
			sysManagementUnit.SDutyPhone = SDutyPhone;
			sysManagementUnit.SFAX = SFAX;
			sysManagementUnit.SEMAIL = SEMAIL;
			sysManagementUnit.STaxCode = STaxCode;
			sysManagementUnit.SAccountID = SAccountID;
			sysManagementUnit.SRepresentative = SRepresentative;
			sysManagementUnit.SPosition = SPosition;
			sysManagementUnit.SProxyNumber = SProxyNumber;
			sysManagementUnit.TDateMandate = TDateMandate;
			sysManagementUnit.SMandateUnitName = SMandateUnitName;
			sysManagementUnit.SMandateUnitAddress = SMandateUnitAddress;
			sysManagementUnit.TInvalidDate = TInvalidDate;
			sysManagementUnit.TInputDate = TInputDate;
			sysManagementUnit.STyper = STyper;
			sysManagementUnit.SBankCode = SBankCode;
			sysManagementUnit.SLandSurveyUnitCode = SLandSurveyUnitCode;
			sysManagementUnit.Website = Website;
			sysManagementUnit.Logo = Logo;
			sysManagementUnit.Save(this.UserName);
		}

		// Token: 0x04000C88 RID: 3208
		private SysManagementUnit thisSchemaLoad = new SysManagementUnit();

		// Token: 0x04000C89 RID: 3209
		private string userName = string.Empty;
	}
}
