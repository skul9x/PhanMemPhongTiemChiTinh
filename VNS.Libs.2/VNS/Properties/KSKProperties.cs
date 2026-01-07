using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200001B RID: 27
	public class KSKProperties
	{
		// Token: 0x0600022D RID: 557 RVA: 0x00005B98 File Offset: 0x00003D98
		public KSKProperties()
		{
			this.KiemtraTrangThaiCuachidinhkhixoa = true;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00005BAC File Offset: 0x00003DAC
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00005BC3 File Offset: 0x00003DC3
		[Browsable(true)]
		[Description("Nếu là true là kiểm tra, false là không kiểm tra")]
		[Category("Cấu hình Khám Sức Khỏe")]
		[DisplayName("Kiểm tra trạng thái xét nghiệm đã được thực hiện trước khi xóa!")]
		[ReadOnly(false)]
		public bool KiemtraTrangThaiCuachidinhkhixoa { get; set; }
	}
}
