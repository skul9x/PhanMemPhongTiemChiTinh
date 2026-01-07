using System;
using System.ComponentModel;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200001C RID: 28
	public class HISPrintProperties1
	{
		// Token: 0x06000230 RID: 560 RVA: 0x00005BCC File Offset: 0x00003DCC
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00005C78 File Offset: 0x00003E78
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00005C8F File Offset: 0x00003E8F
		[DisplayName("Tên máy in để in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in phôi BHYT ")]
		[Description("Tên máy in để in phôi BHYT")]
		public string sPrinterNameBHYT { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00005C98 File Offset: 0x00003E98
		// (set) Token: 0x06000234 RID: 564 RVA: 0x00005CAF File Offset: 0x00003EAF
		[Category("Cấu Hình in phôi BHYT ")]
		[Description("Số lượng cần in ra phôi bảo hiểm,mặc định là số lượng=1")]
		[DisplayName("Số lượng cần in ra phôi bảo hiểm")]
		[Browsable(true)]
		[ReadOnly(false)]
		public int SoLuongCanInBHYT { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00005CB8 File Offset: 0x00003EB8
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00005CCF File Offset: 0x00003ECF
		[Category("Cấu Hình máy in hóa đơn ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tên máy in để in phôi hóa đơn")]
		[DisplayName("Tên máy in để in hóa đơnT")]
		public string sPrinterNameHoaDon { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00005CD8 File Offset: 0x00003ED8
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00005CEF File Offset: 0x00003EEF
		public int SoLuongCanInHoaDon { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00005CF8 File Offset: 0x00003EF8
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00005D0F File Offset: 0x00003F0F
		[Browsable(true)]
		[Category("Cấu Hình in ")]
		[ReadOnly(false)]
		[Description("Cho phép tính năng in đơn tại form kê đơn thuốc")]
		[DisplayName("Cho phép in đơn thuốc")]
		public bool ChophepIndonthuoc { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00005D18 File Offset: 0x00003F18
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00005D2F File Offset: 0x00003F2F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In đơn thuốc ngay sau khi lưu. Có in=true; Không in=false")]
		[DisplayName("In đơn ngay sau khi lưu")]
		public bool InThuocsaukhiLuu { get; set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00005D38 File Offset: 0x00003F38
		// (set) Token: 0x0600023E RID: 574 RVA: 0x00005D4F File Offset: 0x00003F4F
		[Description("Hiển thị tùy chọn In sau khi lưu. Có hiển trị=true; Không hiển thị=false")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình in ")]
		[DisplayName("Hiển thị tùy chọn in sau khi lưu")]
		public bool HienthituychonInsaukhiLuu { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00005D58 File Offset: 0x00003F58
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00005D6F File Offset: 0x00003F6F
		[Category("Cấu Hình in ")]
		[Description("In phiếu chỉ định CLS ngay sau khi lưu. Có in=true;Không in=false")]
		[ReadOnly(false)]
		[DisplayName("In CLS sau khi lưu")]
		[Browsable(true)]
		public bool InCLSsaukhiLuu { get; set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00005D78 File Offset: 0x00003F78
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00005D8F File Offset: 0x00003F8F
		[ReadOnly(false)]
		[Category("Cấu Hình chỉ định CLS ")]
		[Description("Cho phép chỉ định nhanh")]
		[DisplayName("Cấu hình chỉ định nhanh")]
		[Browsable(true)]
		public bool IsChiDinhNhanh { get; set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00005D98 File Offset: 0x00003F98
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00005DAF File Offset: 0x00003FAF
		[Description("In phiếu khám ngay sau khi lưu. Có in=true;Không in=false")]
		[DisplayName("In phiếu KCB sau khi lưu")]
		[Category("Cấu Hình in ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool InPhieukhamsaukhiLuu { get; set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00005DB8 File Offset: 0x00003FB8
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00005DCF File Offset: 0x00003FCF
		[Description("In phôi bảo hiểm ngay sau khi lưu. Có in=true;Không in=false")]
		[DisplayName("In phôi bảo hiểm khi thanh toán")]
		[Category("Cấu Hình in ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool InPhoiKhiThanhToan { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00005DD8 File Offset: 0x00003FD8
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00005DEF File Offset: 0x00003FEF
		[DisplayName("In ngay sau khi Preview")]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In ngay sau khi preview. Có in=true;Không in=false")]
		[Browsable(true)]
		public bool Inngay { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00005DF8 File Offset: 0x00003FF8
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00005E0F File Offset: 0x0000400F
		[ReadOnly(false)]
		[Description("Tên máy in chỉ định CLS và thuốc")]
		[DisplayName("Tên máy in chỉ định CLS và thuốc")]
		[Category("Máy in")]
		[Browsable(true)]
		public string TenmayinThuocCLS { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00005E18 File Offset: 0x00004018
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00005E2F File Offset: 0x0000402F
		[DisplayName("Tên máy in phiếu khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in phiếu khám")]
		public string Tenmayinphieukham { get; set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00005E38 File Offset: 0x00004038
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00005E4F File Offset: 0x0000404F
		[Category("Máy in")]
		[Description("Tên máy in thanh toán")]
		[ReadOnly(false)]
		[DisplayName("Tên máy in thanh toán")]
		[Browsable(true)]
		public string TenMayThanhToan { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00005E58 File Offset: 0x00004058
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00005E6F File Offset: 0x0000406F
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in phiếu khám")]
		[DisplayName("Tên máy in phiếu khám")]
		[Browsable(true)]
		public int Sobanin { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00005E78 File Offset: 0x00004078
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00005E8F File Offset: 0x0000408F
		[Browsable(true)]
		[Description("Xét khổ giấy in cận lâm sàng A4, A5")]
		[Category("Khổ giấy in cận lâm sàng")]
		[DisplayName("Tên khổ giấy ")]
		[ReadOnly(false)]
		public string KhoGiay { get; set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00005E98 File Offset: 0x00004098
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00005EAF File Offset: 0x000040AF
		[Category("Cấu hình QMS hàng đợt")]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[DisplayName("Cho phép dùng QMS ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool IsQMS { get; set; }
	}
}
