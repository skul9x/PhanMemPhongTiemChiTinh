using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000088 RID: 136
	public class ThamKhamProperties
	{
		// Token: 0x060006BA RID: 1722 RVA: 0x00024178 File Offset: 0x00022378
		public ThamKhamProperties()
		{
			this.IDKho = -1;
			this.IDKhoVT = -1;
			this.ChophepIndonthuoc = true;
			this.TudongthugonCLS = false;
			this.Hienthinhomthuoc = true;
			this.Hoitruockhixoathuoc = true;
			this.Timtrenluoi = true;
			this.DorongVungKetquaCLS = 300;
			this.HienthiKetquaCLSTrongluoiChidinh = false;
			this.ChieucaoluoidanhsachBenhnhan = 0;
			this.AntimkiemNangcao = true;
			this.Chophepchuyencansaukhiinphieu = false;
			this.ChophepintachCLSKhacPhieu = false;
			this.HideStatusBar = true;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00024204 File Offset: 0x00022404
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0002421B File Offset: 0x0002241B
		[DisplayName("Ẩn thanh trạng thái StatusBar")]
		[Description("Ẩn thanh trạng thái StatusBar")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool HideStatusBar { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00024224 File Offset: 0x00022424
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0002423B File Offset: 0x0002243B
		[DisplayName("Cho phép in tách phiếu cận lâm sàng khác phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phiếu CLS - Phiếu chỉ định")]
		[Description("Cho phép in tách phiếu cận lâm sàng khác phiếu")]
		public bool ChophepintachCLSKhacPhieu { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00024244 File Offset: 0x00022444
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0002425B File Offset: 0x0002245B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng in phiếu CLS - Phiếu chỉ định")]
		[Description("Cho phép chuyển cận sau khi in phiếu chỉ định")]
		[DisplayName("Cho phép chuyển cận sau khi in phiếu chỉ định")]
		public bool Chophepchuyencansaukhiinphieu { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00024264 File Offset: 0x00022464
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0002427B File Offset: 0x0002247B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Ẩn tìm kiếm nâng cao")]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("true=Bác sĩ chỉ tìm kiếm theo mã lượt khám. False=Bác sĩ có thể tìm kiếm BN theo ngày đăng ký, tên, số thứ tự khám...")]
		public bool AntimkiemNangcao { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00024284 File Offset: 0x00022484
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0002429B File Offset: 0x0002249B
		[Browsable(true)]
		[DisplayName("Chiều cao lưới danh sách Bệnh nhân")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("<=0:Không hiển thị lưới. >0: Chiều cao của vùng lưới hiển thị")]
		public int ChieucaoluoidanhsachBenhnhan { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000242A4 File Offset: 0x000224A4
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x000242BB File Offset: 0x000224BB
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("True=Hiển thị kết quả CLS trong lưới chỉ định. False=Hiển thị bằng lưới bên cạnh. Với Cận lâm sàng có chi tiết(Tổng phân tích tế bào máu, tổng phân tích nước tiểu...) thì hiển thị ở lưới bên cạnh")]
		[DisplayName("Hiển thị kết quả CLS trong lưới chỉ định")]
		public bool HienthiKetquaCLSTrongluoiChidinh { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x000242C4 File Offset: 0x000224C4
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x000242DB File Offset: 0x000224DB
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("Độ rộng vùng xem kết quả CLS")]
		[DisplayName("Độ rộng vung xem kết quả CLS")]
		public int DorongVungKetquaCLS { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x000242E4 File Offset: 0x000224E4
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x000242FB File Offset: 0x000224FB
		[DisplayName("ID kho vật tư vừa kê")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("ID kho vật tư vừa kê")]
		public int IDKhoVT { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00024304 File Offset: 0x00022504
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0002431B File Offset: 0x0002251B
		[DisplayName("ID kho vừa kê")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("ID kho vừa kê")]
		public int IDKho { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00024324 File Offset: 0x00022524
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0002433B File Offset: 0x0002253B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tìm trên lưới trước")]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("true=Khi gõ mã bệnh nhân sẽ ưu tiên tìm trên lưới trước. Nếu không có mới tìm từ CSDL. False=Luôn tìm từ CSDL")]
		public bool Timtrenluoi { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00024344 File Offset: 0x00022544
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x0002435B File Offset: 0x0002255B
		[Browsable(true)]
		[DisplayName("Tự động thu gọn phiếu CLS")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Tự động thu gọn phiếu CLS")]
		public bool TudongthugonCLS { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00024364 File Offset: 0x00022564
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0002437B File Offset: 0x0002257B
		[Description("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[DisplayName("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool Hienthinhomthuoc { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00024384 File Offset: 0x00022584
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0002439B File Offset: 0x0002259B
		[DisplayName("Hỏi trước khi xóa thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Luôn hỏi người dùng khi thực hiện thao tác xóa thuốc")]
		public bool Hoitruockhixoathuoc { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x000243A4 File Offset: 0x000225A4
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x000243BB File Offset: 0x000225BB
		[DisplayName("Xem ngay sau khi click chuột")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("True=Hiển thị thông tin Bệnh nhân ngay sau khi Click chuột. False=Phải nhấn nút chọn")]
		public bool ViewAfterClick { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x000243C4 File Offset: 0x000225C4
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x000243DB File Offset: 0x000225DB
		[DisplayName("Thêm CLS ngay sau khi chọn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Thêm CLS ngay sau khi chọn")]
		public bool Chidinhnhanh { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000243E4 File Offset: 0x000225E4
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x000243FB File Offset: 0x000225FB
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cho phép in đơn thuốc khi tạo đơn")]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Cho phép in đơn thuốc khi tạo đơn")]
		public bool ChophepIndonthuoc { get; set; }
	}
}
