using System;
using System.ComponentModel;
using System.Drawing.Design;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200000F RID: 15
	public class HISBaoCaoBHYTProperties1
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00004194 File Offset: 0x00002394
		public HISBaoCaoBHYTProperties1()
		{
			this.PathBHYT_21A = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "KYDONG_CRPT_TKE_THOP_SDUNG_DVKT.rpt");
			this.PathBHYT_79A_TH = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_BaoCao79a-hd_LaoKhoa_TongHop.rpt");
			this.PathBHYT_79A_CT = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_BaoCao79a-hd_LaoKhoa.rpt");
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000041FC File Offset: 0x000023FC
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00004213 File Offset: 0x00002413
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[DisplayName("Đường dẫn 20A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 20A")]
		public string PathBHYT_20A { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000421C File Offset: 0x0000241C
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00004233 File Offset: 0x00002433
		[Description("Tiêu đề báo cáo 20A")]
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 20A")]
		[Category("Cấu hình báo cáo bảo hiểm 20A")]
		[ReadOnly(false)]
		public string TieuDeBHYT_20A { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000423C File Offset: 0x0000243C
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00004253 File Offset: 0x00002453
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm 21A")]
		[DisplayName("Đường dẫn 21A")]
		[ReadOnly(false)]
		public string PathBHYT_21A { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000425C File Offset: 0x0000245C
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00004273 File Offset: 0x00002473
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Tiêu đề báo cáo 21A")]
		[Description("Tiêu đề báo cáo 21A")]
		public string TieuDeBHYT_21A { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000427C File Offset: 0x0000247C
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00004293 File Offset: 0x00002493
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 14A chi tiết")]
		[DisplayName("Đường dẫn 14A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_14A { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000429C File Offset: 0x0000249C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000042B3 File Offset: 0x000024B3
		[Description("Tiêu đề báo cáo 14A")]
		[ReadOnly(false)]
		[DisplayName("Tiêu đề báo cáo 14A")]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Browsable(true)]
		public string TieuDeBHYT_14A { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000042BC File Offset: 0x000024BC
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000042D3 File Offset: 0x000024D3
		[ReadOnly(false)]
		[DisplayName("Đường dẫn 14A tổng hợp")]
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Description("Đường dẫn báo cáo bảo hiểm 14A tổng hợp")]
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		public string PathBHYT_14B { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000042DC File Offset: 0x000024DC
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000042F3 File Offset: 0x000024F3
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		[Description("Tiêu đề báo cáo 14B")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 14B")]
		public string TieuDeBHYT_14B { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000042FC File Offset: 0x000024FC
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00004313 File Offset: 0x00002513
		[Description("Đường dẫn báo cáo bảo hiểm 25A chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Browsable(true)]
		[DisplayName("Đường dẫn 25A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		public string PathBHYT_25_CT { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000431C File Offset: 0x0000251C
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00004333 File Offset: 0x00002533
		[ReadOnly(false)]
		[Description("Tiêu đề báo cáo 25 chi tiết")]
		[DisplayName("Tiêu đề báo cáo 25 chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Browsable(true)]
		public string TieuDeBHYT_25A_CT { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000433C File Offset: 0x0000253C
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00004353 File Offset: 0x00002553
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Description("Đường dẫn báo cáo bảo hiểm 25A tổng hợp")]
		[DisplayName("Đường dẫn 25A tổng hợp")]
		public string PathBHYT_25_TH { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000435C File Offset: 0x0000255C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00004373 File Offset: 0x00002573
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[DisplayName("Tiêu đề báo cáo 25A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tiêu đề báo cáo 25A tổng hợp")]
		public string TieuDeBHYT_25A_TH { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000437C File Offset: 0x0000257C
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00004393 File Offset: 0x00002593
		[DisplayName("Đường dẫn 05A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 05A chi tiết")]
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		public string PathBHYT_05_CT { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000439C File Offset: 0x0000259C
		// (set) Token: 0x0600010F RID: 271 RVA: 0x000043B3 File Offset: 0x000025B3
		[ReadOnly(false)]
		[DisplayName("Tiêu đề báo cáo 05A chi tiết")]
		[Description("Tiêu đề báo cáo 05A chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Browsable(true)]
		public string TieuDeBHYT_05A_CT { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000043BC File Offset: 0x000025BC
		// (set) Token: 0x06000111 RID: 273 RVA: 0x000043D3 File Offset: 0x000025D3
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Đường dẫn báo cáo bảo hiểm 05A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[DisplayName("Đường dẫn 05A tổng hợp")]
		[ReadOnly(false)]
		public string PathBHYT_05_TH { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000043DC File Offset: 0x000025DC
		// (set) Token: 0x06000113 RID: 275 RVA: 0x000043F3 File Offset: 0x000025F3
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[DisplayName("Tiêu đề báo cáo 05A tổng hợp")]
		[Description("Tiêu đề báo cáo 05A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string TieuDeBHYT_05A_TH { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000043FC File Offset: 0x000025FC
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00004413 File Offset: 0x00002613
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[DisplayName("Đường dẫn 79A chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 79A chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		public string PathBHYT_79A_CT { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000441C File Offset: 0x0000261C
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00004433 File Offset: 0x00002633
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Tiêu đề báo cáo 79A chi tiết")]
		[DisplayName("Tiêu đề báo cáo 79A chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string TieuDeBHYT_79A_CT { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000443C File Offset: 0x0000263C
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00004453 File Offset: 0x00002653
		[ReadOnly(false)]
		[DisplayName("Đường dẫn 79A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Đường dẫn báo cáo bảo hiểm 79A tổng hợp")]
		public string PathBHYT_79A_TH { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000445C File Offset: 0x0000265C
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00004473 File Offset: 0x00002673
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[DisplayName("Tiêu đề báo cáo 79A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tiêu đề báo cáo 79A tổng hợp")]
		public string TieuDeBHYT_79A_TH { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000447C File Offset: 0x0000267C
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00004493 File Offset: 0x00002693
		[DisplayName("Đường dẫn 80A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		public string PathBHYT_80A_TH { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000449C File Offset: 0x0000269C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000044B3 File Offset: 0x000026B3
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 80A tổng hợp")]
		[Description("Tiêu đề báo cáo 80A tổng hợp")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		public string TieuDeBHYT_80A_TH { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000044BC File Offset: 0x000026BC
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000044D3 File Offset: 0x000026D3
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[DisplayName("Đường dẫn 80A chi tiết")]
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		public string PathBHYT_80A_CT { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000044DC File Offset: 0x000026DC
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000044F3 File Offset: 0x000026F3
		[DisplayName("Tiêu đề báo cáo 80A chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Tiêu đề báo cáo 80A chi tiết")]
		public string TieuDeBHYT_80A_CT { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000044FC File Offset: 0x000026FC
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00004513 File Offset: 0x00002713
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả (frm_BAOCAO_THUTIEN_DONG_CHITRA)")]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		public string PathBHYT_DCT { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000451C File Offset: 0x0000271C
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00004533 File Offset: 0x00002733
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH)")]
		public string PathBHYT_DCT_CL { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000453C File Offset: 0x0000273C
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00004553 File Offset: 0x00002753
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả tổng hợp")]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch tổng hợp (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH_TONGHOP)")]
		public string PathBHYT_DCT_CL_TongHop { get; set; }

		// Token: 0x0400006E RID: 110
		private const string CategroiesName21A = "Cấu hình báo cáo bảo hiểm 21A";

		// Token: 0x0400006F RID: 111
		private const string CategroiesName20A = "Cấu hình báo cáo bảo hiểm 20A";

		// Token: 0x04000070 RID: 112
		private const string CategroiesName14A = "Cấu hình báo cáo bảo hiểm 14A";

		// Token: 0x04000071 RID: 113
		private const string CategroiesName14B = "Cấu hình báo cáo bảo hiểm 14B";

		// Token: 0x04000072 RID: 114
		private const string CategroiesName25A = "Cấu hình báo cáo bảo hiểm 25A";

		// Token: 0x04000073 RID: 115
		private const string CategroiesName05A = "Cấu hình báo cáo bảo hiểm 05A";

		// Token: 0x04000074 RID: 116
		private const string CategroiesName79A = "Cấu hình báo cáo bảo hiểm 79A";

		// Token: 0x04000075 RID: 117
		private const string CategroiesName80A = "Cấu hình báo cáo bảo hiểm 80A";

		// Token: 0x04000076 RID: 118
		private const string PhoiBaoHiem = "Cấu hình in phôi bảo hiểm";

		// Token: 0x04000077 RID: 119
		private const string PhoiTamUng = "Cấu hình in phôi tạm ứng";

		// Token: 0x04000078 RID: 120
		private const string LaoKhoaBaoHiemYTe = "Cấu hình báo cáo bảo hiểm cho lão khoa";
	}
}
