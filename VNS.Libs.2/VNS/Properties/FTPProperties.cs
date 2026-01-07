using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x0200000B RID: 11
	public class FTPProperties
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00003D78 File Offset: 0x00001F78
		public FTPProperties()
		{
			this.IPAddress = "192.168.1.254";
			this.UID = "user";
			this.PWD = "123456";
			this.UNCPath = "\\\\192.168.1.254\\PACSImage";
			this.UNCFileKetQua = "\\\\192.168.1.254\\FileKetQua";
			this.IamLocal = false;
			this.Push2FTP = false;
			this.ImageFolder = Application.StartupPath + "\\ImageSA";
			this.PrintAfterSave = false;
			this.PrintPreview = true;
			this.TenmayInPhieutraKQ = "";
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003E0C File Offset: 0x0000200C
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00003E23 File Offset: 0x00002023
		[Description("Tên máy in phiếu trả kết quả")]
		[Category("Cấu hình FTP")]
		[DisplayName("Tên máy in phiếu trả kết quả")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TenmayInPhieutraKQ { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00003E2C File Offset: 0x0000202C
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00003E43 File Offset: 0x00002043
		[DisplayName("In ngay sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("In ngay sau khi lưu")]
		[Category("Cấu hình FTP")]
		public bool PrintAfterSave { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00003E4C File Offset: 0x0000204C
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00003E63 File Offset: 0x00002063
		[Category("Cấu hình FTP")]
		[Description("Xem trước khi in")]
		[ReadOnly(false)]
		[DisplayName("Xem trước khi in")]
		[Browsable(true)]
		public bool PrintPreview { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003E6C File Offset: 0x0000206C
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00003E83 File Offset: 0x00002083
		[DisplayName("IPAddress")]
		[Browsable(true)]
		[Description("IPAddress")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		public string IPAddress { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003E8C File Offset: 0x0000208C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00003EA3 File Offset: 0x000020A3
		[Description("UID")]
		[DisplayName("UID")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		public string UID { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00003EAC File Offset: 0x000020AC
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00003EC3 File Offset: 0x000020C3
		[DisplayName("PWD")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("PWD")]
		public string PWD { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003ECC File Offset: 0x000020CC
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003EE3 File Offset: 0x000020E3
		[DisplayName("UNC File kết quả")]
		[ReadOnly(false)]
		[Category("Cấu hình FTP")]
		[Description("Thư mục share chứa file kết quả")]
		[Browsable(true)]
		public string UNCFileKetQua { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003EEC File Offset: 0x000020EC
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00003F03 File Offset: 0x00002103
		[ReadOnly(false)]
		[DisplayName("UNCPath")]
		[Category("Cấu hình FTP")]
		[Description("Thư mục share chứa ảnh")]
		[Browsable(true)]
		public string UNCPath { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003F0C File Offset: 0x0000210C
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00003F23 File Offset: 0x00002123
		[Category("Cấu hình FTP")]
		[DisplayName("Local Image Forlder")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Thư mục chứa ảnh máy Local dùng để chứa ảnh Download từ FTP")]
		public string ImageFolder { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003F2C File Offset: 0x0000212C
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00003F43 File Offset: 0x00002143
		[Browsable(true)]
		[Category("Cấu hình FTP")]
		[ReadOnly(false)]
		[DisplayName("Sử dụng FTP để nạp ảnh")]
		[Description("Sử dụng FTP để nạp ảnh")]
		public bool IamLocal { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003F4C File Offset: 0x0000214C
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00003F63 File Offset: 0x00002163
		[ReadOnly(false)]
		[DisplayName("Đẩy ảnh lên FTP")]
		[Category("Cấu hình FTP")]
		[Description("Đẩy ảnh lên FTP")]
		[Browsable(true)]
		public bool Push2FTP { get; set; }
	}
}
