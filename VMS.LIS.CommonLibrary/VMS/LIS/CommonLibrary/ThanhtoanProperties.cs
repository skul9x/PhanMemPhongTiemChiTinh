using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000089 RID: 137
	public class ThanhtoanProperties
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x00024404 File Offset: 0x00022604
		public ThanhtoanProperties()
		{
			this.Hienthidichvuchuathanhtoan = true;
			this.Hienthihuythanhtoan = true;
			this.Hienthihuyphieuchi = true;
			this.Hoitruockhihuythanhtoan = true;
			this.Hoitruockhithanhtoan = true;
			this.HienthiChietkhauChitiet = false;
			this.Hienthiphuthu = true;
			this.HienthiChiTra = true;
			this.CachChietkhau = 0;
			this.HienthidichvuNgaysaukhithanhtoan = true;
			this.AnTabDaThanhtoan = true;
			this.TaodulieuDCTkhiInphieuDCT = false;
			this.SearchWhenStart = true;
			this.HideStatusBar = true;
			this.AutoTab = false;
			this.CachhienthidulieuNoitru = DisplayType.Tatca;
			this.ChieucaohienthiLuoidanhsachBNthanhtoan = 0;
			this.AutoSelectpatientAfterSearch = true;
			this.HienthidichvuNgaysaukhitratien = true;
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000244B4 File Offset: 0x000226B4
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x000244CB File Offset: 0x000226CB
		[Browsable(true)]
		[DisplayName("Chọn ngay bệnh nhân nếu tìm kiếm được")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("true =Chọn ngay bệnh nhân nếu kết quả tìm kiếm có duy nhất 1 bệnh nhân đó.False= Người dùng tự tay chọn trên lưới(Chú ý nếu để false thì phải bật tính năng hiển thị lưới)")]
		public bool AutoSelectpatientAfterSearch { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x000244D4 File Offset: 0x000226D4
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x000244EB File Offset: 0x000226EB
		[ReadOnly(false)]
		[DisplayName("Hiển thị lưới danh sách BN thanh toán")]
		[Browsable(true)]
		[Category("Cấu hình nội trú")]
		[Description("Chiều cao của lưới hiển thị. Để giá trị<=0 nếu không muốn hiển thị lưới danh sách BN")]
		public int ChieucaohienthiLuoidanhsachBNthanhtoan { get; set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x000244F4 File Offset: 0x000226F4
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0002450B File Offset: 0x0002270B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cách hiển thị dữ liệu thanh toán nội trú")]
		[Category("Cấu hình nội trú")]
		[Description("Hiển thị tất cả- chỉ dữ liệu tạo khi nội trú- chỉ dữ liệu tạo ngoại trú")]
		public DisplayType CachhienthidulieuNoitru { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00024514 File Offset: 0x00022714
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0002452B File Offset: 0x0002272B
		[Browsable(true)]
		[DisplayName("Cho phép in phiếu ĐCT trước khi in phôi BHYT")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phôi BHYT")]
		[Description("true=Cho phép in phiếu ĐCT trước khi in phôi BHYT.False= Cần in phôi BHYT xong mới được in phiếu ĐCT")]
		public bool TaodulieuDCTkhiInphieuDCT { get; set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00024534 File Offset: 0x00022734
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0002454B File Offset: 0x0002274B
		[ReadOnly(false)]
		[DisplayName("Chuyển Tab sau khi chọn bệnh nhân")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("true = Tự động chuyển về Tab thanh toán ngay sau khi chọn bệnh nhân khác. false= giữ nguyên Tab đang xem ")]
		public bool AutoTab { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00024554 File Offset: 0x00022754
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0002456B File Offset: 0x0002276B
		[Description("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		[DisplayName("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool SearchWhenStart { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00024574 File Offset: 0x00022774
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0002458B File Offset: 0x0002278B
		[ReadOnly(false)]
		[Description("Ẩn thanh trạng thái StatusBar")]
		[DisplayName("Ẩn thanh trạng thái StatusBar")]
		[Category("Cấu hình tính năng thanh toán")]
		[Browsable(true)]
		public bool HideStatusBar { get; set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00024594 File Offset: 0x00022794
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x000245AB File Offset: 0x000227AB
		[ReadOnly(false)]
		[Description("Cách thức chiết khấu chi tiết:0=Nhập % chiết khấu;1=Nhập tiền chiết khấu;2=% -->Tiền;Tiền-->%")]
		[DisplayName("Cách thức chiết khấu")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		public short CachChietkhau { get; set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x000245B4 File Offset: 0x000227B4
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x000245CB File Offset: 0x000227CB
		[Browsable(true)]
		[DisplayName("Hiển thị mục chi trả")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hiển thị các mục liên quan đến chi trả(giá BN chi trả, BHYT chi trả, Tiền BN chi trả, tiền BHYT chi trả...)")]
		public bool HienthiChiTra { get; set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x000245D4 File Offset: 0x000227D4
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x000245EB File Offset: 0x000227EB
		[Category("Cấu hình tính năng thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Hiển thị các mục liên quan đến phụ thu(giá phụ thu, tiền phụ thu...)")]
		[DisplayName("Hiển thị phụ thu")]
		public bool Hienthiphuthu { get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x000245F4 File Offset: 0x000227F4
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0002460B File Offset: 0x0002280B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cho phép chiết khấu chi tiết")]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Cho phép chiết khấu chi tiết theo từng chi tiết dịch vụ trên lưới")]
		public bool HienthiChietkhauChitiet { get; set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00024614 File Offset: 0x00022814
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0002462B File Offset: 0x0002282B
		[Browsable(true)]
		[DisplayName("Hiển thị dịch vụ chưa thanh toán")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("chỉ hiển thị các dịch vụ chưa thanh toán tại Tab Thông tin chi tiết(F2)")]
		public bool Hienthidichvuchuathanhtoan { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00024634 File Offset: 0x00022834
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0002464B File Offset: 0x0002284B
		[Category("Cấu hình tính năng thanh toán")]
		[DisplayName("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		public bool HienthidichvuNgaysaukhithanhtoan { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00024654 File Offset: 0x00022854
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0002466B File Offset: 0x0002286B
		[DisplayName("Hiển thị dịch vụ vừa trả tiền ngay sau khi trả tiền xong")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phiếu chi")]
		[Description("Hiển thị dịch vụ vừa trả tiền ngay sau khi trả tiền xong")]
		public bool HienthidichvuNgaysaukhitratien { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00024674 File Offset: 0x00022874
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0002468B File Offset: 0x0002288B
		[DisplayName("Ẩn tab đã thanh toán")]
		[Description("Ẩn tab đã thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool AnTabDaThanhtoan { get; set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00024694 File Offset: 0x00022894
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x000246AB File Offset: 0x000228AB
		[DisplayName("Xem trước khi hủy phiếu chi")]
		[Description("Xem trước khi hủy phiếu chi")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng hủy phiếu chi")]
		public bool Hienthihuyphieuchi { get; set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x000246B4 File Offset: 0x000228B4
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x000246CB File Offset: 0x000228CB
		[ReadOnly(false)]
		[DisplayName("Xem trước khi hủy thanh toán")]
		[Description("Xem trước khi hủy thanh toán")]
		[Browsable(true)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		public bool Hienthihuythanhtoan { get; set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000246D4 File Offset: 0x000228D4
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x000246EB File Offset: 0x000228EB
		[Browsable(true)]
		[DisplayName("Hỏi trước khi hủy thanh toán")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[Description("Hỏi trước khi hủy thanh toán")]
		public bool Hoitruockhihuythanhtoan { get; set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000246F4 File Offset: 0x000228F4
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0002470B File Offset: 0x0002290B
		[Description("Hỏi trước khi thanh toán")]
		[Category("Cấu hình tính năng thanh toán")]
		[ReadOnly(false)]
		[DisplayName("Hỏi trước khi thanh toán")]
		[Browsable(true)]
		public bool Hoitruockhithanhtoan { get; set; }
	}
}
