using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace VNS.Properties
{
	// Token: 0x02000014 RID: 20
	public class DuocNoitruProperties
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00004B0C File Offset: 0x00002D0C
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00004BD0 File Offset: 0x00002DD0
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00004BE7 File Offset: 0x00002DE7
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Chọn thông tin đối tượng sử dụng")]
		[DisplayName("Đối tượng dùng")]
		[Browsable(true)]
		[ReadOnly(false)]
		public Doituongdung Doituong { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00004BF0 File Offset: 0x00002DF0
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00004C07 File Offset: 0x00002E07
		[DisplayName("Hủy xác nhận")]
		[Description("Quyền hủy xác nhận")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Browsable(true)]
		public bool ChophepHuyxacnhan { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00004C10 File Offset: 0x00002E10
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00004C27 File Offset: 0x00002E27
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Tiêu đề chung khi in")]
		[DisplayName("Tiêu đề")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string Tieude { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00004C30 File Offset: 0x00002E30
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00004C47 File Offset: 0x00002E47
		[DisplayName("Tiêu đề phiếu chỉnh sửa đơn thuốc")]
		[Description("Tiêu đề khi in phiếu chỉnh sửa đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		public string Tieudedonthuocbosung { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00004C50 File Offset: 0x00002E50
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00004C67 File Offset: 0x00002E67
		[Description("Tiêu đề cấp phát thuốc khoa")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[DisplayName("Tiêu đề")]
		[Browsable(true)]
		public string Tieude_capphatthuoc_khoa { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00004C70 File Offset: 0x00002E70
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00004C87 File Offset: 0x00002E87
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Quyền hủy phát thuốc cho bệnh nhân đã lĩnh thuốc")]
		[DisplayName("Hủy phát thuốc")]
		public bool ChophepHuyphatthuoc { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00004C90 File Offset: 0x00002E90
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00004CA7 File Offset: 0x00002EA7
		[DisplayName("Khoa nội trú theo máy")]
		[ReadOnly(false)]
		[Description("Loại khoa nội trú")]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Browsable(true)]
		public bool Khoanoitrutheomay { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00004CB0 File Offset: 0x00002EB0
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00004CC7 File Offset: 0x00002EC7
		[Browsable(true)]
		[DisplayName("Số ngày lùi khi tìm kiếm đơn thuốc tạo phiếu lĩnh thuốc nội trú")]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		[ReadOnly(false)]
		public int Songayluitimdonthuoc { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00004CD0 File Offset: 0x00002ED0
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00004CE7 File Offset: 0x00002EE7
		[DisplayName("Số ngày lùi khi tìm kiếm phiếu lĩnh thuốc nội trú")]
		[ReadOnly(false)]
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Browsable(true)]
		public int Songayluitimphieu { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00004CF0 File Offset: 0x00002EF0
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00004D07 File Offset: 0x00002F07
		[ReadOnly(false)]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[Browsable(true)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00004D10 File Offset: 0x00002F10
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00004D27 File Offset: 0x00002F27
		[Description("Quyền xác nhận")]
		[DisplayName("Xác nhận")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Browsable(true)]
		public bool Xacnhan { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00004D30 File Offset: 0x00002F30
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00004D47 File Offset: 0x00002F47
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Description("Quyền hủy xác nhận")]
		[Browsable(true)]
		[DisplayName("Hủy xác nhận")]
		[ReadOnly(false)]
		public bool Huyxacnhan { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00004D50 File Offset: 0x00002F50
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00004D67 File Offset: 0x00002F67
		[Category("Cấu hình sổ tam tra")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("tiêu dề báo cáo ")]
		[DisplayName("tiêu dề báo cáo")]
		public string tieudebaocao { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00004D70 File Offset: 0x00002F70
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00004D87 File Offset: 0x00002F87
		[Description("In thăng ra máy in   ")]
		[Category("Cấu hình sổ tam tra")]
		[DisplayName("In thăng ra máy in ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool isInThangMayin { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00004D90 File Offset: 0x00002F90
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00004DA7 File Offset: 0x00002FA7
		[Category("Cấu hình sổ tam tra")]
		[Description("TitleFont")]
		[DisplayName("TitleFont")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(true)]
		public Font TitleFont { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00004DB0 File Offset: 0x00002FB0
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00004DCD File Offset: 0x00002FCD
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

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00004DEC File Offset: 0x00002FEC
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00004E09 File Offset: 0x00003009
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

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00004E28 File Offset: 0x00003028
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00004E45 File Offset: 0x00003045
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

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00004E64 File Offset: 0x00003064
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00004E7B File Offset: 0x0000307B
		[ReadOnly(false)]
		[Category("Schedule color settings")]
		[DisplayName("ContentFont")]
		[XmlIgnore]
		[Browsable(true)]
		[Description("ContentFont")]
		public Font ContentFont { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00004E84 File Offset: 0x00003084
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00004EA1 File Offset: 0x000030A1
		[XmlElement(" ContentFontName")]
		[Browsable(false)]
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00004EC0 File Offset: 0x000030C0
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00004EDD File Offset: 0x000030DD
		[XmlElement(" ContentFontsize")]
		[Browsable(false)]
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00004EFC File Offset: 0x000030FC
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00004F19 File Offset: 0x00003119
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

		// Token: 0x040000AE RID: 174
		private string _characteristics;
	}
}
