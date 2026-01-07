using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000086 RID: 134
	public class XMLProperties
	{
		// Token: 0x060006A2 RID: 1698 RVA: 0x00023F88 File Offset: 0x00022188
		public XMLProperties()
		{
			this.ChonduongdanFileChiTiet917 = "C:\\CHITIET\\917";
			this.ChonduongdanFileChiTiet9324 = "C:\\CHITIET\\9324";
			this.ChonduongdanFileTonghop = "C:\\TONGHOP";
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00023FB8 File Offset: 0x000221B8
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00023FCF File Offset: 0x000221CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xuất File XML")]
		[Description("Điền vào đường dẫn File XML theo 917 chi tiết  xuất ra")]
		[DisplayName("Điền vào đường dẫn File XML")]
		public string ChonduongdanFileChiTiet917 { get; set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00023FD8 File Offset: 0x000221D8
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00023FEF File Offset: 0x000221EF
		[Category("Cấu hình xuất File XML")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Điền vào đường dẫn File XML tổng hợp xuất ra")]
		[DisplayName("Điền vào đường dẫn File XML")]
		public string ChonduongdanFileTonghop { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00023FF8 File Offset: 0x000221F8
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0002400F File Offset: 0x0002220F
		[Category("Cấu hình xuất File XML")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Điền vào đường dẫn File XML theo 9324 chi tiết xuất ra")]
		[DisplayName("Điền vào đường dẫn File XML")]
		public string ChonduongdanFileChiTiet9324 { get; set; }
	}
}
