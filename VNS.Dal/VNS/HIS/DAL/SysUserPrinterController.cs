using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A2 RID: 418
	[DataObject]
	public class SysUserPrinterController
	{
		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x000C35FC File Offset: 0x000C17FC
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

		// Token: 0x06003196 RID: 12694 RVA: 0x000C366C File Offset: 0x000C186C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysUserPrinterCollection FetchAll()
		{
			SysUserPrinterCollection sysUserPrinterCollection = new SysUserPrinterCollection();
			Query query = new Query(SysUserPrinter.Schema);
			sysUserPrinterCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysUserPrinterCollection;
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000C36A0 File Offset: 0x000C18A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserPrinterCollection FetchByID(object SysUserName)
		{
			return new SysUserPrinterCollection().Where("Sys_UserName", SysUserName).Load();
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000C36CC File Offset: 0x000C18CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysUserPrinterCollection FetchByQuery(Query qry)
		{
			SysUserPrinterCollection sysUserPrinterCollection = new SysUserPrinterCollection();
			sysUserPrinterCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysUserPrinterCollection;
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000C36F4 File Offset: 0x000C18F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SysUserName)
		{
			return ActiveRecord<SysUserPrinter>.Delete(SysUserName) == 1;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000C3710 File Offset: 0x000C1910
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SysUserName)
		{
			return ActiveRecord<SysUserPrinter>.Destroy(SysUserName) == 1;
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000C372C File Offset: 0x000C192C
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

		// Token: 0x0600319C RID: 12700 RVA: 0x000C378C File Offset: 0x000C198C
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

		// Token: 0x040008D1 RID: 2257
		private SysUserPrinter thisSchemaLoad = new SysUserPrinter();

		// Token: 0x040008D2 RID: 2258
		private string userName = string.Empty;
	}
}
