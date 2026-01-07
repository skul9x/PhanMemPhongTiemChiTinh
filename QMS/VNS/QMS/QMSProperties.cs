using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using VNS.Libs;

namespace VNS.QMS
{
	// Token: 0x02000011 RID: 17
	public class QMSProperties
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000AC78 File Offset: 0x00008E78
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000AC8F File Offset: 0x00008E8F
		[Category("Kích thước")]
		[Description("Kích thước QMS buồng khám")]
		[DisplayName("Kích thước QMS buồng khám")]
		[ReadOnly(false)]
		[Browsable(true)]
		public Size mySize { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000AC98 File Offset: 0x00008E98
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x0000ACAF File Offset: 0x00008EAF
		[DisplayName("Độ cao phần hiển thị số")]
		[Description("Độ cao phần hiển thị số")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Kích thước")]
		public int NumberHeigh { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x0000ACB8 File Offset: 0x00008EB8
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000ACCF File Offset: 0x00008ECF
		[Browsable(true)]
		[Description("Độ cao nút lấy số")]
		[Category("Kích thước")]
		[DisplayName("Độ cao nút lấy số")]
		[ReadOnly(false)]
		public int ButtonHeigh { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000ACD8 File Offset: 0x00008ED8
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000ACEF File Offset: 0x00008EEF
		[ReadOnly(false)]
		[XmlIgnore]
		[Category("Kích thước")]
		[Browsable(true)]
		[DisplayName("MenuFont")]
		[Description("Cỡ chữ số QMS")]
		public Font NumberF { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000ACF8 File Offset: 0x00008EF8
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000AD15 File Offset: 0x00008F15
		[Browsable(false)]
		[XmlElement("NumberFName")]
		public string NumberFName
		{
			get
			{
				return this.NumberF.Name;
			}
			set
			{
				this.NumberF = new Font(value, this.NumberFsize, this.NumberFstyle);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000AD34 File Offset: 0x00008F34
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000AD51 File Offset: 0x00008F51
		[XmlElement("NumberFsize")]
		[Browsable(false)]
		public float NumberFsize
		{
			get
			{
				return this.NumberF.Size;
			}
			set
			{
				this.NumberF = new Font(this.NumberFName, value, this.NumberFstyle);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000AD70 File Offset: 0x00008F70
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000AD8D File Offset: 0x00008F8D
		[Browsable(false)]
		[XmlElement("NumberFstyle")]
		public FontStyle NumberFstyle
		{
			get
			{
				return this.NumberF.Style;
			}
			set
			{
				this.NumberF = new Font(this.NumberFName, this.NumberFsize, value);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000ADAC File Offset: 0x00008FAC
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000ADC3 File Offset: 0x00008FC3
		[Description("Cỡ chữ nút lấy số")]
		[Browsable(true)]
		[XmlIgnore]
		[DisplayName("MenuFont")]
		[ReadOnly(false)]
		[Category("Kích thước")]
		public Font ButtonF { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x0000ADCC File Offset: 0x00008FCC
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000ADE9 File Offset: 0x00008FE9
		[Browsable(false)]
		[XmlElement("ButtonFName")]
		public string ButtonFName
		{
			get
			{
				return this.ButtonF.Name;
			}
			set
			{
				this.ButtonF = new Font(value, this.ButtonFsize, this.ButtonFstyle);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000AE08 File Offset: 0x00009008
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000AE25 File Offset: 0x00009025
		[Browsable(false)]
		[XmlElement("ButtonFsize")]
		public float ButtonFsize
		{
			get
			{
				return this.ButtonF.Size;
			}
			set
			{
				this.ButtonF = new Font(this.ButtonFName, value, this.ButtonFstyle);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000AE44 File Offset: 0x00009044
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000AE61 File Offset: 0x00009061
		[XmlElement("ButtonFstyle")]
		[Browsable(false)]
		public FontStyle ButtonFstyle
		{
			get
			{
				return this.ButtonF.Style;
			}
			set
			{
				this.ButtonF = new Font(this.ButtonFName, this.ButtonFsize, value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000AE80 File Offset: 0x00009080
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000AE97 File Offset: 0x00009097
		[Description("Cấu hình hiển thị tên bệnh viện")]
		[DisplayName("Cấu hình hiển thị tên bệnh viện")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Tên Bệnh Viện")]
		public string TenBenhVien { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000AEA0 File Offset: 0x000090A0
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000AEB7 File Offset: 0x000090B7
		[DisplayName("Mã quầy tiếp đón cần  ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Mã quầy tiếp đón cần hiển thị số")]
		public string MaQuay { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000AEC0 File Offset: 0x000090C0
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000AED7 File Offset: 0x000090D7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Tên quầy tiếp đón cần hiển thị số")]
		[DisplayName("Tên quầy tiếp đón cần  ")]
		public string TenQuay { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000AEE0 File Offset: 0x000090E0
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000AEF7 File Offset: 0x000090F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Mã khoa thực hiện")]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Hiển thị khoa khám bệnh hoặc khoa yêu cầu")]
		public string MaKhoaThuchien { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000AF00 File Offset: 0x00009100
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000AF17 File Offset: 0x00009117
		[Browsable(true)]
		[DisplayName("Font size ")]
		[ReadOnly(false)]
		[Category("Cấu hình quầy hiển thị")]
		[Description("Cỡ chữ của hệ thống")]
		public int FontSize { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000AF20 File Offset: 0x00009120
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000AF37 File Offset: 0x00009137
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình in máy in nhiệt ")]
		[Description("Lấy thông tin máy in nhiệt")]
		[DisplayName("Tên máy in nhiệt cần in  ")]
		public string PrinterName { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000AF40 File Offset: 0x00009140
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000AF57 File Offset: 0x00009157
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in máy in nhiệt ")]
		[Description("Trạng thái in")]
		[DisplayName("Trạng thái in")]
		public bool PrintStatus { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000AF60 File Offset: 0x00009160
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000AF77 File Offset: 0x00009177
		[Description("Mã khoa KCB")]
		[ReadOnly(false)]
		[DisplayName("Mã khoa lấy số khoa KCB")]
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		public string MaKhoaKhamBenh { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000AF80 File Offset: 0x00009180
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000AF97 File Offset: 0x00009197
		[DisplayName("Chỉ hiển thị số ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình số khám ưu tiên")]
		[Description("Chỉ hiển thị số ưu tiên")]
		public bool Chilaysouutien { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000AFA0 File Offset: 0x000091A0
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000AFB7 File Offset: 0x000091B7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cho phép lấy số ưu tiên")]
		[Category("Cấu hình số khám ưu tiên")]
		[Description("Cho phép lấy số ưu tiên")]
		public bool Chopheplaysouutien { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000AFC0 File Offset: 0x000091C0
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000AFD7 File Offset: 0x000091D7
		[ReadOnly(false)]
		[Description("Mã đối tượng KCB")]
		[DisplayName("Đối tượng KCB")]
		[Browsable(true)]
		[Category("Cấu hình mã đối tượng KCB.")]
		public string MaDoituongKCB { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000AFE0 File Offset: 0x000091E0
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000AFF7 File Offset: 0x000091F7
		[Description("Mã khoa KCB yêu cầu")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Mã khoa KCB yêu cầu")]
		public string MaKhoaYeuCau { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000B000 File Offset: 0x00009200
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000B017 File Offset: 0x00009217
		[ReadOnly(false)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB")]
		[Description("Tên khoa KCB")]
		[Browsable(true)]
		public string TenKhoaKhamBenh { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000B020 File Offset: 0x00009220
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x0000B037 File Offset: 0x00009237
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB")]
		[Description("Tên khoa KCB")]
		[ReadOnly(false)]
		public string TenKhoaKhamBenhKhac { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000B040 File Offset: 0x00009240
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x0000B057 File Offset: 0x00009257
		[Browsable(true)]
		[Category("Cấu hình phát số chờ tiếp đón KCB ")]
		[DisplayName("Tên khoa KCB theo yêu cầu")]
		[Description("Tên khoa KCB theo yêu cầu")]
		[ReadOnly(false)]
		public string TenKhoaYeuCau { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000B060 File Offset: 0x00009260
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x0000B077 File Offset: 0x00009277
		[XmlIgnore]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu nền thường")]
		[ReadOnly(false)]
		[Browsable(false)]
		[Description("Màu nền số khám thường")]
		public Color MauB1 { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000B080 File Offset: 0x00009280
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000B0A0 File Offset: 0x000092A0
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000B0B0 File Offset: 0x000092B0
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000B0C7 File Offset: 0x000092C7
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu chữ thường")]
		[XmlIgnore]
		[Browsable(false)]
		[ReadOnly(false)]
		[Description("Màu chữ số khám thường")]
		public Color MauF1 { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000B0D0 File Offset: 0x000092D0
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000B0F0 File Offset: 0x000092F0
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000B100 File Offset: 0x00009300
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000B117 File Offset: 0x00009317
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(false)]
		[Description("Màu nền số khám yêu cầu/BHYT")]
		[DisplayName("Màu nền khám yêu cầu/BHYT")]
		[Category("Cấu hình màu sắc")]
		public Color MauB2 { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000B120 File Offset: 0x00009320
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000B140 File Offset: 0x00009340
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000B150 File Offset: 0x00009350
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000B167 File Offset: 0x00009367
		[Browsable(false)]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu chữ khám yêu cầu/BHYT")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Description("Màu chữ số khám yêu cầu/BHYT")]
		public Color MauF2 { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000B170 File Offset: 0x00009370
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000B190 File Offset: 0x00009390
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000B1A0 File Offset: 0x000093A0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000B1B7 File Offset: 0x000093B7
		[Browsable(false)]
		[DisplayName("Màu nền ưu tiên")]
		[Description("Màu nền số khám ưu tiên")]
		[XmlIgnore]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		public Color MauB3 { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x0000B1C0 File Offset: 0x000093C0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000B1E0 File Offset: 0x000093E0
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000B1F0 File Offset: 0x000093F0
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000B207 File Offset: 0x00009407
		[XmlIgnore]
		[Browsable(false)]
		[ReadOnly(false)]
		[DisplayName("Màu chữ ưu tiên")]
		[Category("Cấu hình màu sắc")]
		[Description("Màu chữ số khám ưu tiên")]
		public Color MauF3 { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000B210 File Offset: 0x00009410
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000B230 File Offset: 0x00009430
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000B240 File Offset: 0x00009440
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000B257 File Offset: 0x00009457
		[DisplayName("Thời gian nghỉ giữa mỗi lần lấy số")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Thời gian nghỉ")]
		[Description("Thời gian nghỉ giữa mỗi lần lấy số tính bằng mili giây.")]
		public int SleepTime { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000B260 File Offset: 0x00009460
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000B277 File Offset: 0x00009477
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị lấy số dịch vụ")]
		[DisplayName("Tên hiển thị lấy số dịch vụ")]
		public string tensodichvu { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000B280 File Offset: 0x00009480
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000B297 File Offset: 0x00009497
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tên hiển thị lấy số BHYT")]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị lấy số BHYT")]
		public string tensobhyt { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000B2A0 File Offset: 0x000094A0
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000B2B7 File Offset: 0x000094B7
		[Browsable(true)]
		[DisplayName("Tên hiển thị lấy số khác")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị lấy số khác")]
		public string tensokhac { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000B2C0 File Offset: 0x000094C0
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000B2D7 File Offset: 0x000094D7
		[Category("Hiển thị(QMS không chọn buồng)")]
		[DisplayName("Tên hiển thị lấy số khác ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tên hiển thị lấy số khác ưu tiên")]
		public string tensokhacUutien { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000B2E0 File Offset: 0x000094E0
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000B2F7 File Offset: 0x000094F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tên hiển thị lấy số ưu tiên")]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị lấy số ưu tiên")]
		public string tensouutien { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000B300 File Offset: 0x00009500
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000B317 File Offset: 0x00009517
		[Browsable(true)]
		[DisplayName("Tên hiển thị trên phiếu QMS dịch vụ")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị trên phiếu QMS dịch vụ(hoặc số thường)")]
		public string Sodichvu { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000B320 File Offset: 0x00009520
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000B337 File Offset: 0x00009537
		[Browsable(true)]
		[DisplayName("Tên hiển thị trên phiếu QMS BHYT")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị trên phiếu QMS BHYT(hoặc số thường)")]
		public string Sobhyt { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000B340 File Offset: 0x00009540
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000B357 File Offset: 0x00009557
		[Category("Hiển thị(QMS không chọn buồng)")]
		[DisplayName("Tên hiển thị trên phiếu QMS khác(hoặc số tiêm chủng)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tên hiển thị trên phiếu QMS khác(hoặc số tiêm chủng)")]
		public string Sokhac { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000B360 File Offset: 0x00009560
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000B377 File Offset: 0x00009577
		[Browsable(true)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị trên phiếu QMS ưu tiên khác(hoặc số tiêm chủng)")]
		[DisplayName("Tên hiển thị trên phiếu QMS ưu tiên khác(hoặc số tiêm chủng)")]
		[ReadOnly(false)]
		public string SokhacUutien { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000B380 File Offset: 0x00009580
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000B397 File Offset: 0x00009597
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Nơi chờ hiển thị trên phiếu tiếp đón Số khám thường")]
		[Description("Nơi chờ hiển thị trên phiếu tiếp đón Số khám thường")]
		public string QuaySokham { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000B3A0 File Offset: 0x000095A0
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000B3B7 File Offset: 0x000095B7
		[DisplayName("Nơi chờ hiển thị trên phiếu tiếp đón Số khám tiêm chủng")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Nơi chờ hiển thị trên phiếu tiếp đón Số khám tiêm chủng")]
		public string QuaySokhac { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000B3C0 File Offset: 0x000095C0
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000B3D7 File Offset: 0x000095D7
		[Description("Tên hiển thị trên phiếu QMS Ưu tiên")]
		[DisplayName("Tên hiển thị trên phiếu QMS Ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		public string Souutien { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000B3E0 File Offset: 0x000095E0
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000B3F7 File Offset: 0x000095F7
		[DisplayName("Tên hiển thị trên phiếu QMS khoa KCB yêu cầu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Tên hiển thị trên phiếu QMS khoa KCB yêu cầu")]
		public string SoYeucau { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000B400 File Offset: 0x00009600
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000B417 File Offset: 0x00009617
		[Browsable(true)]
		[DisplayName("Mã đối tượng lấy số DV")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Mã đối tượng lấy số khác: ALL,DV hoặc BHYT")]
		public string madoituongdichvu { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000B420 File Offset: 0x00009620
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000B437 File Offset: 0x00009637
		[Browsable(true)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Mã đối tượng lấy số khác: ALL,DV hoặc BHYT")]
		[DisplayName("Mã đối tượng lấy số BHYT")]
		[ReadOnly(false)]
		public string madoituongbhyt { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000B440 File Offset: 0x00009640
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000B457 File Offset: 0x00009657
		[Browsable(true)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[DisplayName("Mã đối tượng lấy số khác")]
		[ReadOnly(false)]
		[Description("Mã đối tượng lấy số khác: ALL,DV hoặc BHYT")]
		public string madoituongkhac { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000B460 File Offset: 0x00009660
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000B477 File Offset: 0x00009677
		[Browsable(true)]
		[DisplayName("Mã đối tượng lấy số ưu tiên")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Mã đối tượng lấy số ưu tiên: ALL,DV hoặc BHYT")]
		public string madoituonguutien { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000B480 File Offset: 0x00009680
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000B497 File Offset: 0x00009697
		[DisplayName("Hiển thị lấy số Ưu tiên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Hiển thị lấy số Ưu tiên")]
		public bool hienthiLaysoUutien { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000B4A0 File Offset: 0x000096A0
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000B4B7 File Offset: 0x000096B7
		[Category("Hiển thị(QMS không chọn buồng)")]
		[DisplayName("Hiển thị lấy số DV")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Hiển thị lấy số DV")]
		public bool hienthiLaysoDV { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000B4C0 File Offset: 0x000096C0
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000B4D7 File Offset: 0x000096D7
		[Browsable(true)]
		[Description("Hiển thị lấy số khác")]
		[DisplayName("Hiển thị lấy số khác")]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		public bool hienthiLaysokhac { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000B4E0 File Offset: 0x000096E0
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000B4F7 File Offset: 0x000096F7
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Hiển thị lấy số khác ưu tiên")]
		[Description("Hiển thị lấy số khác ưu tiên")]
		public bool hienthiLaysokhacUutien { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000B500 File Offset: 0x00009700
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000B517 File Offset: 0x00009717
		[DisplayName("Hiển thị lấy số BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị(QMS không chọn buồng)")]
		[Description("Hiển thị lấy số BHYT")]
		public bool hienthiLaysoBHYT { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000B520 File Offset: 0x00009720
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000B537 File Offset: 0x00009737
		[Category("Phím tắt")]
		[Browsable(true)]
		[Description("Sử dụng các phím tắt để lấy số: F1=Số thường;F2=Số ưu tiên thường;F3=Số khác;F4=Số ưu tiên khác;F5=Số thường BHYT;F6=Số khoa YC")]
		[DisplayName("Sử dụng phím chức năng")]
		[ReadOnly(false)]
		public bool EnableFKey { get; set; }

		// Token: 0x0600011D RID: 285 RVA: 0x0000B540 File Offset: 0x00009740
		public QMSProperties()
		{
			this.EnableFKey = false;
			this.madoituonguutien = "ALL";
			this.madoituongdichvu = "DV";
			this.madoituongbhyt = "BHYT";
			this.QuaySokham = "QUẦY TIẾP ĐÓN";
			this.QuaySokhac = "QUẦY TIẾP ĐÓN";
			this.madoituongkhac = "ALL";
			this.tensouutien = "Lấy số Ưu tiên";
			this.tensobhyt = "Lấy số BHYT";
			this.tensodichvu = "Lấy số Dịch vụ";
			this.tensokhac = "Lấy số tiêm chủng";
			this.tensokhacUutien = "Lấy số tiêm chủng ưu tiên";
			this.hienthiLaysokhac = true;
			this.hienthiLaysoBHYT = true;
			this.hienthiLaysoDV = true;
			this.hienthiLaysoUutien = true;
			this.hienthiLaysokhacUutien = true;
			this.TenBenhVien = "BỆNH VIỆN NỘI TIẾT TRUNG ƯƠNG";
			this.MaQuay = "QUAYSO_1";
			this.TenQuay = "Quầy tiếp đón số 1";
			this.FontSize = 400;
			this.PrinterName = Utility.GetDefaultPrinter();
			this.PrintStatus = true;
			this.Chopheplaysouutien = false;
			this.Chilaysouutien = false;
			this.TenKhoaKhamBenhKhac = "PHÒNG KHÁM TIÊM CHỦNG";
			this.MaKhoaThuchien = "KKB";
			this.MaDoituongKCB = "ALL";
			this.NumberF = new Font("Arial", 50f, FontStyle.Bold);
			this.ButtonF = new Font("Arial", 20f, FontStyle.Bold);
			this.MaKhoaKhamBenh = "KKB";
			this.MaKhoaYeuCau = "KYC";
			this.TenKhoaKhamBenh = "KHOA KHÁM CHỮA BỆNH (TẦNG 1)";
			this.TenKhoaYeuCau = "KHOA KHÁM YÊU CẦU (TẦNG 2 PHÒNG A-205)";
		}
	}
}
