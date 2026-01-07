using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000069 RID: 105
	public class FTPProperties
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00021084 File Offset: 0x0001F284
		public FTPProperties()
		{
			this.IPAddress = "192.168.1.254";
			this.UID = "user";
			this.PWD = "123456";
			this.UNCPath = "\\\\192.168.1.254\\PACSImage";
			this.IamLocal = false;
			this.Push2FTP = false;
			this.ImageFolder = Application.StartupPath + "\\ImageSA";
			this.PrintAfterSave = false;
			this.PrintPreview = true;
			this.TenmayInPhieutraKQ = "";
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0002110C File Offset: 0x0001F30C
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00021123 File Offset: 0x0001F323
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình FTP")]
		[Description("Tên máy in phiếu trả kết quả")]
		[DisplayName("Tên máy in phiếu trả kết quả")]
		public string TenmayInPhieutraKQ { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0002112C File Offset: 0x0001F32C
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00021143 File Offset: 0x0001F343
		[DisplayName("In ngay sau khi lưu")]
		[Category("Cấu hình FTP")]
		[Description("In ngay sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool PrintAfterSave { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0002114C File Offset: 0x0001F34C
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00021163 File Offset: 0x0001F363
		[DisplayName("Xem trước khi in")]
		[Category("Cấu hình FTP")]
		[Description("Xem trước khi in")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool PrintPreview { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0002116C File Offset: 0x0001F36C
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00021183 File Offset: 0x0001F383
		[Category("Cấu hình FTP")]
		[DisplayName("IPAddress")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("IPAddress")]
		public string IPAddress { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0002118C File Offset: 0x0001F38C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000211A3 File Offset: 0x0001F3A3
		[Category("Cấu hình FTP")]
		[Description("UID")]
		[DisplayName("UID")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string UID { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000211AC File Offset: 0x0001F3AC
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x000211C3 File Offset: 0x0001F3C3
		[DisplayName("PWD")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("PWD")]
		public string PWD { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x000211CC File Offset: 0x0001F3CC
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000211E3 File Offset: 0x0001F3E3
		[Browsable(true)]
		[DisplayName("UNCPath")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("Thư mục share chứa ảnh")]
		public string UNCPath { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000211EC File Offset: 0x0001F3EC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00021203 File Offset: 0x0001F403
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("Thư mục chứa ảnh máy Local dùng để chứa ảnh Download từ FTP")]
		[DisplayName("Local Image Forlder")]
		public string ImageFolder { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0002120C File Offset: 0x0001F40C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00021223 File Offset: 0x0001F423
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("Sử dụng FTP để nạp ảnh")]
		[DisplayName("Sử dụng FTP để nạp ảnh")]
		public bool IamLocal { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0002122C File Offset: 0x0001F42C
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00021243 File Offset: 0x0001F443
		[Description("Đẩy ảnh lên FTP")]
		[Browsable(true)]
		[DisplayName("Đẩy ảnh lên FTP")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		public bool Push2FTP { get; set; }
	}
}
