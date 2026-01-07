using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200005E RID: 94
	public static class LablinkBusinessConfig
	{
		// Token: 0x06000383 RID: 899 RVA: 0x0001E2BC File Offset: 0x0001C4BC
		static LablinkBusinessConfig()
		{
			try
			{
				LablinkBusinessConfig.ServiceBusiness = new Config("App.Config", "LABLinkBusiness");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0001E2F8 File Offset: 0x0001C4F8
		public static string GetReportType()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("ReportType").ToString();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001E320 File Offset: 0x0001C520
		public static string GetParentBranchName()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("ParentBranch").ToString();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001E348 File Offset: 0x0001C548
		public static string GetBranchName()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("Branch").ToString();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001E370 File Offset: 0x0001C570
		public static string GetAddress()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("Address").ToString();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001E398 File Offset: 0x0001C598
		public static string GetPhone()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("Phone").ToString();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001E3C0 File Offset: 0x0001C5C0
		public static string GetStyle()
		{
			return LablinkBusinessConfig.ServiceBusiness.Get("eStyle").ToString();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001E3E8 File Offset: 0x0001C5E8
		public static bool SetReportType(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("ReportType", value);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001E40C File Offset: 0x0001C60C
		public static bool SetParentBanch(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("ParentBranch", value);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001E430 File Offset: 0x0001C630
		public static bool SetBanch(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("Branch", value);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001E454 File Offset: 0x0001C654
		public static bool SetAddress(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("Address", value);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001E478 File Offset: 0x0001C678
		public static bool SetPhone(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("Phone", value);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001E49C File Offset: 0x0001C69C
		public static bool SetStyle(string value)
		{
			return LablinkBusinessConfig.ServiceBusiness.Set("eStyle", value);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001E4BE File Offset: 0x0001C6BE
		public static void SaveConfig()
		{
			LablinkBusinessConfig.ServiceBusiness.SaveConfig();
		}

		// Token: 0x04000222 RID: 546
		private const string StrLabLinkBusiness = "LABLinkBusiness";

		// Token: 0x04000223 RID: 547
		private const string FileName = "App.Config";

		// Token: 0x04000224 RID: 548
		private const string ReportType = "ReportType";

		// Token: 0x04000225 RID: 549
		private const string ParentBranch = "ParentBranch";

		// Token: 0x04000226 RID: 550
		private const string Branch = "Branch";

		// Token: 0x04000227 RID: 551
		private const string Address = "Address";

		// Token: 0x04000228 RID: 552
		private const string Phone = "Phone";

		// Token: 0x04000229 RID: 553
		private const string EStyle = "eStyle";

		// Token: 0x0400022A RID: 554
		private static readonly Config ServiceBusiness;
	}
}
