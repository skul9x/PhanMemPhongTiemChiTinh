using System;
using System.ComponentModel;
using System.Drawing.Design;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000075 RID: 117
	public class HISBaoCaoBHYTProperties1
	{
		// Token: 0x0600037A RID: 890 RVA: 0x0001CFCC File Offset: 0x0001B1CC
		public HISBaoCaoBHYTProperties1()
		{
			this.PathBHYT_21A = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "KYDONG_CRPT_TKE_THOP_SDUNG_DVKT.rpt");
			this.PathBHYT_79A_TH = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_BaoCao79a-hd_LaoKhoa_TongHop.rpt");
			this.PathBHYT_79A_CT = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_BaoCao79a-hd_LaoKhoa.rpt");
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0001D034 File Offset: 0x0001B234
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0001D04B File Offset: 0x0001B24B
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Description("Đường dẫn báo cáo bảo hiểm 20A")]
		[DisplayName("Đường dẫn 20A")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		public string PathBHYT_20A { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0001D054 File Offset: 0x0001B254
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0001D06B File Offset: 0x0001B26B
		[DisplayName("Tiêu đề báo cáo 20A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 20A")]
		[Description("Tiêu đề báo cáo 20A")]
		public string TieuDeBHYT_20A { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0001D074 File Offset: 0x0001B274
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0001D08B File Offset: 0x0001B28B
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm 21A")]
		[DisplayName("Đường dẫn 21A")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		public string PathBHYT_21A { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0001D094 File Offset: 0x0001B294
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0001D0AB File Offset: 0x0001B2AB
		[Category("Cấu hình báo cáo bảo hiểm 21A")]
		[ReadOnly(false)]
		[Description("Tiêu đề báo cáo 21A")]
		[DisplayName("Tiêu đề báo cáo 21A")]
		[Browsable(true)]
		public string TieuDeBHYT_21A { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		// (set) Token: 0x06000384 RID: 900 RVA: 0x0001D0CB File Offset: 0x0001B2CB
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Description("Đường dẫn báo cáo bảo hiểm 14A chi tiết")]
		[DisplayName("Đường dẫn 14A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		public string PathBHYT_14A { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		// (set) Token: 0x06000386 RID: 902 RVA: 0x0001D0EB File Offset: 0x0001B2EB
		[Description("Tiêu đề báo cáo 14A")]
		[DisplayName("Tiêu đề báo cáo 14A")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		[Browsable(true)]
		public string TieuDeBHYT_14A { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0001D0F4 File Offset: 0x0001B2F4
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0001D10B File Offset: 0x0001B30B
		[Description("Đường dẫn báo cáo bảo hiểm 14A tổng hợp")]
		[ReadOnly(false)]
		[DisplayName("Đường dẫn 14A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		[Browsable(true)]
		public string PathBHYT_14B { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0001D114 File Offset: 0x0001B314
		// (set) Token: 0x0600038A RID: 906 RVA: 0x0001D12B File Offset: 0x0001B32B
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 14B")]
		[Description("Tiêu đề báo cáo 14B")]
		[DisplayName("Tiêu đề báo cáo 14B")]
		[ReadOnly(false)]
		public string TieuDeBHYT_14B { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001D134 File Offset: 0x0001B334
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0001D14B File Offset: 0x0001B34B
		[DisplayName("Đường dẫn 25A chi tiết")]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 25A chi tiết")]
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		public string PathBHYT_25_CT { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0001D154 File Offset: 0x0001B354
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0001D16B File Offset: 0x0001B36B
		[DisplayName("Tiêu đề báo cáo 25 chi tiết")]
		[Description("Tiêu đề báo cáo 25 chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 14A")]
		public string TieuDeBHYT_25A_CT { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0001D174 File Offset: 0x0001B374
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0001D18B File Offset: 0x0001B38B
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm 25A tổng hợp")]
		[DisplayName("Đường dẫn 25A tổng hợp")]
		public string PathBHYT_25_TH { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0001D194 File Offset: 0x0001B394
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0001D1AB File Offset: 0x0001B3AB
		[DisplayName("Tiêu đề báo cáo 25A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 25A")]
		[Description("Tiêu đề báo cáo 25A tổng hợp")]
		public string TieuDeBHYT_25A_TH { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000393 RID: 915 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		// (set) Token: 0x06000394 RID: 916 RVA: 0x0001D1CB File Offset: 0x0001B3CB
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Description("Đường dẫn báo cáo bảo hiểm 05A chi tiết")]
		[DisplayName("Đường dẫn 05A chi tiết")]
		public string PathBHYT_05_CT { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0001D1D4 File Offset: 0x0001B3D4
		// (set) Token: 0x06000396 RID: 918 RVA: 0x0001D1EB File Offset: 0x0001B3EB
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 05A chi tiết")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Tiêu đề báo cáo 05A chi tiết")]
		public string TieuDeBHYT_05A_CT { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0001D1F4 File Offset: 0x0001B3F4
		// (set) Token: 0x06000398 RID: 920 RVA: 0x0001D20B File Offset: 0x0001B40B
		[DisplayName("Đường dẫn 05A tổng hợp")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Đường dẫn báo cáo bảo hiểm 05A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_05_TH { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0001D214 File Offset: 0x0001B414
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0001D22B File Offset: 0x0001B42B
		[Browsable(true)]
		[DisplayName("Tiêu đề báo cáo 05A tổng hợp")]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 05A")]
		[Description("Tiêu đề báo cáo 05A tổng hợp")]
		public string TieuDeBHYT_05A_TH { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001D234 File Offset: 0x0001B434
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0001D24B File Offset: 0x0001B44B
		[Description("Đường dẫn báo cáo bảo hiểm 79A chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[DisplayName("Đường dẫn 79A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		public string PathBHYT_79A_CT { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0001D254 File Offset: 0x0001B454
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0001D26B File Offset: 0x0001B46B
		[Description("Tiêu đề báo cáo 79A chi tiết")]
		[ReadOnly(false)]
		[DisplayName("Tiêu đề báo cáo 79A chi tiết")]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Browsable(true)]
		public string TieuDeBHYT_79A_CT { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0001D274 File Offset: 0x0001B474
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x0001D28B File Offset: 0x0001B48B
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Đường dẫn báo cáo bảo hiểm 79A tổng hợp")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[DisplayName("Đường dẫn 79A tổng hợp")]
		public string PathBHYT_79A_TH { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0001D294 File Offset: 0x0001B494
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x0001D2AB File Offset: 0x0001B4AB
		[Category("Cấu hình báo cáo bảo hiểm 79A")]
		[Description("Tiêu đề báo cáo 79A tổng hợp")]
		[DisplayName("Tiêu đề báo cáo 79A tổng hợp")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TieuDeBHYT_79A_TH { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0001D2B4 File Offset: 0x0001B4B4
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0001D2CB File Offset: 0x0001B4CB
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		[DisplayName("Đường dẫn 80A tổng hợp")]
		public string PathBHYT_80A_TH { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001D2D4 File Offset: 0x0001B4D4
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0001D2EB File Offset: 0x0001B4EB
		[Browsable(true)]
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[Description("Tiêu đề báo cáo 80A tổng hợp")]
		[DisplayName("Tiêu đề báo cáo 80A tổng hợp")]
		[ReadOnly(false)]
		public string TieuDeBHYT_80A_TH { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0001D2F4 File Offset: 0x0001B4F4
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x0001D30B File Offset: 0x0001B50B
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm 80A")]
		[DisplayName("Đường dẫn 80A chi tiết")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		public string PathBHYT_80A_CT { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001D314 File Offset: 0x0001B514
		// (set) Token: 0x060003AA RID: 938 RVA: 0x0001D32B File Offset: 0x0001B52B
		[Category("Cấu hình báo cáo bảo hiểm 80A")]
		[DisplayName("Tiêu đề báo cáo 80A chi tiết")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tiêu đề báo cáo 80A chi tiết")]
		public string TieuDeBHYT_80A_CT { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001D334 File Offset: 0x0001B534
		// (set) Token: 0x060003AC RID: 940 RVA: 0x0001D34B File Offset: 0x0001B54B
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả (frm_BAOCAO_THUTIEN_DONG_CHITRA)")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Browsable(true)]
		public string PathBHYT_DCT { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0001D354 File Offset: 0x0001B554
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0001D36B File Offset: 0x0001B56B
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả")]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH)")]
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		public string PathBHYT_DCT_CL { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0001D374 File Offset: 0x0001B574
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0001D38B File Offset: 0x0001B58B
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình báo cáo bảo hiểm cho lão khoa")]
		[Browsable(true)]
		[Description("Đường dẫn báo cáo bảo hiểm đồng chi trả và chênh lệch tổng hợp (frm_BAOCAO_THUTIEN_DONGCHITRA_CHECHLECH_TONGHOP)")]
		[DisplayName("Đường dẫn bảo hiểm đồng chi trả tổng hợp")]
		[ReadOnly(false)]
		public string PathBHYT_DCT_CL_TongHop { get; set; }

		// Token: 0x040002DB RID: 731
		private const string CategroiesName21A = "Cấu hình báo cáo bảo hiểm 21A";

		// Token: 0x040002DC RID: 732
		private const string CategroiesName20A = "Cấu hình báo cáo bảo hiểm 20A";

		// Token: 0x040002DD RID: 733
		private const string CategroiesName14A = "Cấu hình báo cáo bảo hiểm 14A";

		// Token: 0x040002DE RID: 734
		private const string CategroiesName14B = "Cấu hình báo cáo bảo hiểm 14B";

		// Token: 0x040002DF RID: 735
		private const string CategroiesName25A = "Cấu hình báo cáo bảo hiểm 25A";

		// Token: 0x040002E0 RID: 736
		private const string CategroiesName05A = "Cấu hình báo cáo bảo hiểm 05A";

		// Token: 0x040002E1 RID: 737
		private const string CategroiesName79A = "Cấu hình báo cáo bảo hiểm 79A";

		// Token: 0x040002E2 RID: 738
		private const string CategroiesName80A = "Cấu hình báo cáo bảo hiểm 80A";

		// Token: 0x040002E3 RID: 739
		private const string PhoiBaoHiem = "Cấu hình in phôi bảo hiểm";

		// Token: 0x040002E4 RID: 740
		private const string PhoiTamUng = "Cấu hình in phôi tạm ứng";

		// Token: 0x040002E5 RID: 741
		private const string LaoKhoaBaoHiemYTe = "Cấu hình báo cáo bảo hiểm cho lão khoa";
	}
}
