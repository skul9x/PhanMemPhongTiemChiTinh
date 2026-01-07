using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000089 RID: 137
	public class KCBProperties
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x0001F4D8 File Offset: 0x0001D6D8
		public KCBProperties()
		{
			this.Chophepthanhtoan = false;
			this.XoaBHYT = false;
			this.Anchidinh = false;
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
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001F564 File Offset: 0x0001D764
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001F57B File Offset: 0x0001D77B
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("true=Yêu cầu nhập giới tính khi thêm mới.False= giữ nguyên giới tính vừa chọn")]
		[DisplayName("Yêu cầu nhập giới tính")]
		public bool SexInput { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001F584 File Offset: 0x0001D784
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001F59B File Offset: 0x0001D79B
		[DisplayName("Cho phép xóa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Xóa đăng ký khám")]
		[Description("True=Cho phép xóa đăng ký khám cùng các chỉ định CLS+Đơn thuốc nếu như chưa được thanh toán.False= không cho phép xóa nếu đã có đơn thuốc hoặc chỉ định CLS")]
		public bool FullDelete { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001F5A4 File Offset: 0x0001D7A4
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001F5BB File Offset: 0x0001D7BB
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Hỏi khi không đăng ký phòng khám")]
		[Category("Cấu hình hỏi xác nhận")]
		[Description("True=Nếu Bệnh nhân chưa có phòng khám nào mà nhấn nút Ghi thì sẽ cảnh báo để biết")]
		public bool Hoikhikhongdangkyphongkham { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001F5C4 File Offset: 0x0001D7C4
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001F5DB File Offset: 0x0001D7DB
		[Browsable(true)]
		[DisplayName("Thanh toán cả phí dịch vụ kèm theo")]
		[ReadOnly(false)]
		[Category("Cấu hình thanh toán")]
		[Description("True=Thanh toán cả phí dịch vụ kèm theo (nếu có)")]
		public bool Thanhtoancaphidichvukemtheo { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001F5FB File Offset: 0x0001D7FB
		[Description("Hỏi trước khi thanh toán tiền dăng ký phòng khám ")]
		[DisplayName("Hỏi trước khi thanh toán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in hóa đơn")]
		public bool Hoitruockhithanhtoan { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001F604 File Offset: 0x0001D804
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0001F61B File Offset: 0x0001D81B
		[DisplayName("Xem trước khi in hóa đơn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in hóa đơn")]
		[Description("Xem trước khi in hóa đơn")]
		public bool PreviewHoadon { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001F624 File Offset: 0x0001D824
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0001F63B File Offset: 0x0001D83B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cho phép thanh toán")]
		[Category("Cấu hình in hóa đơn")]
		[Description("Cho phép thanh toán tiền khám tại quầy tiếp đón")]
		public bool Chophepthanhtoan { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001F644 File Offset: 0x0001D844
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0001F65B File Offset: 0x0001D85B
		[Browsable(true)]
		[DisplayName("Kiểu hiển thị nút")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		public Kieuhienthi Kieuhienthi { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001F664 File Offset: 0x0001D864
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0001F67B File Offset: 0x0001D87B
		[Browsable(true)]
		[DisplayName("Kiểu hiển thị nút")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Kiểu hiển thị nút chức năng: thanh toán, in phiếu, xóa khám")]
		public bool CapnhatNeuThanhtoanhet { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001F684 File Offset: 0x0001D884
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0001F69B File Offset: 0x0001D89B
		[DisplayName("Hiển thị nút trên lưới đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Hiển thị nút trên lưới đăng ký phòng khám")]
		public bool Hienthinuttrenluoi { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0001F6A4 File Offset: 0x0001D8A4
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0001F6BB File Offset: 0x0001D8BB
		[Browsable(true)]
		[DisplayName("Chọn dịch vụ KCB bằng cách gõ Mã ")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Gõ mã=true; Gõ kiểu khám+phòng khám=false")]
		public bool GoMaDvu { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0001F6C4 File Offset: 0x0001D8C4
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0001F6DB File Offset: 0x0001D8DB
		[Browsable(true)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Tự động thêm mới liên tục")]
		[DisplayName("Tự động thêm mới liên tục")]
		[ReadOnly(false)]
		public bool Tudongthemmoi { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001F6E4 File Offset: 0x0001D8E4
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0001F6FB File Offset: 0x0001D8FB
		[DisplayName("Ẩn đăng ký phòng khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Ẩn đăng ký phòng khám")]
		public bool Andangky { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001F704 File Offset: 0x0001D904
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0001F71B File Offset: 0x0001D91B
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("true=Xóa thông tin liên quan đến BHYT nếu người dùng chuyển từ BHYT sang Dịch vụ. false= Giữ lại thông tin để có thể chuyển lại")]
		[DisplayName("Xóa thông tin BHYT")]
		public bool XoaBHYT { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001F724 File Offset: 0x0001D924
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001F73B File Offset: 0x0001D93B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Ẩn đăng ký chỉ định CLS")]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Ẩn đăng ký chỉ định CLS")]
		public bool Anchidinh { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001F744 File Offset: 0x0001D944
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0001F75B File Offset: 0x0001D95B
		[Browsable(true)]
		[DisplayName("Độ rộng chỉ định CLS")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Độ rộng chỉ định CLS")]
		public int Chieurong { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001F764 File Offset: 0x0001D964
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001F77B File Offset: 0x0001D97B
		[Browsable(true)]
		[DisplayName("Độ cao vùng đăng ký phòng khám")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng tiếp đón Bệnh nhân")]
		[Description("Độ cao vùng đăng ký phòng khám")]
		public int Chieucao { get; set; }
	}
}
