using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021E RID: 542
	[DataObject]
	public class SysSystemParameterController
	{
		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x060044A9 RID: 17577 RVA: 0x00118390 File Offset: 0x00116590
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

		// Token: 0x060044AA RID: 17578 RVA: 0x00118400 File Offset: 0x00116600
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysSystemParameterCollection FetchAll()
		{
			SysSystemParameterCollection sysSystemParameterCollection = new SysSystemParameterCollection();
			Query query = new Query(SysSystemParameter.Schema);
			sysSystemParameterCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysSystemParameterCollection;
		}

		// Token: 0x060044AB RID: 17579 RVA: 0x00118434 File Offset: 0x00116634
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSystemParameterCollection FetchByID(object Id)
		{
			return new SysSystemParameterCollection().Where("ID", Id).Load();
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x00118460 File Offset: 0x00116660
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSystemParameterCollection FetchByQuery(Query qry)
		{
			SysSystemParameterCollection sysSystemParameterCollection = new SysSystemParameterCollection();
			sysSystemParameterCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysSystemParameterCollection;
		}

		// Token: 0x060044AD RID: 17581 RVA: 0x00118488 File Offset: 0x00116688
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysSystemParameter>.Delete(Id) == 1;
		}

		// Token: 0x060044AE RID: 17582 RVA: 0x001184A4 File Offset: 0x001166A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysSystemParameter>.Destroy(Id) == 1;
		}

		// Token: 0x060044AF RID: 17583 RVA: 0x001184C0 File Offset: 0x001166C0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string FpSBranchID, string SName, string SDataType, string SValue, int IMonth, int IYear, short IStatus, string SDesc)
		{
			new SysSystemParameter
			{
				FpSBranchID = FpSBranchID,
				SName = SName,
				SDataType = SDataType,
				SValue = SValue,
				IMonth = IMonth,
				IYear = IYear,
				IStatus = IStatus,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x060044B0 RID: 17584 RVA: 0x00118528 File Offset: 0x00116728
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string FpSBranchID, string SName, string SDataType, string SValue, int IMonth, int IYear, short IStatus, string SDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.MarkOld();
			sysSystemParameter.IsLoaded = true;
			sysSystemParameter.Id = Id;
			sysSystemParameter.FpSBranchID = FpSBranchID;
			sysSystemParameter.SName = SName;
			sysSystemParameter.SDataType = SDataType;
			sysSystemParameter.SValue = SValue;
			sysSystemParameter.IMonth = IMonth;
			sysSystemParameter.IYear = IYear;
			sysSystemParameter.IStatus = IStatus;
			sysSystemParameter.SDesc = SDesc;
			sysSystemParameter.Save(this.UserName);
		}

		// Token: 0x04000CD7 RID: 3287
		private SysSystemParameter thisSchemaLoad = new SysSystemParameter();

		// Token: 0x04000CD8 RID: 3288
		private string userName = string.Empty;
	}
}
