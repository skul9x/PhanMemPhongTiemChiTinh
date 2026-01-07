using System;
using System.ComponentModel;

namespace VietBaIT.CommonLibrary
{
	// Token: 0x02000058 RID: 88
	public class HisFTPReportProperties
	{
		// Token: 0x0600034B RID: 843 RVA: 0x0001E034 File Offset: 0x0001C234
		public HisFTPReportProperties()
		{
			this.ftpReportServer = "192.168.10.254";
			this.ftpReportUser = "report";
			this.ftpReportPassword = "report";
			this.isftp = false;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0001E06C File Offset: 0x0001C26C
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0001E083 File Offset: 0x0001C283
		[ReadOnly(false)]
		[DisplayName("Địa chỉ server")]
		[Category("Cấu FTP báo cáo ")]
		[Browsable(true)]
		[Description("Địa chỉ server")]
		public string ftpReportServer { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0001E08C File Offset: 0x0001C28C
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0001E0A3 File Offset: 0x0001C2A3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu FTP báo cáo ")]
		[Description("Địa chỉ user")]
		[DisplayName("Địa chỉ user")]
		public string ftpReportUser { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0001E0AC File Offset: 0x0001C2AC
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0001E0C3 File Offset: 0x0001C2C3
		[Description("Địa chỉ password")]
		[Category("Cấu FTP báo cáo ")]
		[Browsable(true)]
		[DisplayName("Địa chỉ password")]
		[ReadOnly(false)]
		public string ftpReportPassword { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0001E0E3 File Offset: 0x0001C2E3
		[Browsable(true)]
		[Category("Cấu FTP báo cáo ")]
		[Description("Lấy file từ server Ftp")]
		[DisplayName("Lấy file từ server Ftp")]
		[ReadOnly(false)]
		public bool isftp { get; set; }

		// Token: 0x04000219 RID: 537
		private string _characteristics;
	}
}
