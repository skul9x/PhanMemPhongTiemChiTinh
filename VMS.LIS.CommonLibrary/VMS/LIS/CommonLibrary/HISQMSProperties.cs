using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200007B RID: 123
	public class HISQMSProperties
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x00023000 File Offset: 0x00021200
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x000230F0 File Offset: 0x000212F0
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x00023107 File Offset: 0x00021307
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Tên số thường hiển thị ở màn hình chờ")]
		[DisplayName("Tên số thường")]
		public string TenSothuong { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00023110 File Offset: 0x00021310
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00023127 File Offset: 0x00021327
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Tên số ưu tiên hiển thị ở màn hình chờ")]
		[DisplayName("Tên số ưu tiên")]
		public string TenSoUutien { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00023130 File Offset: 0x00021330
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00023147 File Offset: 0x00021347
		[DisplayName("Tên loại QMS: Số ưu tiên, Số thường, Số tiêm chủng")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Để trắng=Hệ thống tự phân biệt. Ngược lại, nếu muốn tách riêng phòng tiếp đón sử dụng số KHÁC thì để tên loại số đó. Ví dụ: Số tiêm chủng, Số đặc biệt...")]
		public string TenLoaiQMS { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00023150 File Offset: 0x00021350
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00023167 File Offset: 0x00021367
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Loại QMS bỏ")]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Loại QMS bỏ không lấy.NO=Không bỏ số nào. Ngược lại, muốn bỏ số thường thì đặt 0. muốn bỏ số thường+số ưu tiên thì đặt 0,1. ...")]
		public string LoaiQMS_bo { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00023170 File Offset: 0x00021370
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00023187 File Offset: 0x00021387
		[Browsable(true)]
		[DisplayName("Loại QMS lấy")]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Loại QMS lấy.-1= Không xác định. Muốn lấy số thường thì đặt 0. muốn lấy số khác đặt=2. Số ưu tiên hệ thống tự động dò")]
		public int LoaiQMS { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00023190 File Offset: 0x00021390
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x000231A7 File Offset: 0x000213A7
		[DisplayName("Chỉ hiển thị số ưu tiên tại quầy tiếp đón")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Chỉ hiển thị số ưu tiên tại quầy tiếp đón")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x000231B0 File Offset: 0x000213B0
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x000231C7 File Offset: 0x000213C7
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép lấy số ưu tiên tại quầy tiếp đón(Tổng số QMS= Tổng số thường+Tổng số ưu tiên). Nếu không thì hệ thống chỉ lấy số thường")]
		[DisplayName("Cho phép lấy số ưu tiên tại quầy tiếp đón này")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x000231D0 File Offset: 0x000213D0
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x000231E7 File Offset: 0x000213E7
		[ReadOnly(false)]
		[DisplayName("Đối tượng KCB")]
		[Browsable(true)]
		[Category("Cấu hình mã đối tượng KCB.")]
		[Description("Mã đối tượng KCB")]
		public string MaDoituongKCB { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000231F0 File Offset: 0x000213F0
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00023207 File Offset: 0x00021407
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[DisplayName("Cho phép dùng QMS ")]
		public bool IsQMS { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00023210 File Offset: 0x00021410
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x00023227 File Offset: 0x00021427
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Mã phòng khám sử dụng QMS chờ khám")]
		[DisplayName("Mã phòng khám sử dụng QMS")]
		public string MaPhongKham { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00023230 File Offset: 0x00021430
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00023247 File Offset: 0x00021447
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Description("Số lượng hiển thị trên màn hình")]
		[DisplayName("Số lượng hiển thị trên màn hình chờ ")]
		public int SoLuongHienThi { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00023250 File Offset: 0x00021450
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00023267 File Offset: 0x00021467
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Description("Cho phép hiển thị bác sỹ khám ngoài màn hình hiển thị")]
		[DisplayName("Hiển thị bác sỹ khám")]
		public bool HienThiBacSyKham { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00023270 File Offset: 0x00021470
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00023287 File Offset: 0x00021487
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên bác sỹ hiển thị ngoài màn hình")]
		[DisplayName("Tên bác sỹ hiển thị ngoài màn hình")]
		public string TenBacSyHienThi { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00023290 File Offset: 0x00021490
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x000232A7 File Offset: 0x000214A7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi phòng khám bệnh")]
		[Description("Thời gian sẽ tự động lấy lại dữ liệu")]
		[DisplayName("Thời gian sẽ tự động lấy lại dữ liệu ")]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x000232B0 File Offset: 0x000214B0
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x000232C7 File Offset: 0x000214C7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Mã quầy tiếp đón")]
		[DisplayName("Mã quầy tiếp đón")]
		public string MaQuay { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000232D0 File Offset: 0x000214D0
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x000232E7 File Offset: 0x000214E7
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tên quầy tiếp đón")]
		[DisplayName("Tên quầy tiếp đón")]
		public string TenQuay { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x000232F0 File Offset: 0x000214F0
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00023307 File Offset: 0x00021507
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Tên Bệnh Viện")]
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00023310 File Offset: 0x00021510
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00023327 File Offset: 0x00021527
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[Description("Cỡ chữ QMS: 01,02,99,100...")]
		[DisplayName("Cỡ chữ QMS")]
		public int FontSize { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00023330 File Offset: 0x00021530
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00023347 File Offset: 0x00021547
		[Category("Cấu hình QMS Quầy tiếp đón")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cỡ chữ loại QMS: Số thường, Số ưu tiên...")]
		[DisplayName("Cỡ chữ loại QMS")]
		public int LoaiBNFontSize { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00023350 File Offset: 0x00021550
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00023367 File Offset: 0x00021567
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		[Description("Thời gian chờ sau mỗi đợt gọi bằng tay")]
		[DisplayName("Thời gian chờ")]
		public uint ThoiGianCho { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00023370 File Offset: 0x00021570
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00023387 File Offset: 0x00021587
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợi")]
		[Description("Cấu hình chế độ chạy cho phép test hoặc chạy thật")]
		[DisplayName("Chế độ chạy test")]
		public bool TestMode { get; set; }
	}
}
