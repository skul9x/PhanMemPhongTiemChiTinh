using System;
using System.ComponentModel;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200007E RID: 126
	public class HISPrintProperties1
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x0001E514 File Offset: 0x0001C714
		public HISPrintProperties1()
		{
			this.InThuocsaukhiLuu = true;
			this.ChophepIndonthuoc = false;
			this.HienthituychonInsaukhiLuu = false;
			this.InCLSsaukhiLuu = true;
			this.InPhieukhamsaukhiLuu = true;
			this.InPhoiKhiThanhToan = false;
			this.IsChiDinhNhanh = false;
			this.Inngay = true;
			this.TenmayinThuocCLS = Utility.GetDefaultPrinter();
			this.Tenmayinphieukham = Utility.GetDefaultPrinter();
			this.TenMayThanhToan = Utility.GetDefaultPrinter();
			this.sPrinterNameBHYT = Utility.GetDefaultPrinter();
			this.Sobanin = 1;
			this.KhoGiay = "A5";
			this.IsQMS = false;
			this.SoLuongCanInBHYT = 1;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0001E5C0 File Offset: 0x0001C7C0
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0001E5D7 File Offset: 0x0001C7D7
		[DisplayName("Tên máy in để in phôi BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in phôi BHYT ")]
		[Description("Tên máy in để in phôi BHYT")]
		public string sPrinterNameBHYT { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001E5E0 File Offset: 0x0001C7E0
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0001E5F7 File Offset: 0x0001C7F7
		[Category("Cấu Hình in phôi BHYT ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Số lượng cần in ra phôi bảo hiểm,mặc định là số lượng=1")]
		[DisplayName("Số lượng cần in ra phôi bảo hiểm")]
		public int SoLuongCanInBHYT { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0001E600 File Offset: 0x0001C800
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x0001E617 File Offset: 0x0001C817
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình máy in hóa đơn ")]
		[Description("Tên máy in để in phôi hóa đơn")]
		[DisplayName("Tên máy in để in hóa đơnT")]
		public string sPrinterNameHoaDon { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0001E620 File Offset: 0x0001C820
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x0001E637 File Offset: 0x0001C837
		public int SoLuongCanInHoaDon { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0001E640 File Offset: 0x0001C840
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0001E657 File Offset: 0x0001C857
		[Category("Cấu Hình in ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép tính năng in đơn tại form kê đơn thuốc")]
		[DisplayName("Cho phép in đơn thuốc")]
		public bool ChophepIndonthuoc { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0001E660 File Offset: 0x0001C860
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x0001E677 File Offset: 0x0001C877
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In đơn thuốc ngay sau khi lưu. Có in=true; Không in=false")]
		[DisplayName("In đơn ngay sau khi lưu")]
		public bool InThuocsaukhiLuu { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0001E680 File Offset: 0x0001C880
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0001E697 File Offset: 0x0001C897
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("Hiển thị tùy chọn In sau khi lưu. Có hiển trị=true; Không hiển thị=false")]
		[DisplayName("Hiển thị tùy chọn in sau khi lưu")]
		public bool HienthituychonInsaukhiLuu { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0001E6A0 File Offset: 0x0001C8A0
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0001E6B7 File Offset: 0x0001C8B7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In phiếu chỉ định CLS ngay sau khi lưu. Có in=true;Không in=false")]
		[DisplayName("In CLS sau khi lưu")]
		public bool InCLSsaukhiLuu { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001E6C0 File Offset: 0x0001C8C0
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0001E6D7 File Offset: 0x0001C8D7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chỉ định CLS ")]
		[Description("Cho phép chỉ định nhanh")]
		[DisplayName("Cấu hình chỉ định nhanh")]
		public bool IsChiDinhNhanh { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0001E6F7 File Offset: 0x0001C8F7
		[Category("Cấu Hình in ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("In phiếu khám ngay sau khi lưu. Có in=true;Không in=false")]
		[DisplayName("In phiếu KCB sau khi lưu")]
		public bool InPhieukhamsaukhiLuu { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001E700 File Offset: 0x0001C900
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0001E717 File Offset: 0x0001C917
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình in ")]
		[Description("In phôi bảo hiểm ngay sau khi lưu. Có in=true;Không in=false")]
		[DisplayName("In phôi bảo hiểm khi thanh toán")]
		public bool InPhoiKhiThanhToan { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001E720 File Offset: 0x0001C920
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0001E737 File Offset: 0x0001C937
		[Category("Cấu Hình in ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("In ngay sau khi preview. Có in=true;Không in=false")]
		[DisplayName("In ngay sau khi Preview")]
		public bool Inngay { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001E740 File Offset: 0x0001C940
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0001E757 File Offset: 0x0001C957
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in chỉ định CLS và thuốc")]
		[DisplayName("Tên máy in chỉ định CLS và thuốc")]
		public string TenmayinThuocCLS { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001E760 File Offset: 0x0001C960
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0001E777 File Offset: 0x0001C977
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in phiếu khám")]
		[DisplayName("Tên máy in phiếu khám")]
		public string Tenmayinphieukham { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0001E780 File Offset: 0x0001C980
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0001E797 File Offset: 0x0001C997
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in thanh toán")]
		[DisplayName("Tên máy in thanh toán")]
		public string TenMayThanhToan { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0001E7A0 File Offset: 0x0001C9A0
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0001E7B7 File Offset: 0x0001C9B7
		[DisplayName("Tên máy in phiếu khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Máy in")]
		[Description("Tên máy in phiếu khám")]
		public int Sobanin { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0001E7C0 File Offset: 0x0001C9C0
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0001E7D7 File Offset: 0x0001C9D7
		[Category("Khổ giấy in cận lâm sàng")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Xét khổ giấy in cận lâm sàng A4, A5")]
		[DisplayName("Tên khổ giấy ")]
		public string KhoGiay { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001E7E0 File Offset: 0x0001C9E0
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0001E7F7 File Offset: 0x0001C9F7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình QMS hàng đợt")]
		[Description("Cho phép hiển thị phần gọi số thứ tự QMS")]
		[DisplayName("Cho phép dùng QMS ")]
		public bool IsQMS { get; set; }
	}
}
