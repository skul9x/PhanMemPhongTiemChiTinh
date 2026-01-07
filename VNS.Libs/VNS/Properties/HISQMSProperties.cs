using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200007F RID: 127
	public class HISQMSProperties
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x0001E800 File Offset: 0x0001CA00
		public HISQMSProperties()
		{
			this.ThoiGianCho = 3U;
			this.TestMode = false;
			this.ThoiGianTuDongLay = 3000;
			this.IsQMS = false;
			this.IsChoKham = true;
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
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001E8AC File Offset: 0x0001CAAC
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0001E8C3 File Offset: 0x0001CAC3
		[Category("Cấu hình số khám ưu tiên")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Chỉ hiển thị số ưu tiên")]
		[DisplayName("Chỉ hiển thị số ưu tiên")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001E8CC File Offset: 0x0001CACC
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0001E8E3 File Offset: 0x0001CAE3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình số khám ưu tiên")]
		[Description("Cho phép lấy số ưu tiên")]
		[DisplayName("Cho phép lấy số ưu tiên")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0001E903 File Offset: 0x0001CB03
		[ReadOnly(false)]
		[DisplayName("Đối tượng KCB")]
		[Browsable(true)]
		[Category("Cấu hình mã đối tượng KCB.")]
		[Description("Mã đối tượng KCB")]
		public string MaDoituongKCB { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0001E90C File Offset: 0x0001CB0C
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0001E923 File Offset: 0x0001CB23
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt")]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[DisplayName("Cho phép dùng QMS ")]
		public bool IsQMS { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0001E92C File Offset: 0x0001CB2C
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0001E943 File Offset: 0x0001CB43
		[DisplayName("Cho phép hiển thị chờ khám ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt")]
		[Description("Cho phép hiển thị phần chờ khám")]
		public bool IsChoKham { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001E94C File Offset: 0x0001CB4C
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0001E963 File Offset: 0x0001CB63
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt phòng khám bệnh")]
		[Description("Cấu hình mã khoa phòng của bác sỹ đang thực hiện")]
		[DisplayName("Mã khoa phòng thực hiện")]
		public string MaPhongKham { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0001E96C File Offset: 0x0001CB6C
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0001E983 File Offset: 0x0001CB83
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt phòng khám bệnh")]
		[Description("Số lượng hiển thị trên màn hình")]
		[DisplayName("Số lượng hiển thị trên màn hình chờ ")]
		public int SoLuongHienThi { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0001E98C File Offset: 0x0001CB8C
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0001E9A3 File Offset: 0x0001CBA3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt phòng khám bệnh")]
		[Description("Thời gian sẽ tự động lấy lại dữ liệu")]
		[DisplayName("Thời gian sẽ tự động lấy lại dữ liệu ")]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0001E9AC File Offset: 0x0001CBAC
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0001E9C3 File Offset: 0x0001CBC3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Mã quầy thu ngân cần hiển thị số")]
		[DisplayName("Mã quầy thu ngân cần  ")]
		public string MaQuay { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0001E9E3 File Offset: 0x0001CBE3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Tên quầy thu ngân cần hiển thị số")]
		[DisplayName("Tên quầy thu ngân cần  ")]
		public string TenQuay { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0001E9EC File Offset: 0x0001CBEC
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0001EA03 File Offset: 0x0001CC03
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Tên Bệnh Viện")]
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0001EA0C File Offset: 0x0001CC0C
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0001EA23 File Offset: 0x0001CC23
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Font size ")]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Cỡ chữ của hệ thống")]
		public int FontSize { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0001EA2C File Offset: 0x0001CC2C
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x0001EA43 File Offset: 0x0001CC43
		[Browsable(true)]
		[DisplayName("Font size loại bệnh nhân ")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Cỡ chữ của loại bệnh nhân")]
		public int LoaiBNFontSize { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0001EA4C File Offset: 0x0001CC4C
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0001EA63 File Offset: 0x0001CC63
		[Description("Thời gian chờ sau mỗi đợt gọi bằng tay")]
		[DisplayName("Thời gian chờ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt")]
		public uint ThoiGianCho { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0001EA83 File Offset: 0x0001CC83
		[DisplayName("Chế độ chạy test")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt")]
		[Description("Cấu hình chế độ chạy cho phép test hoặc chạy thật")]
		public bool TestMode { get; set; }
	}
}
