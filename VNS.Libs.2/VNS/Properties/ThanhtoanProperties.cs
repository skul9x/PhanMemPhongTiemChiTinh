using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200002B RID: 43
	public class ThanhtoanProperties
	{
		// Token: 0x06000357 RID: 855 RVA: 0x0000730C File Offset: 0x0000550C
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
			this.ChonNgayThanhToan = true;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000073C4 File Offset: 0x000055C4
		// (set) Token: 0x06000359 RID: 857 RVA: 0x000073DB File Offset: 0x000055DB
		[ReadOnly(false)]
		[DisplayName("Chọn ngay bệnh nhân nếu tìm kiếm được")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("true =Chọn ngay bệnh nhân nếu kết quả tìm kiếm có duy nhất 1 bệnh nhân đó.False= Người dùng tự tay chọn trên lưới(Chú ý nếu để false thì phải bật tính năng hiển thị lưới)")]
		public bool AutoSelectpatientAfterSearch { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000073E4 File Offset: 0x000055E4
		// (set) Token: 0x0600035B RID: 859 RVA: 0x000073FB File Offset: 0x000055FB
		[Category("Cấu hình nội trú")]
		[DisplayName("Hiển thị lưới danh sách BN thanh toán")]
		[Browsable(true)]
		[Description("Chiều cao của lưới hiển thị. Để giá trị<=0 nếu không muốn hiển thị lưới danh sách BN")]
		[ReadOnly(false)]
		public int ChieucaohienthiLuoidanhsachBNthanhtoan { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00007404 File Offset: 0x00005604
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000741B File Offset: 0x0000561B
		[Browsable(true)]
		[Description("Hiển thị tất cả- chỉ dữ liệu tạo khi nội trú- chỉ dữ liệu tạo ngoại trú")]
		[DisplayName("Cách hiển thị dữ liệu thanh toán nội trú")]
		[Category("Cấu hình nội trú")]
		[ReadOnly(false)]
		public DisplayType CachhienthidulieuNoitru { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00007424 File Offset: 0x00005624
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000743B File Offset: 0x0000563B
		[Description("true=Cho phép in phiếu ĐCT trước khi in phôi BHYT.False= Cần in phôi BHYT xong mới được in phiếu ĐCT")]
		[DisplayName("Cho phép in phiếu ĐCT trước khi in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phôi BHYT")]
		public bool TaodulieuDCTkhiInphieuDCT { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00007444 File Offset: 0x00005644
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000745B File Offset: 0x0000565B
		[Description("Cho phép chọn ngày thanh toán")]
		[DisplayName("Cho phép chọn ngày thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool ChonNgayThanhToan { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00007464 File Offset: 0x00005664
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000747B File Offset: 0x0000567B
		[DisplayName("Chuyển Tab sau khi chọn bệnh nhân")]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("true = Tự động chuyển về Tab thanh toán ngay sau khi chọn bệnh nhân khác. false= giữ nguyên Tab đang xem ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool AutoTab { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00007484 File Offset: 0x00005684
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000749B File Offset: 0x0000569B
		[ReadOnly(false)]
		[Description("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		[DisplayName("Tự động tìm kiếm ngay khi vào chức năng thanh toán")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool SearchWhenStart { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000074A4 File Offset: 0x000056A4
		// (set) Token: 0x06000367 RID: 871 RVA: 0x000074BB File Offset: 0x000056BB
		[Browsable(true)]
		[Description("Ẩn thanh trạng thái StatusBar")]
		[DisplayName("Ẩn thanh trạng thái StatusBar")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool HideStatusBar { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000368 RID: 872 RVA: 0x000074C4 File Offset: 0x000056C4
		// (set) Token: 0x06000369 RID: 873 RVA: 0x000074DB File Offset: 0x000056DB
		[DisplayName("Cách thức chiết khấu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Cách thức chiết khấu chi tiết:0=Nhập % chiết khấu;1=Nhập tiền chiết khấu;2=% -->Tiền;Tiền-->%")]
		[Category("Cấu hình tính năng thanh toán")]
		public short CachChietkhau { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000074E4 File Offset: 0x000056E4
		// (set) Token: 0x0600036B RID: 875 RVA: 0x000074FB File Offset: 0x000056FB
		[Description("Hiển thị các mục liên quan đến chi trả(giá BN chi trả, BHYT chi trả, Tiền BN chi trả, tiền BHYT chi trả...)")]
		[DisplayName("Hiển thị mục chi trả")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		public bool HienthiChiTra { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00007504 File Offset: 0x00005704
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000751B File Offset: 0x0000571B
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hiển thị các mục liên quan đến phụ thu(giá phụ thu, tiền phụ thu...)")]
		[DisplayName("Hiển thị phụ thu")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Hienthiphuthu { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00007524 File Offset: 0x00005724
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000753B File Offset: 0x0000573B
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[DisplayName("Cho phép chiết khấu chi tiết")]
		[Browsable(true)]
		[Description("Cho phép chiết khấu chi tiết theo từng chi tiết dịch vụ trên lưới")]
		public bool HienthiChietkhauChitiet { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00007544 File Offset: 0x00005744
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000755B File Offset: 0x0000575B
		[DisplayName("Hiển thị dịch vụ chưa thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("chỉ hiển thị các dịch vụ chưa thanh toán tại Tab Thông tin chi tiết(F2)")]
		public bool Hienthidichvuchuathanhtoan { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00007564 File Offset: 0x00005764
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000757B File Offset: 0x0000577B
		[DisplayName("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hiển thị dịch vụ vừa thanh toán ngay sau khi thanh toán xong")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool HienthidichvuNgaysaukhithanhtoan { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00007584 File Offset: 0x00005784
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0000759B File Offset: 0x0000579B
		[DisplayName("Hiển thị dịch vụ vừa trả tiền ngay sau khi trả tiền xong")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phiếu chi")]
		[Description("Hiển thị dịch vụ vừa trả tiền ngay sau khi trả tiền xong")]
		public bool HienthidichvuNgaysaukhitratien { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000376 RID: 886 RVA: 0x000075A4 File Offset: 0x000057A4
		// (set) Token: 0x06000377 RID: 887 RVA: 0x000075BB File Offset: 0x000057BB
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thanh toán")]
		[DisplayName("Ẩn tab đã thanh toán")]
		[Description("Ẩn tab đã thanh toán")]
		public bool AnTabDaThanhtoan { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000075C4 File Offset: 0x000057C4
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000075DB File Offset: 0x000057DB
		[Browsable(true)]
		[Category("Cấu hình tính năng hủy phiếu chi")]
		[ReadOnly(false)]
		[Description("Xem trước khi hủy phiếu chi")]
		[DisplayName("Xem trước khi hủy phiếu chi")]
		public bool Hienthihuyphieuchi { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000075E4 File Offset: 0x000057E4
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000075FB File Offset: 0x000057FB
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[Description("Xem trước khi hủy thanh toán")]
		[DisplayName("Xem trước khi hủy thanh toán")]
		public bool Hienthihuythanhtoan { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00007604 File Offset: 0x00005804
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000761B File Offset: 0x0000581B
		[Browsable(true)]
		[Category("Cấu hình tính năng hủy thanh toán")]
		[ReadOnly(false)]
		[Description("Hỏi trước khi hủy thanh toán")]
		[DisplayName("Hỏi trước khi hủy thanh toán")]
		public bool Hoitruockhihuythanhtoan { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00007624 File Offset: 0x00005824
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0000763B File Offset: 0x0000583B
		[Category("Cấu hình tính năng thanh toán")]
		[Description("Hỏi trước khi thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Hỏi trước khi thanh toán")]
		public bool Hoitruockhithanhtoan { get; set; }
	}
}
