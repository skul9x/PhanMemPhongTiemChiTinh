using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000232 RID: 562
	[DataObject]
	public class SysUserPrinterController
	{
		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x0600465B RID: 18011 RVA: 0x0011D064 File Offset: 0x0011B264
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

		// Token: 0x0600465C RID: 18012 RVA: 0x0011D0D4 File Offset: 0x0011B2D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysUserPrinterCollection FetchAll()
		{
			SysUserPrinterCollection sysUserPrinterCollection = new SysUserPrinterCollection();
			Query query = new Query(SysUserPrinter.Schema);
			sysUserPrinterCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysUserPrinterCollection;
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x0011D108 File Offset: 0x0011B308
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserPrinterCollection FetchByID(object SysUserName)
		{
			return new SysUserPrinterCollection().Where("Sys_UserName", SysUserName).Load();
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x0011D134 File Offset: 0x0011B334
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserPrinterCollection FetchByQuery(Query qry)
		{
			SysUserPrinterCollection sysUserPrinterCollection = new SysUserPrinterCollection();
			sysUserPrinterCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysUserPrinterCollection;
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x0011D15C File Offset: 0x0011B35C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SysUserName)
		{
			return ActiveRecord<SysUserPrinter>.Delete(SysUserName) == 1;
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x0011D178 File Offset: 0x0011B378
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SysUserName)
		{
			return ActiveRecord<SysUserPrinter>.Destroy(SysUserName) == 1;
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x0011D194 File Offset: 0x0011B394
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SysUserName, int? PagerCopy, string PrinterName, string AccountName, string CreatedBy, string InsuranceBy, string HospitalBy)
		{
			new SysUserPrinter
			{
				SysUserName = SysUserName,
				PagerCopy = PagerCopy,
				PrinterName = PrinterName,
				AccountName = AccountName,
				CreatedBy = CreatedBy,
				InsuranceBy = InsuranceBy,
				HospitalBy = HospitalBy
			}.Save(this.UserName);
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x0011D1F4 File Offset: 0x0011B3F4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string SysUserName, int? PagerCopy, string PrinterName, string AccountName, string CreatedBy, string InsuranceBy, string HospitalBy)
		{
			SysUserPrinter sysUserPrinter = new SysUserPrinter();
			sysUserPrinter.MarkOld();
			sysUserPrinter.IsLoaded = true;
			sysUserPrinter.SysUserName = SysUserName;
			sysUserPrinter.PagerCopy = PagerCopy;
			sysUserPrinter.PrinterName = PrinterName;
			sysUserPrinter.AccountName = AccountName;
			sysUserPrinter.CreatedBy = CreatedBy;
			sysUserPrinter.InsuranceBy = InsuranceBy;
			sysUserPrinter.HospitalBy = HospitalBy;
			sysUserPrinter.Save(this.UserName);
		}

		// Token: 0x04000D08 RID: 3336
		private SysUserPrinter thisSchemaLoad = new SysUserPrinter();

		// Token: 0x04000D09 RID: 3337
		private string userName = string.Empty;
	}
}
