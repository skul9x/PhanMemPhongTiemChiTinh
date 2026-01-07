using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200001D RID: 29
	public class HISQMSProperties
	{
		// Token: 0x06000255 RID: 597 RVA: 0x00005EB8 File Offset: 0x000040B8
		public HISQMSProperties()
		{
			this.ThoiGianCho = 3U;
			this.TestMode = false;
			this.ThoiGianTuDongLay = 3000;
			this.HienThiBacSyKham = true;
			this.TenBacSyHienThi = "";
			this.IsQMS = false;
			this.MaQuay = "QUAY_1";
			this.TenQuay = "Quầy thu ngân số 1";
			this.TenBenhVien = "BỆNH VIỆN NỘI TIẾT TRUNG ƯƠNG";
			this.FontSize = 400;
			this.LoaiBNFontSize = 80;
			this.SoLuongHienThi = 5;
			this.MaPhongKham = "P6";
			this.Chopheplaysouutien = false;
			this.Chilaysouutien = false;
			this.MaDoituongKCB = "ALL";
			this.LoaiQMS_bo = "NO";
			this.TenLoaiQMS = "";
			this.LoaiQMS = 0;
			this.TenSothuong = "SỐ THƯỜNG";
			this.TenSoUutien = "SỐ ƯU TIÊN";
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00005FA8 File Offset: 0x000041A8
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00005FBF File Offset: 0x000041BF
		[Browsable(true)]
		[DisplayName("Tên số thường")]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Tên số thường hiển thị ở màn hình chờ")]
		[ReadOnly(false)]
		public string TenSothuong { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00005FC8 File Offset: 0x000041C8
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00005FDF File Offset: 0x000041DF
		[DisplayName("Tên số ưu tiên")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Tên số ưu tiên hiển thị ở màn hình chờ")]
		public string TenSoUutien { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00005FE8 File Offset: 0x000041E8
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00005FFF File Offset: 0x000041FF
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Để trắng=Hệ thống tự phân biệt. Ngược lại, nếu muốn tách riêng phòng tiếp đón sử dụng số KHÁC thì để tên loại số đó. Ví dụ: Số tiêm chủng, Số đặc biệt...")]
		[DisplayName("Tên loại QMS: Số ưu tiên, Số thường, Số tiêm chủng")]
		[Browsable(true)]
		public string TenLoaiQMS { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00006008 File Offset: 0x00004208
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000601F File Offset: 0x0000421F
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Loại QMS bỏ không lấy.NO=Không bỏ số nào. Ngược lại, muốn bỏ số thường thì đặt 0. muốn bỏ số thường+số ưu tiên thì đặt 0,1. ...")]
		[DisplayName("Loại QMS bỏ")]
		public string LoaiQMS_bo { get; set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00006028 File Offset: 0x00004228
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000603F File Offset: 0x0000423F
		[DisplayName("Loại QMS lấy")]
		[Browsable(true)]
		[Description("Loại QMS lấy.-1= Không xác định. Muốn lấy số thường thì đặt 0. muốn lấy số khác đặt=2. Số ưu tiên hệ thống tự động dò")]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[ReadOnly(false)]
		public int LoaiQMS { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00006048 File Offset: 0x00004248
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000605F File Offset: 0x0000425F
		[Description("Chỉ hiển thị số ưu tiên tại quầy tiếp đón")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Chỉ hiển thị số ưu tiên tại quầy tiếp đón")]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00006068 File Offset: 0x00004268
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000607F File Offset: 0x0000427F
		[Browsable(true)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[ReadOnly(false)]
		[Description("Cho phép lấy số ưu tiên tại quầy tiếp đón(Tổng số QMS= Tổng số thường+Tổng số ưu tiên). Nếu không thì hệ thống chỉ lấy số thường")]
		[DisplayName("Cho phép lấy số ưu tiên tại quầy tiếp đón này")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00006088 File Offset: 0x00004288
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000609F File Offset: 0x0000429F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình mã đối tượng KCB.")]
		[Description("Mã đối tượng KCB")]
		[DisplayName("Đối tượng KCB")]
		public string MaDoituongKCB { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000266 RID: 614 RVA: 0x000060A8 File Offset: 0x000042A8
		// (set) Token: 0x06000267 RID: 615 RVA: 0x000060BF File Offset: 0x000042BF
		[DisplayName("Cho phép dùng QMS ")]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		public bool IsQMS { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000268 RID: 616 RVA: 0x000060C8 File Offset: 0x000042C8
		// (set) Token: 0x06000269 RID: 617 RVA: 0x000060DF File Offset: 0x000042DF
		[Description("Mã phòng khám sử dụng QMS chờ khám")]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Mã phòng khám sử dụng QMS")]
		public string MaPhongKham { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600026A RID: 618 RVA: 0x000060E8 File Offset: 0x000042E8
		// (set) Token: 0x0600026B RID: 619 RVA: 0x000060FF File Offset: 0x000042FF
		[ReadOnly(false)]
		[Description("Số lượng hiển thị trên màn hình")]
		[DisplayName("Số lượng hiển thị trên màn hình chờ ")]
		[Browsable(true)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		public int SoLuongHienThi { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00006108 File Offset: 0x00004308
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000611F File Offset: 0x0000431F
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Browsable(true)]
		[Description("Cho phép hiển thị bác sỹ khám ngoài màn hình hiển thị")]
		[DisplayName("Hiển thị bác sỹ khám")]
		public bool HienThiBacSyKham { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00006128 File Offset: 0x00004328
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000613F File Offset: 0x0000433F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Description("Tên bác sỹ hiển thị ngoài màn hình")]
		[DisplayName("Tên bác sỹ hiển thị ngoài màn hình")]
		public string TenBacSyHienThi { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00006148 File Offset: 0x00004348
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000615F File Offset: 0x0000435F
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Description("Thời gian sẽ tự động lấy lại dữ liệu")]
		[DisplayName("Thời gian sẽ tự động lấy lại dữ liệu ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00006168 File Offset: 0x00004368
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000617F File Offset: 0x0000437F
		[DisplayName("Mã quầy tiếp đón")]
		[Browsable(true)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Mã quầy tiếp đón")]
		[ReadOnly(false)]
		public string MaQuay { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00006188 File Offset: 0x00004388
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000619F File Offset: 0x0000439F
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Browsable(true)]
		[DisplayName("Tên quầy tiếp đón")]
		[Description("Tên quầy tiếp đón")]
		[ReadOnly(false)]
		public string TenQuay { get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000061A8 File Offset: 0x000043A8
		// (set) Token: 0x06000277 RID: 631 RVA: 0x000061BF File Offset: 0x000043BF
		[ReadOnly(false)]
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[Browsable(true)]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		[Category("Tên Bệnh Viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000278 RID: 632 RVA: 0x000061C8 File Offset: 0x000043C8
		// (set) Token: 0x06000279 RID: 633 RVA: 0x000061DF File Offset: 0x000043DF
		[DisplayName("Cỡ chữ QMS")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Cỡ chữ QMS: 01,02,99,100...")]
		public int FontSize { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600027A RID: 634 RVA: 0x000061E8 File Offset: 0x000043E8
		// (set) Token: 0x0600027B RID: 635 RVA: 0x000061FF File Offset: 0x000043FF
		[DisplayName("Cỡ chữ loại QMS")]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Cỡ chữ loại QMS: Số thường, Số ưu tiên...")]
		[Browsable(true)]
		public int LoaiBNFontSize { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00006208 File Offset: 0x00004408
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000621F File Offset: 0x0000441F
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		[Browsable(true)]
		[DisplayName("Thời gian chờ")]
		[Description("Thời gian chờ sau mỗi đợt gọi bằng tay")]
		public uint ThoiGianCho { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00006228 File Offset: 0x00004428
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000623F File Offset: 0x0000443F
		[Description("Cấu hình chế độ chạy cho phép test hoặc chạy thật")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		[DisplayName("Chế độ chạy test")]
		public bool TestMode { get; set; }
	}
}
