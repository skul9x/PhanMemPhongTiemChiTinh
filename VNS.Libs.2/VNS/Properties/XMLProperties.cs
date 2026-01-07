using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000028 RID: 40
	public class XMLProperties
	{
		// Token: 0x0600031C RID: 796 RVA: 0x00006E68 File Offset: 0x00005068
		public XMLProperties()
		{
			this.ChonduongdanFileChiTiet917 = "C:\\CHITIET\\917";
			this.ChonduongdanFileChiTiet9324 = "C:\\CHITIET\\9324";
			this.ChonduongdanFileTonghop = "C:\\TONGHOP";
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00006E98 File Offset: 0x00005098
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00006EAF File Offset: 0x000050AF
		[ReadOnly(false)]
		[Category("Cấu hình xuất File XML")]
		[Description("Điền vào đường dẫn File XML theo 917 chi tiết  xuất ra")]
		[DisplayName("Điền vào đường dẫn File XML")]
		[Browsable(true)]
		public string ChonduongdanFileChiTiet917 { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00006EB8 File Offset: 0x000050B8
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00006ECF File Offset: 0x000050CF
		[DisplayName("Điền vào đường dẫn File XML")]
		[Description("Điền vào đường dẫn File XML tổng hợp xuất ra")]
		[Browsable(true)]
		[Category("Cấu hình xuất File XML")]
		[ReadOnly(false)]
		public string ChonduongdanFileTonghop { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00006ED8 File Offset: 0x000050D8
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00006EEF File Offset: 0x000050EF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xuất File XML")]
		[Description("Điền vào đường dẫn File XML theo 9324 chi tiết xuất ra")]
		[DisplayName("Điền vào đường dẫn File XML")]
		public string ChonduongdanFileChiTiet9324 { get; set; }
	}
}
