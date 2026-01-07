using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006D RID: 109
	public class HISBaoCaoBHYTProperties1
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00021418 File Offset: 0x0001F618
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0002142F File Offset: 0x0001F62F
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Description("Đường dẫn báo cáo bảo hiểm 20A")]
		[DisplayName("Đường dẫn 20A")]
		public string PathBHYT_20A { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00021438 File Offset: 0x0001F638
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0002144F File Offset: 0x0001F64F
		[Category("Cấu hình báo cáo bảo hiểm 20A")]
		[Description("Tiêu đề báo cáo 20A")]
		[DisplayName("Tiêu đề báo cáo 20A")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TieuDeBHYT_20A { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00021458 File Offset: 0x0001F658
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x0002146F File Offset: 0x0001F66F
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[DisplayName("Đường dẫn 21A")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm 21A")]
		public string PathBHYT_21A { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00021478 File Offset: 0x0001F678
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x0002148F File Offset: 0x0001F68F
		[Description("Tiêu đề báo cáo 21A")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 21A")]
		public string TieuDeBHYT_21A { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00021498 File Offset: 0x0001F698
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x000214AF File Offset: 0x0001F6AF
		[Description("Đường dẫn báo cáo bảo hiểm 14A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[DisplayName("Đường dẫn 14A chi tiết")]
		public string PathBHYT_14A { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000214B8 File Offset: 0x0001F6B8
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000214CF File Offset: 0x0001F6CF
		[DisplayName("Tiêu đề báo cáo 14A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Description("Tiêu đề báo cáo 14A")]
		public string TieuDeBHYT_14A { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000214D8 File Offset: 0x0001F6D8
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x000214EF File Offset: 0x0001F6EF
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Description("Đường dẫn báo cáo bảo hiểm 14A tổng hợp")]
		[DisplayName("Đường dẫn 14A tổng hợp")]
		public string PathBHYT_14B { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x000214F8 File Offset: 0x0001F6F8
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0002150F File Offset: 0x0001F70F
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 14B")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		[Description("Tiêu đề báo cáo 14B")]
		public string TieuDeBHYT_14B { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00021518 File Offset: 0x0001F718
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0002152F File Offset: 0x0001F72F
		[DisplayName("Đường dẫn 25A chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Description("Đường dẫn báo cáo bảo hiểm 25A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_25_CT { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00021538 File Offset: 0x0001F738
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0002154F File Offset: 0x0001F74F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Description("Tiêu đề báo cáo 25 chi tiết")]
		[DisplayName("Tiêu đề báo cáo 25 chi tiết")]
		public string TieuDeBHYT_25A_CT { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00021558 File Offset: 0x0001F758
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0002156F File Offset: 0x0001F76F
		[DisplayName("Đường dẫn 25A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Description("Đường dẫn báo cáo bảo hiểm 25A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_25_TH { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00021578 File Offset: 0x0001F778
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0002158F File Offset: 0x0001F78F
		[DisplayName("Tiêu đề báo cáo 25A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Description("Tiêu đề báo cáo 25A tổng hợp")]
		public string TieuDeBHYT_25A_TH { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00021598 File Offset: 0x0001F798
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x000215AF File Offset: 0x0001F7AF
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Description("Đường dẫn báo cáo bảo hiểm 05A chi tiết")]
		[DisplayName("Đường dẫn 05A chi tiết")]
		public string PathBHYT_05_CT { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x000215B8 File Offset: 0x0001F7B8
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x000215CF File Offset: 0x0001F7CF
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 05A chi tiết")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Tiêu đề báo cáo 05A chi tiết")]
		public string TieuDeBHYT_05A_CT { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000215D8 File Offset: 0x0001F7D8
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x000215EF File Offset: 0x0001F7EF
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Đường dẫn báo cáo bảo hiểm 05A tổng hợp")]
		[DisplayName("Đường dẫn 05A tổng hợp")]
		public string PathBHYT_05_TH { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000215F8 File Offset: 0x0001F7F8
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0002160F File Offset: 0x0001F80F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Tiêu đề báo cáo 05A tổng hợp")]
		[DisplayName("Tiêu đề báo cáo 05A tổng hợp")]
		public string TieuDeBHYT_05A_TH { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00021618 File Offset: 0x0001F818
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0002162F File Offset: 0x0001F82F
		[Description("Đường dẫn báo cáo bảo hiểm 79A chi tiết")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Browsable(true)]
		[DisplayName("Đường dẫn 79A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_79A_CT { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00021638 File Offset: 0x0001F838
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0002164F File Offset: 0x0001F84F
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tiêu đề báo cáo 79A chi tiết")]
		[DisplayName("Tiêu đề báo cáo 79A chi tiết")]
		public string TieuDeBHYT_79A_CT { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00021658 File Offset: 0x0001F858
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0002166F File Offset: 0x0001F86F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Đường dẫn báo cáo bảo hiểm 79A tổng hợp")]
		[DisplayName("Đường dẫn 79A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_79A_TH { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00021678 File Offset: 0x0001F878
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0002168F File Offset: 0x0001F88F
		[DisplayName("Tiêu đề báo cáo 79A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Tiêu đề báo cáo 79A tổng hợp")]
		public string TieuDeBHYT_79A_TH { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00021698 File Offset: 0x0001F898
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x000216AF File Offset: 0x0001F8AF
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Browsable(true)]
		[DisplayName("Đường dẫn 80A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_80A_TH { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x000216B8 File Offset: 0x0001F8B8
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x000216CF File Offset: 0x0001F8CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Tiêu đề báo cáo 80A tổng hợp")]
		[DisplayName("Tiêu đề báo cáo 80A tổng hợp")]
		public string TieuDeBHYT_80A_TH { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000216D8 File Offset: 0x0001F8D8
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x000216EF File Offset: 0x0001F8EF
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		[DisplayName("Đường dẫn 80A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_80A_CT { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x000216F8 File Offset: 0x0001F8F8
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0002170F File Offset: 0x0001F90F
		[DisplayName("Tiêu đề báo cáo 80A chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Tiêu đề báo cáo 80A chi tiết")]
		public string TieuDeBHYT_80A_CT { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00021718 File Offset: 0x0001F918
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0002172F File Offset: 0x0001F92F
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả (frm_BAOCAO_THUTIEN_DONG_CHITRA)")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		public string PathBHYT_DCT { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00021738 File Offset: 0x0001F938
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0002174F File Offset: 0x0001F94F
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH)")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		public string PathBHYT_DCT_CL { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00021758 File Offset: 0x0001F958
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0002176F File Offset: 0x0001F96F
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch tổng hợp (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH_TONGHOP)")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả tổng hợp")]
		public string PathBHYT_DCT_CL_TongHop { get; set; }

		// Token: 0x040002A3 RID: 675
		private const string CategroiesName21A = "Cấu hình báo cáo bảo hiểm 21A";

		// Token: 0x040002A4 RID: 676
		private const string CategroiesName20A = "Cấu hình báo cáo bảo hiểm 20A";

		// Token: 0x040002A5 RID: 677
		private const string CategroiesName14A = "Cấu hình báo cáo bảo hiểm 14A";

		// Token: 0x040002A6 RID: 678
		private const string CategroiesName14B = "Cấu hình báo cáo bảo hiểm 14B";

		// Token: 0x040002A7 RID: 679
		private const string CategroiesName25A = "Cấu hình báo cáo bảo hiểm 25A";

		// Token: 0x040002A8 RID: 680
		private const string CategroiesName05A = "Cấu hình báo cáo bảo hiểm 05A";

		// Token: 0x040002A9 RID: 681
		private const string CategroiesName79A = "Cấu hình báo cáo bảo hiểm 79A";

		// Token: 0x040002AA RID: 682
		private const string CategroiesName80A = "Cấu hình báo cáo bảo hiểm 80A";

		// Token: 0x040002AB RID: 683
		private const string PhoiBaoHiem = "Cấu hình in phôi bảo hiểm";

		// Token: 0x040002AC RID: 684
		private const string PhoiTamUng = "Cấu hình in phôi tạm ứng";

		// Token: 0x040002AD RID: 685
		private const string LaoKhoaBaoHiemYTe = "Cấu hình báo cáo bảo hiểm cho lão khoa";
	}
}
