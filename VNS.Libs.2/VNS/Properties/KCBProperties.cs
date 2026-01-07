using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000027 RID: 39
	public class KCBProperties
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x00006BBC File Offset: 0x00004DBC
		public KCBProperties()
		{
			this.Chophepthanhtoan = false;
			this.XoaBHYT = false;
			this.Andangky = true;
			this.Chieurong = 480;
			this.Chieucao = 0;
			this.GoMaDvu = false;
			this.Tudongthemmoi = true;
			this.Hoitruockhithanhtoan = true;
			this.Kieuhienthi = Kieuhienthi.Cahai;
			this.Thanhtoancaphidichvukemtheo = true;
			this.Hoikhikhongdangkyphongkham = true;
			this.FullDelete = false;
			this.SexInput = true;
			this.Nhapngaythangnamsinh = false;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00006C48 File Offset: 0x00004E48
		// (set) Token: 0x060002FB RID: 763 RVA: 0x00006C5F File Offset: 0x00004E5F
		[DisplayName("Nhập ngày tháng năm sinh")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("true=Nhập ngày tháng năm sinh.False= Nhập năm sinh")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		public bool Nhapngaythangnamsinh { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00006C68 File Offset: 0x00004E68
		// (set) Token: 0x060002FD RID: 765 RVA: 0x00006C7F File Offset: 0x00004E7F
		[Browsable(true)]
		[DisplayName("Yêu cầu nhập giới tính")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("true=Yêu cầu nhập giới tính khi thêm mới.False= giữ nguyên giới tính vừa chọn")]
		public bool SexInput { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00006C88 File Offset: 0x00004E88
		// (set) Token: 0x060002FF RID: 767 RVA: 0x00006C9F File Offset: 0x00004E9F
		[Category("Cấu hình Xóa đăng ký khám")]
		[DisplayName("Cho phép xóa")]
		[ReadOnly(false)]
		[Description("True=Cho phép xóa đăng ký khám cùng các chỉ định CLS+Đơn thuốc nếu như chưa được thanh toán.False= không cho phép xóa nếu đã có đơn thuốc hoặc chỉ định CLS")]
		[Browsable(true)]
		public bool FullDelete { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00006CA8 File Offset: 0x00004EA8
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00006CBF File Offset: 0x00004EBF
		[Browsable(true)]
		[Description("True=Nếu Bệnh nhân chưa có phòng khám nào mà nhấn nút Ghi thì sẽ cảnh báo để biết")]
		[DisplayName("Hỏi khi không đăng ký phòng khám")]
		[ReadOnly(false)]
		[Category("Cấu hình hỏi xác nhận")]
		public bool Hoikhikhongdangkyphongkham { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00006CC8 File Offset: 0x00004EC8
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00006CDF File Offset: 0x00004EDF
		[ReadOnly(false)]
		[Category("Cấu hình thanh toán")]
		[Description("True=Thanh toán cả phí dịch vụ kèm theo (nếu có)")]
		[DisplayName("Thanh toán cả phí dịch vụ kèm theo")]
		[Browsable(true)]
		public bool Thanhtoancaphidichvukemtheo { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00006CE8 File Offset: 0x00004EE8
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00006CFF File Offset: 0x00004EFF
		[Browsable(true)]
		[Category("Cấu hình in hóa đơn")]
		[DisplayName("Hỏi trước khi thanh toán")]
		[Description("Hỏi trước khi thanh toán tiền dăng ký phòng khám ")]
		[ReadOnly(false)]
		public bool Hoitruockhithanhtoan { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00006D08 File Offset: 0x00004F08
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00006D1F File Offset: 0x00004F1F
		[Browsable(true)]
		[DisplayName("Xem trước khi in hóa đơn")]
		[ReadOnly(false)]
		[Category("Cấu hình in hóa đơn")]
		[Description("Xem trước khi in hóa đơn")]
		public bool PreviewHoadon { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00006D28 File Offset: 0x00004F28
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00006D3F File Offset: 0x00004F3F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in hóa đơn")]
		[Description("Cho phép thanh toán tiền khám tại quầy tiếp đón")]
		[DisplayName("Cho phép thanh toán")]
		public bool Chophepthanhtoan { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00006D48 File Offset: 0x00004F48
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00006D5F File Offset: 0x00004F5F
		[DisplayName("Kiểu hiển thị nút")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		public Kieuhienthi Kieuhienthi { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00006D68 File Offset: 0x00004F68
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00006D7F File Offset: 0x00004F7F
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[DisplayName("Kiểu hiển thị nút")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		[Browsable(true)]
		public bool CapnhatNeuThanhtoanhet { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00006D88 File Offset: 0x00004F88
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00006D9F File Offset: 0x00004F9F
		[ReadOnly(false)]
		[DisplayName("Hiển thị nút trên lưới đăng ký phòng khám")]
		[Description("Hiển thị nút trên lưới đăng ký phòng khám")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Browsable(true)]
		public bool Hienthinuttrenluoi { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00006DA8 File Offset: 0x00004FA8
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00006DBF File Offset: 0x00004FBF
		[Description("Gõ mã=true; Gõ kiểu khám+phòng khám=false")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Chọn dịch vụ KCB bằng cách gõ Mã ")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		public bool GoMaDvu { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00006DC8 File Offset: 0x00004FC8
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00006DDF File Offset: 0x00004FDF
		[Browsable(true)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[ReadOnly(false)]
		[Description("Tự động thêm mới liên tục")]
		[DisplayName("Tự động thêm mới liên tục")]
		public bool Tudongthemmoi { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00006DE8 File Offset: 0x00004FE8
		// (set) Token: 0x06000315 RID: 789 RVA: 0x00006DFF File Offset: 0x00004FFF
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Ẩn đăng ký phòng khám")]
		[DisplayName("Ẩn đăng ký phòng khám")]
		[Browsable(true)]
		public bool Andangky { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00006E08 File Offset: 0x00005008
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00006E1F File Offset: 0x0000501F
		[Description("true=Xóa thông tin liên quan đến BHYT nếu người dùng chuyển từ BHYT sang Dịch vụ. false= Giữ lại thông tin để có thể chuyển lại")]
		[DisplayName("Xóa thông tin BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		public bool XoaBHYT { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00006E28 File Offset: 0x00005028
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00006E3F File Offset: 0x0000503F
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Browsable(true)]
		[Description("Độ rộng chỉ định CLS. Chỉ có tác dụng khi tham số hệ thống KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM=1<->Có cho phép chỉ định không thông qua bác sĩ khám ")]
		[ReadOnly(false)]
		[DisplayName("Độ rộng chỉ định CLS")]
		public int Chieurong { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00006E48 File Offset: 0x00005048
		// (set) Token: 0x0600031B RID: 795 RVA: 0x00006E5F File Offset: 0x0000505F
		[ReadOnly(false)]
		[Description("Độ cao vùng đăng ký phòng khám")]
		[Browsable(true)]
		[DisplayName("Độ cao vùng đăng ký phòng khám")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		public int Chieucao { get; set; }
	}
}
