using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000079 RID: 121
	public class KSKProperties
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x00022CE0 File Offset: 0x00020EE0
		public KSKProperties()
		{
			this.KiemtraTrangThaiCuachidinhkhixoa = true;
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00022CF4 File Offset: 0x00020EF4
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x00022D0B File Offset: 0x00020F0B
		[Category("Cấu hình Khám Sức Khỏe")]
		[DisplayName("Kiểm tra trạng thái xét nghiệm đã được thực hiện trước khi xóa!")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true là kiểm tra, false là không kiểm tra")]
		public bool KiemtraTrangThaiCuachidinhkhixoa { get; set; }
	}
}
