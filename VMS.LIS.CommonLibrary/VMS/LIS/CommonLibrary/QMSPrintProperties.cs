using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000073 RID: 115
	public class QMSPrintProperties
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x00022080 File Offset: 0x00020280
		public QMSPrintProperties()
		{
			this.TenBenhVien = "BỆNH VIỆN NỘI TIẾT TRUNG ƯƠNG";
			this.TuDongLayThongTin = false;
			this.ThoiGianTuDongLay = 500;
			this.MaQuay = "QUAYSO_1";
			this.TenQuay = "Quầy thu ngân số 1";
			this.FontSize = 400;
			this.PrinterName = Utility.GetDefaultPrinter();
			this.PrintStatus = true;
			this.MaKhoaThuchien = "KKB";
			this.Chopheplaysouutien = false;
			this.Chilaysouutien = false;
			this.MaKhoaThuchien = "KKB";
			this.MaDoituongKCB = "ALL";
			this.MaKhoaYeuCau = "KYC";
			this.TenKhoaKhamBenh = "KHOA KHÁM CHỮA BỆNH (TẦNG 1)";
			this.TenKhoaYeuCau = "KHOA KHÁM YÊU CẦU (TẦNG 2 PHÒNG A-205)";
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00022148 File Offset: 0x00020348
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0002215F File Offset: 0x0002035F
		[Category("Tên Bệnh Viện")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00022168 File Offset: 0x00020368
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0002217F File Offset: 0x0002037F
		[Category("Cấu hình quầy hiển thị")]
		[Description("Mã quầy thu ngân cần hiển thị số")]
		[DisplayName("Mã quầy thu ngân cần  ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string MaQuay { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00022188 File Offset: 0x00020388
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0002219F File Offset: 0x0002039F
		[Description("Tên quầy thu ngân cần hiển thị số")]
		[DisplayName("Tên quầy thu ngân cần  ")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Browsable(true)]
		public string TenQuay { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x000221A8 File Offset: 0x000203A8
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x000221BF File Offset: 0x000203BF
		[Browsable(true)]
		[DisplayName("Mã khoa thực hiện")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Hiển thị khoa khám bệnh hoặc khoa yêu cầu")]
		public string MaKhoaThuchien { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x000221C8 File Offset: 0x000203C8
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x000221DF File Offset: 0x000203DF
		[Browsable(true)]
		[Description("Cỡ chữ của hệ thống")]
		[DisplayName("Font size ")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		public int FontSize { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x000221E8 File Offset: 0x000203E8
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x000221FF File Offset: 0x000203FF
		[Description("Cấu hình cho phép lấy thông tin dữ liệu trên lưới")]
		[DisplayName("Tự động lấy thông tin lên danh sách ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tự động lấy thông tin ")]
		public bool TuDongLayThongTin { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00022208 File Offset: 0x00020408
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0002221F File Offset: 0x0002041F
		[Category("Cấu hình tự động lấy thông tin ")]
		[Browsable(true)]
		[DisplayName("Thời gian lấy dữ liệu ")]
		[ReadOnly(false)]
		[Description("Thời gian tự động lấy thông tin")]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00022228 File Offset: 0x00020428
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0002223F File Offset: 0x0002043F
		[DisplayName("Chỉ hiển thị số ưu tiên")]
		[Description("Chỉ hiển thị số ưu tiên")]
		[Category("Cấu hình số khám ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Chilaysouutien { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00022248 File Offset: 0x00020448
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0002225F File Offset: 0x0002045F
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép lấy số ưu tiên")]
		[Category("Cấu hình số khám ưu tiên")]
		[DisplayName("Cho phép lấy số ưu tiên")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00022268 File Offset: 0x00020468
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0002227F File Offset: 0x0002047F
		[Category("Cấu hình mã đối tượng KCB.")]
		[Description("Mã đối tượng KCB")]
		[Browsable(true)]
		[DisplayName("Đối tượng KCB")]
		[ReadOnly(false)]
		public string MaDoituongKCB { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00022288 File Offset: 0x00020488
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0002229F File Offset: 0x0002049F
		[DisplayName("Tên máy in nhiệt cần in  ")]
		[ReadOnly(false)]
		[Category("Cấu hình in máy in nhiệt ")]
		[Description("Lấy thông tin máy in nhiệt")]
		[Browsable(true)]
		public string PrinterName { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000222A8 File Offset: 0x000204A8
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x000222BF File Offset: 0x000204BF
		[Category("Cấu hình in máy in nhiệt ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Lấy thông tin máy in nhiệt")]
		[DisplayName("Tên máy in nhiệt cần in  ")]
		public bool PrintStatus { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000222C8 File Offset: 0x000204C8
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x000222DF File Offset: 0x000204DF
		[Description("Mã khoa KCB")]
		[ReadOnly(false)]
		[DisplayName("Mã khoa lấy số khoa KCB")]
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		public string MaKhoaKhamBenh { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x000222E8 File Offset: 0x000204E8
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x000222FF File Offset: 0x000204FF
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Mã khoa KCB yêu cầu")]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Mã khoa KCB yêu cầu")]
		public string MaKhoaYeuCau { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00022308 File Offset: 0x00020508
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0002231F File Offset: 0x0002051F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB")]
		[Description("Tên khoa KCB")]
		public string TenKhoaKhamBenh { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00022328 File Offset: 0x00020528
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0002233F File Offset: 0x0002053F
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[Description("Tên khoa KCB theo yêu cầu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Tên khoa KCB theo yêu cầu")]
		public string TenKhoaYeuCau { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00022348 File Offset: 0x00020548
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0002235F File Offset: 0x0002055F
		[Browsable(true)]
		[XmlIgnore]
		[Category("Cấu hình màu sắc")]
		[ReadOnly(false)]
		[Description("Màu nền số khám thường")]
		[DisplayName("Màu nền thường")]
		public Color MauB1 { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00022368 File Offset: 0x00020568
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00022388 File Offset: 0x00020588
		[XmlElement("MauB1")]
		[Browsable(false)]
		public string _MauB1
		{
			get
			{
				return this.MauB1.Name;
			}
			set
			{
				this.MauB1 = Color.FromName(value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00022398 File Offset: 0x00020598
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x000223AF File Offset: 0x000205AF
		[ReadOnly(false)]
		[XmlIgnore]
		[DisplayName("Màu chữ thường")]
		[Category("Cấu hình màu sắc")]
		[Browsable(true)]
		[Description("Màu chữ số khám thường")]
		public Color MauF1 { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x000223B8 File Offset: 0x000205B8
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x000223D8 File Offset: 0x000205D8
		[XmlElement("MauF1")]
		[Browsable(false)]
		public string _MauF1
		{
			get
			{
				return this.MauF1.Name;
			}
			set
			{
				this.MauF1 = Color.FromName(value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000223E8 File Offset: 0x000205E8
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x000223FF File Offset: 0x000205FF
		[Browsable(true)]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu nền khám yêu cầu")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Description("Màu nền số khám yêu cầu")]
		public Color MauB2 { get; set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00022408 File Offset: 0x00020608
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00022428 File Offset: 0x00020628
		[XmlElement("MauB2")]
		[Browsable(false)]
		public string _MauB2
		{
			get
			{
				return this.MauB2.Name;
			}
			set
			{
				this.MauB2 = Color.FromName(value);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00022438 File Offset: 0x00020638
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0002244F File Offset: 0x0002064F
		[Category("Cấu hình màu sắc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Màu chữ khám yêu cầu")]
		[Description("Màu chữ số khám yêu cầu")]
		[XmlIgnore]
		public Color MauF2 { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00022458 File Offset: 0x00020658
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00022478 File Offset: 0x00020678
		[XmlElement("MauF2")]
		[Browsable(false)]
		public string _MauF2
		{
			get
			{
				return this.MauF2.Name;
			}
			set
			{
				this.MauF2 = Color.FromName(value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00022488 File Offset: 0x00020688
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0002249F File Offset: 0x0002069F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Màu nền ưu tiên")]
		[XmlIgnore]
		[Description("Màu nền số khám ưu tiên")]
		[Category("Cấu hình màu sắc")]
		public Color MauB3 { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x000224A8 File Offset: 0x000206A8
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x000224C8 File Offset: 0x000206C8
		[XmlElement("MauB3")]
		[Browsable(false)]
		public string _MauB3
		{
			get
			{
				return this.MauB3.Name;
			}
			set
			{
				this.MauB3 = Color.FromName(value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000224D8 File Offset: 0x000206D8
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x000224EF File Offset: 0x000206EF
		[DisplayName("Màu chữ ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[Description("Màu chữ số khám ưu tiên")]
		[XmlIgnore]
		public Color MauF3 { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x000224F8 File Offset: 0x000206F8
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00022518 File Offset: 0x00020718
		[Browsable(false)]
		[XmlElement("MauF3")]
		public string _MauF3
		{
			get
			{
				return this.MauF3.Name;
			}
			set
			{
				this.MauF3 = Color.FromName(value);
			}
		}
	}
}
