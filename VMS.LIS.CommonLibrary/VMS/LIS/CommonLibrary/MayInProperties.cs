using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000082 RID: 130
	public class MayInProperties
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x0002359C File Offset: 0x0002179C
		public MayInProperties()
		{
			this.TenMayInPhieuKCB = "";
			this.TenMayInHoadon = "";
			this.TenMayInBienlai = "";
			this.Tenmayincuoicung = "";
			this.PreviewInPhoiBHYT = true;
			this.PreviewInHoadon = true;
			this.PreviewInBienlai = true;
			this.PreviewInDonthuoc = true;
			this.PreviewInCLS = true;
			this.PreviewPhieuKCB = true;
			this.PreviewInTomtatDieutriNgoaitru = true;
			this.PreviewPhieuTamung = true;
			this.CoGiayInBienlai = Papersize.A4;
			this.CoGiayInTomtatDieutriNgoaitru = Papersize.A4;
			this.CoGiayInDonthuoc = Papersize.A4;
			this.CoGiayInCLS = Papersize.A4;
			this.CoGiayInPhieuKCB = Papersize.A4;
			this.KieuInPhieuKCB = KieuIn.Innhiet;
			this.InPhieuKCBsaukhiluu = true;
			this.InHoadonSaukhithanhtoan_KCB = false;
			this.InCLSsaukhiluu = false;
			this.InDonthuocsaukhiluu = false;
			this.mauinhoadon = "mau1";
			this.mauinbienlai = "mau1";
			this.TudonginhoadonSaukhiThanhtoan = true;
			this.TudonginPhieuchiSaukhitratien = true;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0002369C File Offset: 0x0002189C
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x000236B3 File Offset: 0x000218B3
		[Browsable(true)]
		[DisplayName("Tự dộng in phiếu chi sau khi trả tiền")]
		[ReadOnly(false)]
		[Category("Cấu hình phiếu chi")]
		[Description("Tự dộng in phiếu chi sau khi trả tiền")]
		public bool TudonginPhieuchiSaukhitratien { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x000236BC File Offset: 0x000218BC
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x000236D3 File Offset: 0x000218D3
		[Description("Tự dộng in sau khi thanh toán")]
		[DisplayName("Tự dộng in sau khi thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		public bool TudonginhoadonSaukhiThanhtoan { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000236DC File Offset: 0x000218DC
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x000236F3 File Offset: 0x000218F3
		[DisplayName("Mẫu hóa đơn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("giá trị=mau1 hoặc mau2")]
		public string mauinhoadon { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x000236FC File Offset: 0x000218FC
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00023713 File Offset: 0x00021913
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("giá trị=mau1 hoặc mau2")]
		[DisplayName("Mẫu biên lai")]
		public string mauinbienlai { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0002371C File Offset: 0x0002191C
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00023733 File Offset: 0x00021933
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("In CLS sau khi lưu")]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In CLS sau khi lưu")]
		public bool InCLSsaukhiluu { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0002373C File Offset: 0x0002193C
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00023753 File Offset: 0x00021953
		[Browsable(true)]
		[DisplayName("In đơn thuốc sau khi lưu")]
		[ReadOnly(false)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In đơn thuốc sau khi lưu")]
		public bool InDonthuocsaukhiluu { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0002375C File Offset: 0x0002195C
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00023773 File Offset: 0x00021973
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In hóa đơn sau khi thanh toán")]
		[DisplayName("In hóa đơn sau khi thanh toán ở chức năng Tiếp đón")]
		public bool InHoadonSaukhithanhtoan_KCB { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0002377C File Offset: 0x0002197C
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00023793 File Offset: 0x00021993
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In phiếu khám ngay sau khi lưu Bệnh nhân")]
		[DisplayName("In phiếu KCB ngay sau khi lưu Bệnh nhân")]
		public bool InPhieuKCBsaukhiluu { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0002379C File Offset: 0x0002199C
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x000237B3 File Offset: 0x000219B3
		[DisplayName("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		public Papersize CoGiayInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x000237BC File Offset: 0x000219BC
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x000237D3 File Offset: 0x000219D3
		[DisplayName("Cỡ giấy in biên lai")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in biên lai")]
		public Papersize CoGiayInBienlai { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x000237DC File Offset: 0x000219DC
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x000237F3 File Offset: 0x000219F3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cỡ giấy in đơn thuốc")]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in đơn thuốc")]
		public Papersize CoGiayInDonthuoc { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x000237FC File Offset: 0x000219FC
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00023813 File Offset: 0x00021A13
		[Browsable(true)]
		[DisplayName("Cỡ giấy in cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in cận lâm sàng")]
		public Papersize CoGiayInCLS { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0002381C File Offset: 0x00021A1C
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00023833 File Offset: 0x00021A33
		[DisplayName("Cỡ giấy in phiếu KCB")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in phiếu KCB")]
		public Papersize CoGiayInPhieuKCB { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0002383C File Offset: 0x00021A3C
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00023853 File Offset: 0x00021A53
		[Category("Cấu hình tên máy in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên máy in nhiệt cho phần phiếu khám hoặc phiếu hóa sinh")]
		[DisplayName("Tên máy in phiếu KCB")]
		public string TenMayInPhieuKCB { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0002385C File Offset: 0x00021A5C
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x00023873 File Offset: 0x00021A73
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in hóa đơn")]
		[DisplayName("Tên máy in hóa đơn")]
		public string TenMayInHoadon { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0002387C File Offset: 0x00021A7C
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00023893 File Offset: 0x00021A93
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in phôi BHYT, biên lai, hóa đơn, đơn thuốc, CLS...")]
		[DisplayName("Tên máy in khác")]
		public string TenMayInBienlai { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0002389C File Offset: 0x00021A9C
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x000238B3 File Offset: 0x00021AB3
		[Category("Cấu hình tên máy in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên máy in cuối cùng được sử dụng bởi người dùng máy tính này")]
		[DisplayName("Tên máy in cuối cùng")]
		public string Tenmayincuoicung { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000238BC File Offset: 0x00021ABC
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x000238D3 File Offset: 0x00021AD3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in nhiệt")]
		[Description("In nhiệt hoặc in laser")]
		[DisplayName("Kiểu in")]
		public KieuIn KieuInPhieuKCB { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000238DC File Offset: 0x00021ADC
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x000238F3 File Offset: 0x00021AF3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in tóm tắt điều trị ngoại trú")]
		[DisplayName("Xem trước khi in tóm tắt điều trị ngoại trú")]
		public bool PreviewInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000238FC File Offset: 0x00021AFC
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00023913 File Offset: 0x00021B13
		[Category("Cấu hình xem trước khi in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Xem trước khi in phôi BHYT")]
		[DisplayName("Xem trước khi in phôi BHYT")]
		public bool PreviewInPhoiBHYT { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0002391C File Offset: 0x00021B1C
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00023933 File Offset: 0x00021B33
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in hóa đơn")]
		[DisplayName("Xem trước khi in hóa đơn")]
		public bool PreviewInHoadon { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0002393C File Offset: 0x00021B3C
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00023953 File Offset: 0x00021B53
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in biên lai")]
		[DisplayName("Xem trước khi in biên lai")]
		public bool PreviewInBienlai { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0002395C File Offset: 0x00021B5C
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00023973 File Offset: 0x00021B73
		[DisplayName("Xem trước khi in đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in đơn thuốc")]
		public bool PreviewInDonthuoc { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0002397C File Offset: 0x00021B7C
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00023993 File Offset: 0x00021B93
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Xem trước khi in CLS")]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in CLS")]
		public bool PreviewInCLS { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0002399C File Offset: 0x00021B9C
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x000239B3 File Offset: 0x00021BB3
		[Browsable(true)]
		[DisplayName("Xem trước khi in phiếu tiếp đón KCB")]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in phiếu tiếp đón KCB")]
		public bool PreviewPhieuKCB { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x000239BC File Offset: 0x00021BBC
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x000239D3 File Offset: 0x00021BD3
		[Description("Xem phiếu tạm ứng trước khi in")]
		[DisplayName("Xem phiếu tạm ứng trước khi in")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in Tạm ứng")]
		public bool PreviewPhieuTamung { get; set; }
	}
}
