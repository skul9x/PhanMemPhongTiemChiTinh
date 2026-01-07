using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200007D RID: 125
	public class KetNoiTienIchProperties1
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x0002347C File Offset: 0x0002167C
		public KetNoiTienIchProperties1()
		{
			this.TuNgay = DateTime.Now;
			this.DenNgay = DateTime.Now;
			this.IsTuNgay = false;
			this.IsNhapLienTuc = false;
			this.WithSpliper = 400;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x000234BC File Offset: 0x000216BC
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x000234D3 File Offset: 0x000216D3
		public DateTime TuNgay { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x000234DC File Offset: 0x000216DC
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x000234F3 File Offset: 0x000216F3
		public DateTime DenNgay { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x000234FC File Offset: 0x000216FC
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00023513 File Offset: 0x00021713
		public bool IsTuNgay { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0002351C File Offset: 0x0002171C
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00023533 File Offset: 0x00021733
		public int WithSpliper { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0002353C File Offset: 0x0002173C
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x00023553 File Offset: 0x00021753
		public bool IsNhapLienTuc { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0002355C File Offset: 0x0002175C
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00023573 File Offset: 0x00021773
		[DisplayName("UserName")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu tên đăng nhập ")]
		[Description("Tên đăng nhập của user name khi đăng nhập login")]
		public string sUserName { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002357C File Offset: 0x0002177C
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00023593 File Offset: 0x00021793
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Remember me")]
		[Category("Cấu tên đăng nhập ")]
		[Description("Nhớ khi đăng nhập")]
		public bool IsRemember { get; set; }
	}
}
