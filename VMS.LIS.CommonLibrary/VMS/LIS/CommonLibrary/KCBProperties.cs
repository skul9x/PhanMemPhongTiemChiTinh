using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000085 RID: 133
	public class KCBProperties
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x00023CDC File Offset: 0x00021EDC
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00023D68 File Offset: 0x00021F68
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00023D7F File Offset: 0x00021F7F
		[Browsable(true)]
		[DisplayName("Nhập ngày tháng năm sinh")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("true=Nhập ngày tháng năm sinh.False= Nhập năm sinh")]
		public bool Nhapngaythangnamsinh { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00023D88 File Offset: 0x00021F88
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00023D9F File Offset: 0x00021F9F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Yêu cầu nhập giới tính")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("true=Yêu cầu nhập giới tính khi thêm mới.False= giữ nguyên giới tính vừa chọn")]
		public bool SexInput { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00023DA8 File Offset: 0x00021FA8
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00023DBF File Offset: 0x00021FBF
		[Browsable(true)]
		[DisplayName("Cho phép xóa")]
		[ReadOnly(false)]
		[Category("Cấu hình Xóa đăng ký khám")]
		[Description("True=Cho phép xóa đăng ký khám cùng các chỉ định CLS+Đơn thuốc nếu như chưa được thanh toán.False= không cho phép xóa nếu đã có đơn thuốc hoặc chỉ định CLS")]
		public bool FullDelete { get; set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00023DC8 File Offset: 0x00021FC8
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00023DDF File Offset: 0x00021FDF
		[Category("Cấu hình hỏi xác nhận")]
		[DisplayName("Hỏi khi không đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("True=Nếu Bệnh nhân chưa có phòng khám nào mà nhấn nút Ghi thì sẽ cảnh báo để biết")]
		public bool Hoikhikhongdangkyphongkham { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00023DE8 File Offset: 0x00021FE8
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00023DFF File Offset: 0x00021FFF
		[DisplayName("Thanh toán cả phí dịch vụ kèm theo")]
		[Description("True=Thanh toán cả phí dịch vụ kèm theo (nếu có)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình thanh toán")]
		public bool Thanhtoancaphidichvukemtheo { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00023E08 File Offset: 0x00022008
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x00023E1F File Offset: 0x0002201F
		[Category("Cấu hình in hóa đơn")]
		[DisplayName("Hỏi trước khi thanh toán")]
		[Description("Hỏi trước khi thanh toán tiền dăng ký phòng khám ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Hoitruockhithanhtoan { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00023E28 File Offset: 0x00022028
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x00023E3F File Offset: 0x0002203F
		[Browsable(true)]
		[Category("Cấu hình in hóa đơn")]
		[DisplayName("Xem trước khi in hóa đơn")]
		[ReadOnly(false)]
		[Description("Xem trước khi in hóa đơn")]
		public bool PreviewHoadon { get; set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00023E48 File Offset: 0x00022048
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x00023E5F File Offset: 0x0002205F
		[DisplayName("Cho phép thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in hóa đơn")]
		[Description("Cho phép thanh toán tiền khám tại quầy tiếp đón")]
		public bool Chophepthanhtoan { get; set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00023E68 File Offset: 0x00022068
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x00023E7F File Offset: 0x0002207F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Kiểu hiển thị nút")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		public Kieuhienthi Kieuhienthi { get; set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00023E88 File Offset: 0x00022088
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x00023E9F File Offset: 0x0002209F
		[Browsable(true)]
		[DisplayName("Kiểu hiển thị nút")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		public bool CapnhatNeuThanhtoanhet { get; set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00023EA8 File Offset: 0x000220A8
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00023EBF File Offset: 0x000220BF
		[DisplayName("Hiển thị nút trên lưới đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Hiển thị nút trên lưới đăng ký phòng khám")]
		public bool Hienthinuttrenluoi { get; set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00023EC8 File Offset: 0x000220C8
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x00023EDF File Offset: 0x000220DF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Gõ mã=true; Gõ kiểu khám+phòng khám=false")]
		[DisplayName("Chọn dịch vụ KCB bằng cách gõ Mã ")]
		public bool GoMaDvu { get; set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00023EE8 File Offset: 0x000220E8
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00023EFF File Offset: 0x000220FF
		[DisplayName("Tự động thêm mới liên tục")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Tự động thêm mới liên tục")]
		public bool Tudongthemmoi { get; set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00023F08 File Offset: 0x00022108
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x00023F1F File Offset: 0x0002211F
		[DisplayName("Ẩn đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Ẩn đăng ký phòng khám")]
		public bool Andangky { get; set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00023F28 File Offset: 0x00022128
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00023F3F File Offset: 0x0002213F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Xóa thông tin BHYT")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("true=Xóa thông tin liên quan đến BHYT nếu người dùng chuyển từ BHYT sang Dịch vụ. false= Giữ lại thông tin để có thể chuyển lại")]
		public bool XoaBHYT { get; set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00023F48 File Offset: 0x00022148
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x00023F5F File Offset: 0x0002215F
		[Browsable(true)]
		[DisplayName("Độ rộng chỉ định CLS")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Độ rộng chỉ định CLS. Chỉ có tác dụng khi tham số hệ thống KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM=1<->Có cho phép chỉ định không thông qua bác sĩ khám ")]
		public int Chieurong { get; set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00023F68 File Offset: 0x00022168
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x00023F7F File Offset: 0x0002217F
		[DisplayName("Độ cao vùng đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Độ cao vùng đăng ký phòng khám")]
		public int Chieucao { get; set; }
	}
}
