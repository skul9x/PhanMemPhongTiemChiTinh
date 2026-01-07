using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200007A RID: 122
	public class HISPrintProperties1
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x00022D14 File Offset: 0x00020F14
		public HISPrintProperties1()
		{
			this.InThuocsaukhiLuu = true;
			this.ChophepIndonthuoc = false;
			this.HienthituychonInsaukhiLuu = false;
			this.InCLSsaukhiLuu = true;
			this.InPhieukhamsaukhiLuu = true;
			this.InPhoiKhiThanhToan = false;
			this.IsChiDinhNhanh = false;
			this.Inngay = true;
			this.TenmayinThuocCLS = Utility.GetDefaultPrinter();
			this.Tenmayinphieukham = Utility.GetDefaultPrinter();
			this.TenMayThanhToan = Utility.GetDefaultPrinter();
			this.sPrinterNameBHYT = Utility.GetDefaultPrinter();
			this.Sobanin = 1;
			this.KhoGiay = "A5";
			this.IsQMS = false;
			this.SoLuongCanInBHYT = 1;
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00022DC0 File Offset: 0x00020FC0
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00022DD7 File Offset: 0x00020FD7
		[DisplayName("Tên máy in để in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in phôi BHYT ")]
		[Description("Tên máy in để in phôi BHYT")]
		public string sPrinterNameBHYT { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00022DE0 File Offset: 0x00020FE0
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00022DF7 File Offset: 0x00020FF7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình in phôi BHYT ")]
		[Description("Số lượng cần in ra phôi bảo hiểm,mặc định là số lượng=1")]
		[DisplayName("Số lượng cần in ra phôi bảo hiểm")]
		public int SoLuongCanInBHYT { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00022E00 File Offset: 0x00021000
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x00022E17 File Offset: 0x00021017
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tên máy in để in hóa đơnT")]
		[Category("Cấu Hình máy in hóa đơn ")]
		[Description("Tên máy in để in phôi hóa đơn")]
		public string sPrinterNameHoaDon { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00022E20 File Offset: 0x00021020
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00022E37 File Offset: 0x00021037
		public int SoLuongCanInHoaDon { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00022E40 File Offset: 0x00021040
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00022E57 File Offset: 0x00021057
		[Browsable(true)]
		[DisplayName("Cho phép in đơn thuốc")]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("Cho phép tính năng in đơn tại form kê đơn thuốc")]
		public bool ChophepIndonthuoc { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00022E60 File Offset: 0x00021060
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00022E77 File Offset: 0x00021077
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình in ")]
		[Description("In đơn thuốc ngay sau khi lưu. Có in=true; Không in=false")]
		[DisplayName("In đơn ngay sau khi lưu")]
		public bool InThuocsaukhiLuu { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00022E80 File Offset: 0x00021080
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00022E97 File Offset: 0x00021097
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("Hiển thị tùy chọn In sau khi lưu. Có hiển trị=true; Không hiển thị=false")]
		[DisplayName("Hiển thị tùy chọn in sau khi lưu")]
		public bool HienthituychonInsaukhiLuu { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00022EA0 File Offset: 0x000210A0
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00022EB7 File Offset: 0x000210B7
		[DisplayName("In CLS sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In phiếu chỉ định CLS ngay sau khi lưu. Có in=true;Không in=false")]
		public bool InCLSsaukhiLuu { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00022EC0 File Offset: 0x000210C0
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x00022ED7 File Offset: 0x000210D7
		[DisplayName("Cấu hình chỉ định nhanh")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chỉ định CLS ")]
		[Description("Cho phép chỉ định nhanh")]
		public bool IsChiDinhNhanh { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00022EE0 File Offset: 0x000210E0
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00022EF7 File Offset: 0x000210F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("In phiếu KCB sau khi lưu")]
		[Category("Cấu Hình in ")]
		[Description("In phiếu khám ngay sau khi lưu. Có in=true;Không in=false")]
		public bool InPhieukhamsaukhiLuu { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00022F00 File Offset: 0x00021100
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00022F17 File Offset: 0x00021117
		[Browsable(true)]
		[DisplayName("In phôi bảo hiểm khi thanh toán")]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In phôi bảo hiểm ngay sau khi lưu. Có in=true;Không in=false")]
		public bool InPhoiKhiThanhToan { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00022F20 File Offset: 0x00021120
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00022F37 File Offset: 0x00021137
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình in ")]
		[Description("In ngay sau khi preview. Có in=true;Không in=false")]
		[DisplayName("In ngay sau khi Preview")]
		public bool Inngay { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00022F40 File Offset: 0x00021140
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00022F57 File Offset: 0x00021157
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in chỉ định CLS và thuốc")]
		[DisplayName("Tên máy in chỉ định CLS và thuốc")]
		public string TenmayinThuocCLS { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00022F60 File Offset: 0x00021160
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00022F77 File Offset: 0x00021177
		[Category("Máy in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên máy in phiếu khám")]
		[DisplayName("Tên máy in phiếu khám")]
		public string Tenmayinphieukham { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00022F80 File Offset: 0x00021180
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00022F97 File Offset: 0x00021197
		[Category("Máy in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên máy in thanh toán")]
		[DisplayName("Tên máy in thanh toán")]
		public string TenMayThanhToan { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00022FA0 File Offset: 0x000211A0
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00022FB7 File Offset: 0x000211B7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in phiếu khám")]
		[DisplayName("Tên máy in phiếu khám")]
		public int Sobanin { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00022FC0 File Offset: 0x000211C0
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00022FD7 File Offset: 0x000211D7
		[DisplayName("Tên khổ giấy ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Khổ giấy in cận lâm sàng")]
		[Description("Xét khổ giấy in cận lâm sàng A4, A5")]
		public string KhoGiay { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00022FE0 File Offset: 0x000211E0
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00022FF7 File Offset: 0x000211F7
		[Category("Cấu hình QMS hàng đợt")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[DisplayName("Cho phép dùng QMS ")]
		public bool IsQMS { get; set; }
	}
}
