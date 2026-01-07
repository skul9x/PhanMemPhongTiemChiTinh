using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200007B RID: 123
	public class QMSPrintProperties
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0001DB14 File Offset: 0x0001BD14
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0001DB2B File Offset: 0x0001BD2B
		[Category("Tên Bệnh Viện")]
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TenBenhVien { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001DB34 File Offset: 0x0001BD34
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x0001DB4B File Offset: 0x0001BD4B
		[Description("Mã quầy thu ngân cần hiển thị số")]
		[DisplayName("Mã quầy thu ngân cần  ")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Browsable(true)]
		public string MaQuay { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0001DB54 File Offset: 0x0001BD54
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0001DB6B File Offset: 0x0001BD6B
		[Category("Cấu hình quầy hiển thị")]
		[Description("Tên quầy thu ngân cần hiển thị số")]
		[DisplayName("Tên quầy thu ngân cần  ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TenQuay { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0001DB74 File Offset: 0x0001BD74
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0001DB8B File Offset: 0x0001BD8B
		[Browsable(true)]
		[DisplayName("Mã khoa thực hiện")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Hiển thị khoa khám bệnh hoặc khoa yêu cầu")]
		public string MaKhoaThuchien { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001DB94 File Offset: 0x0001BD94
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0001DBAB File Offset: 0x0001BDAB
		[DisplayName("Font size ")]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Cỡ chữ của hệ thống")]
		[Browsable(true)]
		[ReadOnly(false)]
		public int FontSize { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001DBB4 File Offset: 0x0001BDB4
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0001DBCB File Offset: 0x0001BDCB
		[Category("Cấu hình tự động lấy thông tin ")]
		[Description("Cấu hình cho phép lấy thông tin dữ liệu trên lưới")]
		[DisplayName("Tự động lấy thông tin lên danh sách ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool TuDongLayThongTin { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0001DBD4 File Offset: 0x0001BDD4
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x0001DBEB File Offset: 0x0001BDEB
		[Category("Cấu hình tự động lấy thông tin ")]
		[DisplayName("Thời gian lấy dữ liệu ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Thời gian tự động lấy thông tin")]
		public int ThoiGianTuDongLay { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0001DBF4 File Offset: 0x0001BDF4
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0001DC0B File Offset: 0x0001BE0B
		[DisplayName("Chỉ hiển thị số ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình số khám ưu tiên")]
		[Description("Chỉ hiển thị số ưu tiên")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0001DC14 File Offset: 0x0001BE14
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x0001DC2B File Offset: 0x0001BE2B
		[Browsable(true)]
		[Description("Cho phép lấy số ưu tiên")]
		[DisplayName("Cho phép lấy số ưu tiên")]
		[ReadOnly(false)]
		[Category("Cấu hình số khám ưu tiên")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0001DC34 File Offset: 0x0001BE34
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0001DC4B File Offset: 0x0001BE4B
		[Category("Cấu hình mã đối tượng KCB.")]
		[Description("Mã đối tượng KCB")]
		[DisplayName("Đối tượng KCB")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string MaDoituongKCB { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0001DC54 File Offset: 0x0001BE54
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0001DC6B File Offset: 0x0001BE6B
		[DisplayName("Tên máy in nhiệt cần in  ")]
		[ReadOnly(false)]
		[Category("Cấu hình in máy in nhiệt ")]
		[Description("Lấy thông tin máy in nhiệt")]
		[Browsable(true)]
		public string PrinterName { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0001DC74 File Offset: 0x0001BE74
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0001DC8B File Offset: 0x0001BE8B
		[Category("Cấu hình in máy in nhiệt ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Lấy thông tin máy in nhiệt")]
		[DisplayName("Tên máy in nhiệt cần in  ")]
		public bool PrintStatus { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0001DC94 File Offset: 0x0001BE94
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0001DCAB File Offset: 0x0001BEAB
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[Description("Mã khoa KCB")]
		[DisplayName("Mã khoa lấy số khoa KCB")]
		[ReadOnly(false)]
		public string MaKhoaKhamBenh { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0001DCB4 File Offset: 0x0001BEB4
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0001DCCB File Offset: 0x0001BECB
		[ReadOnly(false)]
		[Description("Mã khoa KCB yêu cầu")]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Mã khoa KCB yêu cầu")]
		[Browsable(true)]
		public string MaKhoaYeuCau { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0001DCEB File Offset: 0x0001BEEB
		[ReadOnly(false)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB")]
		[Description("Tên khoa KCB")]
		[Browsable(true)]
		public string TenKhoaKhamBenh { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0001DCF4 File Offset: 0x0001BEF4
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0001DD0B File Offset: 0x0001BF0B
		[ReadOnly(false)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB theo yêu cầu")]
		[Description("Tên khoa KCB theo yêu cầu")]
		[Browsable(true)]
		public string TenKhoaYeuCau { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001DD14 File Offset: 0x0001BF14
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0001DD2B File Offset: 0x0001BF2B
		[XmlIgnore]
		[DisplayName("Màu nền thường")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[Description("Màu nền số khám thường")]
		public Color MauB1 { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001DD34 File Offset: 0x0001BF34
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0001DD54 File Offset: 0x0001BF54
		[Browsable(false)]
		[XmlElement("MauB1")]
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0001DD64 File Offset: 0x0001BF64
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0001DD7B File Offset: 0x0001BF7B
		[XmlIgnore]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu chữ thường")]
		[ReadOnly(false)]
		[Description("Màu chữ số khám thường")]
		[Browsable(true)]
		public Color MauF1 { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0001DD84 File Offset: 0x0001BF84
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0001DDB4 File Offset: 0x0001BFB4
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0001DDCB File Offset: 0x0001BFCB
		[Description("Màu nền số khám yêu cầu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[XmlIgnore]
		[DisplayName("Màu nền khám yêu cầu")]
		public Color MauB2 { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001DDD4 File Offset: 0x0001BFD4
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0001DDF4 File Offset: 0x0001BFF4
		[Browsable(false)]
		[XmlElement("MauB2")]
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0001DE04 File Offset: 0x0001C004
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x0001DE1B File Offset: 0x0001C01B
		[Description("Màu chữ số khám yêu cầu")]
		[DisplayName("Màu chữ khám yêu cầu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[XmlIgnore]
		public Color MauF2 { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001DE24 File Offset: 0x0001C024
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0001DE44 File Offset: 0x0001C044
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0001DE54 File Offset: 0x0001C054
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0001DE6B File Offset: 0x0001C06B
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(true)]
		[Description("Màu nền số khám ưu tiên")]
		[DisplayName("Màu nền ưu tiên")]
		[Category("Cấu hình màu sắc")]
		public Color MauB3 { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001DE74 File Offset: 0x0001C074
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001DE94 File Offset: 0x0001C094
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001DEBB File Offset: 0x0001C0BB
		[Description("Màu chữ số khám ưu tiên")]
		[DisplayName("Màu chữ ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[XmlIgnore]
		public Color MauF3 { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001DEC4 File Offset: 0x0001C0C4
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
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

		// Token: 0x0600043B RID: 1083 RVA: 0x0001DEF4 File Offset: 0x0001C0F4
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
	}
}
