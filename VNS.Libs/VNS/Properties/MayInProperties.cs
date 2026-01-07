using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000086 RID: 134
	public class MayInProperties
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0001EC98 File Offset: 0x0001CE98
		public MayInProperties()
		{
			this.TenMayInPhieuKCB = "";
			this.TenMayInHoadon = "";
			this.TenMayInBienlai = "";
			this.Tenmayincuoicung = "";
			this.PreviewInPhoiBHYT = true;
			this.PreviewInHoadon = true;
			this.PreviewInBienlai = true;
			this.PreviewInDonthuoc = true;
			this.PreviewInCLS = true;
			this.PreviewPhieuKCB = true;
			this.PreviewInTomtatDieutriNgoaitru = true;
			this.CoGiayInBienlai = Papersize.A4;
			this.CoGiayInTomtatDieutriNgoaitru = Papersize.A4;
			this.CoGiayInDonthuoc = Papersize.A4;
			this.CoGiayInCLS = Papersize.A4;
			this.CoGiayInPhieuKCB = Papersize.A4;
			this.KieuInPhieuKCB = KieuIn.Innhiet;
			this.InPhieuKCBsaukhiluu = true;
			this.InHoadonSaukhithanhtoan_KCB = false;
			this.InCLSsaukhiluu = false;
			this.InDonthuocsaukhiluu = false;
			this.Kieuinhoadon = 1;
			this.mauinhoadon = "mau1";
			this.mauinbienlai = "mau1";
			this.TieudeBienlaiBHYT = "BIÊN LAI THU TIỀN ĐỐI TƯỢNG BHYT";
			this.TieudeBienlaiDV = "BIÊN LAI THU TIỀN ĐỐI TƯỢNG DỊCH VỤ";
			this.Tieudehoadon = "HÓA ĐƠN";
			this.TieudephoiBHYT = "BẢNG KÊ CHI PHÍ KCB NGOẠI TRÚ";
			this.TudonginhoadonSaukhiThanhtoan = true;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0001EDC0 File Offset: 0x0001CFC0
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0001EDD7 File Offset: 0x0001CFD7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("Tự dộng in sau khi thanh toán")]
		[DisplayName("Tự dộng in sau khi thanh toán")]
		public bool TudonginhoadonSaukhiThanhtoan { get; set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0001EDE0 File Offset: 0x0001CFE0
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x0001EDF7 File Offset: 0x0001CFF7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("0=Không in;1=Chỉ in hóa đơn;2=Chỉ in biên lai;3=In cả 2")]
		[DisplayName("Khi thanh toán thì in ngay")]
		public int Kieuinhoadon { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0001EE00 File Offset: 0x0001D000
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x0001EE17 File Offset: 0x0001D017
		[Category("Cấu hình tính năng in hóa đơn")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("giá trị=mau1 hoặc mau2")]
		[DisplayName("Mẫu hóa đơn")]
		public string mauinhoadon { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001EE20 File Offset: 0x0001D020
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x0001EE37 File Offset: 0x0001D037
		[Category("Cấu hình tính năng in hóa đơn")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tiêu đề biên lai BHYT")]
		[DisplayName("Tiêu đề biên lai BHYT")]
		public string TieudeBienlaiBHYT { get; set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0001EE40 File Offset: 0x0001D040
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x0001EE57 File Offset: 0x0001D057
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("Tiêu đề hóa đơn")]
		[DisplayName("Tiêu đề hóa đơn")]
		public string Tieudehoadon { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0001EE60 File Offset: 0x0001D060
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x0001EE77 File Offset: 0x0001D077
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("Tiêu đề phôi BHYT")]
		[DisplayName("Tiêu đề phôi BHYT")]
		public string TieudephoiBHYT { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x0001EE80 File Offset: 0x0001D080
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x0001EE97 File Offset: 0x0001D097
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("Tiêu đề biên lai dịch vụ")]
		[DisplayName("Tiêu đề biên lai dịch vụ")]
		public string TieudeBienlaiDV { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001EEA0 File Offset: 0x0001D0A0
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001EEB7 File Offset: 0x0001D0B7
		[DisplayName("Mẫu biên lai")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("giá trị=mau1 hoặc mau2")]
		public string mauinbienlai { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0001EED7 File Offset: 0x0001D0D7
		[DisplayName("In CLS sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In CLS sau khi lưu")]
		public bool InCLSsaukhiluu { get; set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0001EEE0 File Offset: 0x0001D0E0
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0001EEF7 File Offset: 0x0001D0F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("In đơn thuốc sau khi lưu")]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In đơn thuốc sau khi lưu")]
		public bool InDonthuocsaukhiluu { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0001EF00 File Offset: 0x0001D100
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0001EF17 File Offset: 0x0001D117
		[Browsable(true)]
		[DisplayName("In hóa đơn sau khi thanh toán ở chức năng Tiếp đón")]
		[ReadOnly(false)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In hóa đơn sau khi thanh toán")]
		public bool InHoadonSaukhithanhtoan_KCB { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001EF20 File Offset: 0x0001D120
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001EF37 File Offset: 0x0001D137
		[Category("Cấu hình xác nhận công việc")]
		[DisplayName("In phiếu KCB ngay sau khi lưu Bệnh nhân")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("In phiếu khám ngay sau khi lưu Bệnh nhân")]
		public bool InPhieuKCBsaukhiluu { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0001EF40 File Offset: 0x0001D140
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0001EF57 File Offset: 0x0001D157
		[DisplayName("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		public Papersize CoGiayInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001EF60 File Offset: 0x0001D160
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0001EF77 File Offset: 0x0001D177
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in biên lai")]
		[DisplayName("Cỡ giấy in biên lai")]
		public Papersize CoGiayInBienlai { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0001EF80 File Offset: 0x0001D180
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x0001EF97 File Offset: 0x0001D197
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cỡ giấy in đơn thuốc")]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in đơn thuốc")]
		public Papersize CoGiayInDonthuoc { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0001EFA0 File Offset: 0x0001D1A0
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x0001EFB7 File Offset: 0x0001D1B7
		[Browsable(true)]
		[DisplayName("Cỡ giấy in cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in cận lâm sàng")]
		public Papersize CoGiayInCLS { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001EFC0 File Offset: 0x0001D1C0
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0001EFD7 File Offset: 0x0001D1D7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in phiếu KCB")]
		[DisplayName("Cỡ giấy in phiếu KCB")]
		public Papersize CoGiayInPhieuKCB { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0001EFE0 File Offset: 0x0001D1E0
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0001EFF7 File Offset: 0x0001D1F7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in nhiệt cho phần phiếu khám hoặc phiếu hóa sinh")]
		[DisplayName("Tên máy in phiếu KCB")]
		public string TenMayInPhieuKCB { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001F000 File Offset: 0x0001D200
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0001F017 File Offset: 0x0001D217
		[DisplayName("Tên máy in hóa đơn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in hóa đơn")]
		public string TenMayInHoadon { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001F020 File Offset: 0x0001D220
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001F037 File Offset: 0x0001D237
		[DisplayName("Tên máy in khác")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in phôi BHYT, biên lai, hóa đơn, đơn thuốc, CLS...")]
		public string TenMayInBienlai { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001F040 File Offset: 0x0001D240
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0001F057 File Offset: 0x0001D257
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tên máy in cuối cùng")]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in cuối cùng được sử dụng bởi người dùng máy tính này")]
		public string Tenmayincuoicung { get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001F060 File Offset: 0x0001D260
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0001F077 File Offset: 0x0001D277
		[Browsable(true)]
		[DisplayName("Kiểu in")]
		[ReadOnly(false)]
		[Category("Cấu hình in nhiệt")]
		[Description("In nhiệt hoặc in laser")]
		public KieuIn KieuInPhieuKCB { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001F080 File Offset: 0x0001D280
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x0001F097 File Offset: 0x0001D297
		[Browsable(true)]
		[DisplayName("Xem trước khi in tóm tắt điều trị ngoại trú")]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in tóm tắt điều trị ngoại trú")]
		public bool PreviewInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001F0A0 File Offset: 0x0001D2A0
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x0001F0B7 File Offset: 0x0001D2B7
		[DisplayName("Xem trước khi in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in phôi BHYT")]
		public bool PreviewInPhoiBHYT { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001F0C0 File Offset: 0x0001D2C0
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001F0D7 File Offset: 0x0001D2D7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in hóa đơn")]
		[DisplayName("Xem trước khi in hóa đơn")]
		public bool PreviewInHoadon { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001F0E0 File Offset: 0x0001D2E0
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001F0F7 File Offset: 0x0001D2F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Xem trước khi in biên lai")]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in biên lai")]
		public bool PreviewInBienlai { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001F100 File Offset: 0x0001D300
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001F117 File Offset: 0x0001D317
		[Browsable(true)]
		[DisplayName("Xem trước khi in đơn thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in đơn thuốc")]
		public bool PreviewInDonthuoc { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0001F120 File Offset: 0x0001D320
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001F137 File Offset: 0x0001D337
		[Category("Cấu hình xem trước khi in")]
		[DisplayName("Xem trước khi in CLS")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Xem trước khi in CLS")]
		public bool PreviewInCLS { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001F140 File Offset: 0x0001D340
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001F157 File Offset: 0x0001D357
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Xem trước khi in phiếu tiếp đón KCB")]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in phiếu tiếp đón KCB")]
		public bool PreviewPhieuKCB { get; set; }
	}
}
