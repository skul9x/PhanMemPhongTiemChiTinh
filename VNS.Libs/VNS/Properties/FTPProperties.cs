using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x02000071 RID: 113
	public class FTPProperties
	{
		// Token: 0x0600035A RID: 858 RVA: 0x0001CD10 File Offset: 0x0001AF10
		public FTPProperties()
		{
			this.IamLocal = false;
			this.Push2FTP = false;
			this.ImageFolder = Application.StartupPath + "\\ImageSA";
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0001CD44 File Offset: 0x0001AF44
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0001CD5B File Offset: 0x0001AF5B
		[Browsable(true)]
		[DisplayName("Local Image Forlder")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("Local Image Forlder")]
		public string ImageFolder { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0001CD64 File Offset: 0x0001AF64
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0001CD7B File Offset: 0x0001AF7B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình FTP")]
		[Description("Sử dụng FTP để nạp ảnh")]
		[DisplayName("Sử dụng FTP để nạp ảnh")]
		public bool IamLocal { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0001CD84 File Offset: 0x0001AF84
		// (set) Token: 0x06000360 RID: 864 RVA: 0x0001CD9B File Offset: 0x0001AF9B
		[Browsable(true)]
		[Description("Đẩy ảnh lên FTP")]
		[DisplayName("Đẩy ảnh lên FTP")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		public bool Push2FTP { get; set; }
	}
}
