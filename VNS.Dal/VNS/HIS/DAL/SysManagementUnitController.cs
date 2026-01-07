using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000172 RID: 370
	[DataObject]
	public class SysManagementUnitController
	{
		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000B7C50 File Offset: 0x000B5E50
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

		// Token: 0x06002D84 RID: 11652 RVA: 0x000B7CC0 File Offset: 0x000B5EC0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysManagementUnitCollection FetchAll()
		{
			SysManagementUnitCollection sysManagementUnitCollection = new SysManagementUnitCollection();
			Query query = new Query(SysManagementUnit.Schema);
			sysManagementUnitCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysManagementUnitCollection;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000B7CF4 File Offset: 0x000B5EF4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysManagementUnitCollection FetchByID(object PkSBranchID)
		{
			return new SysManagementUnitCollection().Where("PK_sBranchID", PkSBranchID).Load();
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000B7D20 File Offset: 0x000B5F20
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysManagementUnitCollection FetchByQuery(Query qry)
		{
			SysManagementUnitCollection sysManagementUnitCollection = new SysManagementUnitCollection();
			sysManagementUnitCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysManagementUnitCollection;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000B7D48 File Offset: 0x000B5F48
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkSBranchID)
		{
			return ActiveRecord<SysManagementUnit>.Delete(PkSBranchID) == 1;
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000B7D64 File Offset: 0x000B5F64
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkSBranchID)
		{
			return ActiveRecord<SysManagementUnit>.Destroy(PkSBranchID) == 1;
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000B7D80 File Offset: 0x000B5F80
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

		// Token: 0x06002D8A RID: 11658 RVA: 0x000B7E94 File Offset: 0x000B6094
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

		// Token: 0x0400085B RID: 2139
		private SysManagementUnit thisSchemaLoad = new SysManagementUnit();

		// Token: 0x0400085C RID: 2140
		private string userName = string.Empty;
	}
}
