using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200001F RID: 31
	public class KetNoiTienIchProperties1
	{
		// Token: 0x0600028D RID: 653 RVA: 0x00006334 File Offset: 0x00004534
		public KetNoiTienIchProperties1()
		{
			this.TuNgay = DateTime.Now;
			this.DenNgay = DateTime.Now;
			this.IsTuNgay = false;
			this.IsNhapLienTuc = false;
			this.WithSpliper = 400;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00006374 File Offset: 0x00004574
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000638B File Offset: 0x0000458B
		public DateTime TuNgay { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00006394 File Offset: 0x00004594
		// (set) Token: 0x06000291 RID: 657 RVA: 0x000063AB File Offset: 0x000045AB
		public DateTime DenNgay { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000063B4 File Offset: 0x000045B4
		// (set) Token: 0x06000293 RID: 659 RVA: 0x000063CB File Offset: 0x000045CB
		public bool IsTuNgay { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000294 RID: 660 RVA: 0x000063D4 File Offset: 0x000045D4
		// (set) Token: 0x06000295 RID: 661 RVA: 0x000063EB File Offset: 0x000045EB
		public int WithSpliper { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000296 RID: 662 RVA: 0x000063F4 File Offset: 0x000045F4
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000640B File Offset: 0x0000460B
		public bool IsNhapLienTuc { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00006414 File Offset: 0x00004614
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000642B File Offset: 0x0000462B
		[Category("Cấu tên đăng nhập ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên đăng nhập của user name khi đăng nhập login")]
		[DisplayName("UserName")]
		public string sUserName { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00006434 File Offset: 0x00004634
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000644B File Offset: 0x0000464B
		[ReadOnly(false)]
		[DisplayName("Remember me")]
		[Browsable(true)]
		[Category("Cấu tên đăng nhập ")]
		[Description("Nhớ khi đăng nhập")]
		public bool IsRemember { get; set; }
	}
}
