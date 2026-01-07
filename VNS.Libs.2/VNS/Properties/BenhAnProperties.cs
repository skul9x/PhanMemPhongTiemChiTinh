using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000008 RID: 8
	public class BenhAnProperties
	{
		// Token: 0x06000092 RID: 146 RVA: 0x0000393C File Offset: 0x00001B3C
		public BenhAnProperties()
		{
			this.TudongInngaysaukhiLuu = true;
			this.Tudongthoatformngaysaukhiluu = true;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003958 File Offset: 0x00001B58
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000396F File Offset: 0x00001B6F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Bệnh án")]
		[Description("Tự động in bệnh án ngay sau khi lưu")]
		[DisplayName("In ngay sau khi lưu")]
		public bool TudongInngaysaukhiLuu { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003978 File Offset: 0x00001B78
		// (set) Token: 0x06000096 RID: 150 RVA: 0x0000398F File Offset: 0x00001B8F
		[ReadOnly(false)]
		[DisplayName("Thoát khỏi chức năng ngay sau khi lưu")]
		[Description("Tự động thoát khỏi chức năng ngay sau khi lưu")]
		[Category("Cấu hình Bệnh án")]
		[Browsable(true)]
		public bool Tudongthoatformngaysaukhiluu { get; set; }
	}
}
