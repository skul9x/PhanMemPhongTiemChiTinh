using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000066 RID: 102
	public class BenhAnProperties
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x00020C48 File Offset: 0x0001EE48
		public BenhAnProperties()
		{
			this.TudongInngaysaukhiLuu = true;
			this.Tudongthoatformngaysaukhiluu = true;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00020C64 File Offset: 0x0001EE64
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00020C7B File Offset: 0x0001EE7B
		[Browsable(true)]
		[Category("Cấu hình Bệnh án")]
		[Description("Tự động in bệnh án ngay sau khi lưu")]
		[DisplayName("In ngay sau khi lưu")]
		[ReadOnly(false)]
		public bool TudongInngaysaukhiLuu { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00020C84 File Offset: 0x0001EE84
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00020C9B File Offset: 0x0001EE9B
		[Browsable(true)]
		[DisplayName("Thoát khỏi chức năng ngay sau khi lưu")]
		[ReadOnly(false)]
		[Category("Cấu hình Bệnh án")]
		[Description("Tự động thoát khỏi chức năng ngay sau khi lưu")]
		public bool Tudongthoatformngaysaukhiluu { get; set; }
	}
}
