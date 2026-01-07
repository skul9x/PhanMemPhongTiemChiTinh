using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200008C RID: 140
	public class ThanhtoanProperties
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0001FA7C File Offset: 0x0001DC7C
		public ThanhtoanProperties()
		{
			this.Hienthidichvuchuathanhtoan = true;
			this.Hienthihuythanhtoan = true;
			this.Hoitruockhihuythanhtoan = true;
			this.Hoitruockhithanhtoan = true;
			this.HienthiChietkhauChitiet = false;
			this.Hienthiphuthu = true;
			this.HienthiChiTra = true;
			this.Nhaplydohuythanhtoan = true;
			this.CachChietkhau = 0;
			this.HienthidichvuNgaysaukhithanhtoan = true;
			this.AnTabDaThanhtoan = true;
			this.TaodulieuDCTkhiInphieuDCT = false;
			this.SearhWhenStart = true;
			this.HideStatusBar = true;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001FB04 File Offset: 0x0001DD04
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0001FB1B File Offset: 0x0001DD1B
		[DisplayName("Cho phép in phiếu ĐCT trước khi in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phôi BHYT")]
		[Description("true=Cho phép in phiếu ĐCT trước khi in phôi BHYT.False= Cần in phôi BHYT xong mới được in phiếu ĐCT")]
		public bool TaodulieuDCTkhiInphieuDCT { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001FB24 File Offset: 0x0001DD24
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001FB3B File Offset: 0x0001DD3B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Sử dụng hóa đơn đỏ")]
		[Category("Cấu hình tính năng hóa đơn đỏ")]
		[Description("Nếu có sử dụng hóa đơn đỏ thì đặt=true. Nếu không sử dụng hóa đơn đỏ thì đặt=false")]
		public bool Sudunghoadondo { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001FB44 File Offset: 0x0001DD44
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001FB5B File Offset: 0x0001DD5B
		[Browsable(true)]
		[DisplayName("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		public bool SearhWhenStart { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001FB64 File Offset: 0x0001DD64
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001FB7B File Offset: 0x0001DD7B
		[Browsable(true)]
		[DisplayName("Ẩn thanh trạng thái StatusBar")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Ẩn thanh trạng thái StatusBar")]
		public bool HideStatusBar { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001FB84 File Offset: 0x0001DD84
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001FB9B File Offset: 0x0001DD9B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cách thức chiết khấu")]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Cách thức chiết khấu chi tiết:0=Nhập % chiết khấu;1=Nhập tiền chiết khấu;2=% -->Tiền;Tiền-->%")]
		public short CachChietkhau { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001FBA4 File Offset: 0x0001DDA4
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001FBBB File Offset: 0x0001DDBB
		[Browsable(true)]
		[DisplayName("Hiển thị mục chi trả")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hiển thị các mục liên quan đến chi trả(giá BN chi trả, BHYT chi trả, Tiền BN chi trả, tiền BHYT chi trả...)")]
		public bool HienthiChiTra { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001FBC4 File Offset: 0x0001DDC4
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0001FBDB File Offset: 0x0001DDDB
		[ReadOnly(false)]
		[DisplayName("Hiển thị phụ thu")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hiển thị các mục liên quan đến phụ thu(giá phụ thu, tiền phụ thu...)")]
		public bool Hienthiphuthu { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0001FBFB File Offset: 0x0001DDFB
		[Description("Cho phép chiết khấu chi tiết theo từng chi tiết dịch vụ trên lưới")]
		[DisplayName("Cho phép chiết khấu chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool HienthiChietkhauChitiet { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0001FC04 File Offset: 0x0001DE04
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0001FC1B File Offset: 0x0001DE1B
		[ReadOnly(false)]
		[Description("chỉ hiển thị các dịch vụ chưa thanh toán tại Tab Thông tin chi tiết(F2)")]
		[DisplayName("Hiển thị dịch vụ chưa thanh toán")]
		[Category("Cấu hình tính năng thanh toán")]
		[Browsable(true)]
		public bool Hienthidichvuchuathanhtoan { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001FC24 File Offset: 0x0001DE24
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0001FC3B File Offset: 0x0001DE3B
		[Description("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		[DisplayName("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool HienthidichvuNgaysaukhithanhtoan { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001FC44 File Offset: 0x0001DE44
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0001FC5B File Offset: 0x0001DE5B
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Ẩn tab đã thanh toán")]
		[DisplayName("Ẩn tab đã thanh toán")]
		[ReadOnly(false)]
		public bool AnTabDaThanhtoan { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001FC64 File Offset: 0x0001DE64
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0001FC7B File Offset: 0x0001DE7B
		[Browsable(true)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[Description("Xem trước khi hủy thanh toán")]
		[DisplayName("Xem trước khi hủy thanh toán")]
		[ReadOnly(false)]
		public bool Hienthihuythanhtoan { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001FC84 File Offset: 0x0001DE84
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0001FC9B File Offset: 0x0001DE9B
		[ReadOnly(false)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[DisplayName("Nhập lý do trước khi hủy thanh toán")]
		[Browsable(true)]
		[Description("Nhập lý do trước khi hủy thanh toán")]
		public bool Nhaplydohuythanhtoan { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0001FCBB File Offset: 0x0001DEBB
		[Description("Hỏi trước khi hủy thanh toán")]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[DisplayName("Hỏi trước khi hủy thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Hoitruockhihuythanhtoan { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001FCC4 File Offset: 0x0001DEC4
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0001FCDB File Offset: 0x0001DEDB
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hỏi trước khi thanh toán")]
		[DisplayName("Hỏi trước khi thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Hoitruockhithanhtoan { get; set; }
	}
}
