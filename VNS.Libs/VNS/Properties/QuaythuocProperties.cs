using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000070 RID: 112
	public class QuaythuocProperties
	{
		// Token: 0x06000353 RID: 851 RVA: 0x0001CC8C File Offset: 0x0001AE8C
		public QuaythuocProperties()
		{
			this.Tudongthanhtoan = false;
			this.Themmoilientuc = false;
			this.TudonginBienlai = true;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0001CCC7 File Offset: 0x0001AEC7
		[Category("Cấu hình quầy thuốc")]
		[Description("Thanh toán ngay sau khi ghi")]
		[DisplayName("Thanh toán ngay sau khi ghi")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Tudongthanhtoan { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0001CCD0 File Offset: 0x0001AED0
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0001CCE7 File Offset: 0x0001AEE7
		[DisplayName("In biên lai ngay sau khi thanh toán")]
		[Description("In biên lai ngay sau khi thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quầy thuốc")]
		public bool TudonginBienlai { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0001CCF0 File Offset: 0x0001AEF0
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0001CD07 File Offset: 0x0001AF07
		[ReadOnly(false)]
		[Description("Thêm mới liên tục")]
		[DisplayName("Thêm mới liên tục")]
		[Browsable(true)]
		[Category("Cấu hình quầy thuốc")]
		public bool Themmoilientuc { get; set; }
	}
}
