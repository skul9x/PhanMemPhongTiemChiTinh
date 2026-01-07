using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000015 RID: 21
	public class QMSPrintProperties
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00004F38 File Offset: 0x00003138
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00005000 File Offset: 0x00003200
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00005017 File Offset: 0x00003217
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[Browsable(true)]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		[ReadOnly(false)]
		[Category("Tên Bệnh Viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00005020 File Offset: 0x00003220
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00005037 File Offset: 0x00003237
		[DisplayName("Mã quầy thu ngân cần  ")]
		[Category("Cấu hình quầy hiển thị")]
		[Browsable(true)]
		[Description("Mã quầy thu ngân cần hiển thị số")]
		[ReadOnly(false)]
		public string MaQuay { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00005040 File Offset: 0x00003240
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00005057 File Offset: 0x00003257
		[ReadOnly(false)]
		[DisplayName("Tên quầy thu ngân cần  ")]
		[Browsable(true)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Tên quầy thu ngân cần hiển thị số")]
		public string TenQuay { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00005060 File Offset: 0x00003260
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00005077 File Offset: 0x00003277
		[Category("Cấu hình quầy hiển thị")]
		[Description("Hiển thị khoa khám bệnh hoặc khoa yêu cầu")]
		[ReadOnly(false)]
		[DisplayName("Mã khoa thực hiện")]
		[Browsable(true)]
		public string MaKhoaThuchien { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005080 File Offset: 0x00003280
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00005097 File Offset: 0x00003297
		[Category("Cấu hình quầy hiển thị")]
		[Description("Cỡ chữ của hệ thống")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Font size ")]
		public int FontSize { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000050A0 File Offset: 0x000032A0
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000050B7 File Offset: 0x000032B7
		[DisplayName("Tự động lấy thông tin lên danh sách ")]
		[Category("Cấu hình tự động lấy thông tin ")]
		[ReadOnly(false)]
		[Description("Cấu hình cho phép lấy thông tin dữ liệu trên lưới")]
		[Browsable(true)]
		public bool TuDongLayThongTin { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000050C0 File Offset: 0x000032C0
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000050D7 File Offset: 0x000032D7
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Thời gian lấy dữ liệu ")]
		[Category("Cấu hình tự động lấy thông tin ")]
		[Description("Thời gian tự động lấy thông tin")]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000050E0 File Offset: 0x000032E0
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000050F7 File Offset: 0x000032F7
		[Browsable(true)]
		[Description("Chỉ hiển thị số ưu tiên")]
		[DisplayName("Chỉ hiển thị số ưu tiên")]
		[ReadOnly(false)]
		[Category("Cấu hình số khám ưu tiên")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00005100 File Offset: 0x00003300
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00005117 File Offset: 0x00003317
		[Browsable(true)]
		[DisplayName("Cho phép lấy số ưu tiên")]
		[Category("Cấu hình số khám ưu tiên")]
		[Description("Cho phép lấy số ưu tiên")]
		[ReadOnly(false)]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00005120 File Offset: 0x00003320
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00005137 File Offset: 0x00003337
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Đối tượng KCB")]
		[Description("Mã đối tượng KCB")]
		[Category("Cấu hình mã đối tượng KCB.")]
		public string MaDoituongKCB { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00005140 File Offset: 0x00003340
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00005157 File Offset: 0x00003357
		[Description("Lấy thông tin máy in nhiệt")]
		[Browsable(true)]
		[Category("Cấu hình in máy in nhiệt ")]
		[DisplayName("Tên máy in nhiệt cần in  ")]
		[ReadOnly(false)]
		public string PrinterName { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00005160 File Offset: 0x00003360
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00005177 File Offset: 0x00003377
		[Category("Cấu hình in máy in nhiệt ")]
		[ReadOnly(false)]
		[DisplayName("Tên máy in nhiệt cần in  ")]
		[Browsable(true)]
		[Description("Lấy thông tin máy in nhiệt")]
		public bool PrintStatus { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00005180 File Offset: 0x00003380
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00005197 File Offset: 0x00003397
		[DisplayName("Mã khoa lấy số khoa KCB")]
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[Description("Mã khoa KCB")]
		[ReadOnly(false)]
		public string MaKhoaKhamBenh { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000051A0 File Offset: 0x000033A0
		// (set) Token: 0x060001AE RID: 430 RVA: 0x000051B7 File Offset: 0x000033B7
		[Browsable(true)]
		[Description("Mã khoa KCB yêu cầu")]
		[ReadOnly(false)]
		[DisplayName("Mã khoa KCB yêu cầu")]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		public string MaKhoaYeuCau { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000051C0 File Offset: 0x000033C0
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x000051D7 File Offset: 0x000033D7
		[Browsable(true)]
		[DisplayName("Tên khoa KCB")]
		[Description("Tên khoa KCB")]
		[ReadOnly(false)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		public string TenKhoaKhamBenh { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000051E0 File Offset: 0x000033E0
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x000051F7 File Offset: 0x000033F7
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Tên khoa KCB theo yêu cầu")]
		[Description("Tên khoa KCB theo yêu cầu")]
		public string TenKhoaYeuCau { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00005217 File Offset: 0x00003417
		[DisplayName("Màu nền thường")]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[Description("Màu nền số khám thường")]
		[XmlIgnore]
		[Browsable(true)]
		public Color MauB1 { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00005220 File Offset: 0x00003420
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00005240 File Offset: 0x00003440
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00005267 File Offset: 0x00003467
		[DisplayName("Màu chữ thường")]
		[Category("Cấu hình màu sắc")]
		[ReadOnly(false)]
		[Description("Màu chữ số khám thường")]
		[XmlIgnore]
		[Browsable(true)]
		public Color MauF1 { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00005270 File Offset: 0x00003470
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00005290 File Offset: 0x00003490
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

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001BB RID: 443 RVA: 0x000052A0 File Offset: 0x000034A0
		// (set) Token: 0x060001BC RID: 444 RVA: 0x000052B7 File Offset: 0x000034B7
		[DisplayName("Màu nền khám yêu cầu")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[Description("Màu nền số khám yêu cầu")]
		public Color MauB2 { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001BD RID: 445 RVA: 0x000052C0 File Offset: 0x000034C0
		// (set) Token: 0x060001BE RID: 446 RVA: 0x000052E0 File Offset: 0x000034E0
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001BF RID: 447 RVA: 0x000052F0 File Offset: 0x000034F0
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00005307 File Offset: 0x00003507
		[Browsable(true)]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu chữ khám yêu cầu")]
		[XmlIgnore]
		[Description("Màu chữ số khám yêu cầu")]
		[ReadOnly(false)]
		public Color MauF2 { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00005310 File Offset: 0x00003510
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00005330 File Offset: 0x00003530
		[Browsable(false)]
		[XmlElement("MauF2")]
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00005340 File Offset: 0x00003540
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00005357 File Offset: 0x00003557
		[DisplayName("Màu nền ưu tiên")]
		[ReadOnly(false)]
		[Description("Màu nền số khám ưu tiên")]
		[XmlIgnore]
		[Category("Cấu hình màu sắc")]
		[Browsable(true)]
		public Color MauB3 { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00005360 File Offset: 0x00003560
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00005380 File Offset: 0x00003580
		[Browsable(false)]
		[XmlElement("MauB3")]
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00005390 File Offset: 0x00003590
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x000053A7 File Offset: 0x000035A7
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu chữ ưu tiên")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Màu chữ số khám ưu tiên")]
		public Color MauF3 { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x000053B0 File Offset: 0x000035B0
		// (set) Token: 0x060001CA RID: 458 RVA: 0x000053D0 File Offset: 0x000035D0
		[XmlElement("MauF3")]
		[Browsable(false)]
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
