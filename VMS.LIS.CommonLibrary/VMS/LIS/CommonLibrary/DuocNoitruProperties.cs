using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000072 RID: 114
	public class DuocNoitruProperties
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00021C54 File Offset: 0x0001FE54
		public DuocNoitruProperties()
		{
			this.Doituong = Doituongdung.Yta;
			this.ChophepHuyxacnhan = false;
			this.Khoanoitrutheomay = true;
			this.ChophepHuyphatthuoc = true;
			this.LocDonThuocKhiDuyet = true;
			this.Tieude = "PHIẾU LĨNH CẤP PHÁT HÀNG NGÀY";
			this.Tieudedonthuocbosung = "PHIẾU HIỆU CHỈNH ĐƠN THUỐC";
			this.Tieude_capphatthuoc_khoa = "PHIẾU BỔ SUNG THUỐC DỰ TRÙ";
			this.Xacnhan = true;
			this.Huyxacnhan = true;
			this.Songayluitimphieu = 0;
			this.Songayluitimdonthuoc = 0;
			this.tieudebaocao = "SỔ TỔNG HỢP THUỐC HÀNG NGÀY";
			this.TitleFont = new Font("Arial", 18f, FontStyle.Bold);
			this.ContentFont = new Font("Arial", 10f, FontStyle.Regular);
			this.isInThangMayin = false;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00021D18 File Offset: 0x0001FF18
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00021D2F File Offset: 0x0001FF2F
		[Description("Chọn thông tin đối tượng sử dụng")]
		[DisplayName("Đối tượng dùng")]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public Doituongdung Doituong { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00021D38 File Offset: 0x0001FF38
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00021D4F File Offset: 0x0001FF4F
		[Browsable(true)]
		[DisplayName("Hủy xác nhận")]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Quyền hủy xác nhận")]
		[ReadOnly(false)]
		public bool ChophepHuyxacnhan { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00021D58 File Offset: 0x0001FF58
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00021D6F File Offset: 0x0001FF6F
		[Description("Tiêu đề chung khi in")]
		[DisplayName("Tiêu đề")]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string Tieude { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00021D78 File Offset: 0x0001FF78
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00021D8F File Offset: 0x0001FF8F
		[DisplayName("Tiêu đề phiếu chỉnh sửa đơn thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Tiêu đề khi in phiếu chỉnh sửa đơn thuốc")]
		[Browsable(true)]
		public string Tieudedonthuocbosung { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00021D98 File Offset: 0x0001FF98
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00021DAF File Offset: 0x0001FFAF
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tiêu đề cấp phát thuốc khoa")]
		[DisplayName("Tiêu đề")]
		public string Tieude_capphatthuoc_khoa { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00021DB8 File Offset: 0x0001FFB8
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00021DCF File Offset: 0x0001FFCF
		[DisplayName("Hủy phát thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Quyền hủy phát thuốc cho bệnh nhân đã lĩnh thuốc")]
		public bool ChophepHuyphatthuoc { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00021DD8 File Offset: 0x0001FFD8
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00021DEF File Offset: 0x0001FFEF
		[Browsable(true)]
		[Description("Loại khoa nội trú")]
		[DisplayName("Khoa nội trú theo máy")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		public bool Khoanoitrutheomay { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00021DF8 File Offset: 0x0001FFF8
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00021E0F File Offset: 0x0002000F
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		[DisplayName("Số ngày lùi khi tìm kiếm đơn thuốc tạo phiếu lĩnh thuốc nội trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		public int Songayluitimdonthuoc { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00021E18 File Offset: 0x00020018
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00021E2F File Offset: 0x0002002F
		[DisplayName("Số ngày lùi khi tìm kiếm phiếu lĩnh thuốc nội trú")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		public int Songayluitimphieu { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00021E38 File Offset: 0x00020038
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00021E4F File Offset: 0x0002004F
		[Browsable(true)]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00021E58 File Offset: 0x00020058
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00021E6F File Offset: 0x0002006F
		[DisplayName("Xác nhận")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Description("Quyền xác nhận")]
		[ReadOnly(false)]
		public bool Xacnhan { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00021E78 File Offset: 0x00020078
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00021E8F File Offset: 0x0002008F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Description("Quyền hủy xác nhận")]
		[DisplayName("Hủy xác nhận")]
		public bool Huyxacnhan { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00021E98 File Offset: 0x00020098
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00021EAF File Offset: 0x000200AF
		[DisplayName("tiêu dề báo cáo")]
		[ReadOnly(false)]
		[Category("Cấu hình sổ tam tra")]
		[Description("tiêu dề báo cáo ")]
		[Browsable(true)]
		public string tieudebaocao { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00021EB8 File Offset: 0x000200B8
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00021ECF File Offset: 0x000200CF
		[Category("Cấu hình sổ tam tra")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("In thăng ra máy in   ")]
		[DisplayName("In thăng ra máy in ")]
		public bool isInThangMayin { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00021ED8 File Offset: 0x000200D8
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00021EEF File Offset: 0x000200EF
		[Browsable(true)]
		[Description("TitleFont")]
		[Category("Cấu hình sổ tam tra")]
		[ReadOnly(false)]
		[XmlIgnore]
		[DisplayName("TitleFont")]
		public Font TitleFont { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00021EF8 File Offset: 0x000200F8
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00021F15 File Offset: 0x00020115
		[XmlElement(" TitleFontName")]
		[Browsable(false)]
		public string TitleFontName
		{
			get
			{
				return this.TitleFont.Name;
			}
			set
			{
				this.TitleFont = new Font(value, this.TitleFontsize, this.TitleFontstyle);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00021F34 File Offset: 0x00020134
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00021F51 File Offset: 0x00020151
		[XmlElement(" TitleFontsize")]
		[Browsable(false)]
		public float TitleFontsize
		{
			get
			{
				return this.TitleFont.Size;
			}
			set
			{
				this.TitleFont = new Font(this.TitleFontName, value, this.TitleFontstyle);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00021F70 File Offset: 0x00020170
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00021F8D File Offset: 0x0002018D
		[Browsable(false)]
		[XmlElement(" TitleFontstyle")]
		public FontStyle TitleFontstyle
		{
			get
			{
				return this.TitleFont.Style;
			}
			set
			{
				this.TitleFont = new Font(this.TitleFontName, this.TitleFontsize, value);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00021FAC File Offset: 0x000201AC
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00021FC3 File Offset: 0x000201C3
		[Description("ContentFont")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Schedule color settings")]
		[DisplayName("ContentFont")]
		public Font ContentFont { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00021FCC File Offset: 0x000201CC
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x00021FE9 File Offset: 0x000201E9
		[Browsable(false)]
		[XmlElement(" ContentFontName")]
		public string ContentFontName
		{
			get
			{
				return this.ContentFont.Name;
			}
			set
			{
				this.ContentFont = new Font(value, this.ContentFontsize, this.ContentFontstyle);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00022008 File Offset: 0x00020208
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00022025 File Offset: 0x00020225
		[Browsable(false)]
		[XmlElement(" ContentFontsize")]
		public float ContentFontsize
		{
			get
			{
				return this.ContentFont.Size;
			}
			set
			{
				this.ContentFont = new Font(this.ContentFontName, value, this.ContentFontstyle);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00022044 File Offset: 0x00020244
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00022061 File Offset: 0x00020261
		[XmlElement(" ContentFontstyle")]
		[Browsable(false)]
		public FontStyle ContentFontstyle
		{
			get
			{
				return this.ContentFont.Style;
			}
			set
			{
				this.ContentFont = new Font(this.ContentFontName, this.ContentFontsize, value);
			}
		}

		// Token: 0x040002E1 RID: 737
		private string _characteristics;
	}
}
