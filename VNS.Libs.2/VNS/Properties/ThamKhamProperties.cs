using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200002A RID: 42
	public class ThamKhamProperties
	{
		// Token: 0x06000334 RID: 820 RVA: 0x00007058 File Offset: 0x00005258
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
			this.HienThiThongSoMat = false;
			this.ChieucaoluoidanhsachBenhnhan = 0;
			this.AntimkiemNangcao = true;
			this.Chophepchuyencansaukhiinphieu = false;
			this.ChophepintachCLSKhacPhieu = false;
			this.HideStatusBar = true;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000335 RID: 821 RVA: 0x000070EC File Offset: 0x000052EC
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00007103 File Offset: 0x00005303
		[Description("Cho phép hiển thị các thông số về mắt")]
		[Category("Cấu hình tính năng thăm khám")]
		[DisplayName("Cho phép hiển thị các thông số về mắt")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool HienThiThongSoMat { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000710C File Offset: 0x0000530C
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00007123 File Offset: 0x00005323
		[ReadOnly(false)]
		[DisplayName("Ẩn thanh trạng thái StatusBar")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Ẩn thanh trạng thái StatusBar")]
		public bool HideStatusBar { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000712C File Offset: 0x0000532C
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00007143 File Offset: 0x00005343
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phiếu CLS - Phiếu chỉ định")]
		[Description("Cho phép in tách phiếu cận lâm sàng khác phiếu")]
		[DisplayName("Cho phép in tách phiếu cận lâm sàng khác phiếu")]
		public bool ChophepintachCLSKhacPhieu { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000714C File Offset: 0x0000534C
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00007163 File Offset: 0x00005363
		[DisplayName("Cho phép chuyển cận sau khi in phiếu chỉ định")]
		[Description("Cho phép chuyển cận sau khi in phiếu chỉ định")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in phiếu CLS - Phiếu chỉ định")]
		public bool Chophepchuyencansaukhiinphieu { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000716C File Offset: 0x0000536C
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00007183 File Offset: 0x00005383
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("true=Bác sĩ chỉ tìm kiếm theo mã lượt khám. False=Bác sĩ có thể tìm kiếm BN theo ngày đăng ký, tên, số thứ tự khám...")]
		[DisplayName("Ẩn tìm kiếm nâng cao")]
		public bool AntimkiemNangcao { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000718C File Offset: 0x0000538C
		// (set) Token: 0x06000340 RID: 832 RVA: 0x000071A3 File Offset: 0x000053A3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("<=0:Không hiển thị lưới. >0: Chiều cao của vùng lưới hiển thị")]
		[DisplayName("Chiều cao lưới danh sách Bệnh nhân")]
		public int ChieucaoluoidanhsachBenhnhan { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000341 RID: 833 RVA: 0x000071AC File Offset: 0x000053AC
		// (set) Token: 0x06000342 RID: 834 RVA: 0x000071C3 File Offset: 0x000053C3
		[Description("True=Hiển thị kết quả CLS trong lưới chỉ định. False=Hiển thị bằng lưới bên cạnh. Với Cận lâm sàng có chi tiết(Tổng phân tích tế bào máu, tổng phân tích nước tiểu...) thì hiển thị ở lưới bên cạnh")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[DisplayName("Hiển thị kết quả CLS trong lưới chỉ định")]
		public bool HienthiKetquaCLSTrongluoiChidinh { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000071CC File Offset: 0x000053CC
		// (set) Token: 0x06000344 RID: 836 RVA: 0x000071E3 File Offset: 0x000053E3
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("Độ rộng vùng xem kết quả CLS")]
		[Browsable(true)]
		[DisplayName("Độ rộng vung xem kết quả CLS")]
		public int DorongVungKetquaCLS { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000345 RID: 837 RVA: 0x000071EC File Offset: 0x000053EC
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00007203 File Offset: 0x00005403
		[ReadOnly(false)]
		[DisplayName("ID kho vật tư vừa kê")]
		[Browsable(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("ID kho vật tư vừa kê")]
		public int IDKhoVT { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000720C File Offset: 0x0000540C
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00007223 File Offset: 0x00005423
		[Description("ID kho vừa kê")]
		[DisplayName("ID kho vừa kê")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		public int IDKho { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000722C File Offset: 0x0000542C
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00007243 File Offset: 0x00005443
		[ReadOnly(false)]
		[DisplayName("Tìm trên lưới trước")]
		[Description("true=Khi gõ mã bệnh nhân sẽ ưu tiên tìm trên lưới trước. Nếu không có mới tìm từ CSDL. False=Luôn tìm từ CSDL")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool Timtrenluoi { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000724C File Offset: 0x0000544C
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00007263 File Offset: 0x00005463
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Tự động thu gọn phiếu CLS")]
		[DisplayName("Tự động thu gọn phiếu CLS")]
		public bool TudongthugonCLS { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000726C File Offset: 0x0000546C
		// (set) Token: 0x0600034E RID: 846 RVA: 0x00007283 File Offset: 0x00005483
		[DisplayName("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[ReadOnly(false)]
		[Description("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool Hienthinhomthuoc { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000728C File Offset: 0x0000548C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x000072A3 File Offset: 0x000054A3
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Luôn hỏi người dùng khi thực hiện thao tác xóa thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Hỏi trước khi xóa thuốc")]
		public bool Hoitruockhixoathuoc { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000072AC File Offset: 0x000054AC
		// (set) Token: 0x06000352 RID: 850 RVA: 0x000072C3 File Offset: 0x000054C3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("True=Hiển thị thông tin Bệnh nhân ngay sau khi Click chuột. False=Phải nhấn nút chọn")]
		[DisplayName("Xem ngay sau khi click chuột")]
		public bool ViewAfterClick { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000072CC File Offset: 0x000054CC
		// (set) Token: 0x06000354 RID: 852 RVA: 0x000072E3 File Offset: 0x000054E3
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Thêm CLS ngay sau khi chọn")]
		[DisplayName("Thêm CLS ngay sau khi chọn")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Chidinhnhanh { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000072EC File Offset: 0x000054EC
		// (set) Token: 0x06000356 RID: 854 RVA: 0x00007303 File Offset: 0x00005503
		[DisplayName("Cho phép in đơn thuốc khi tạo đơn")]
		[ReadOnly(false)]
		[Description("Cho phép in đơn thuốc khi tạo đơn")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool ChophepIndonthuoc { get; set; }
	}
}
