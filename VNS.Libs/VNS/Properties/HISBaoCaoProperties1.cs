using System;
using System.ComponentModel;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000076 RID: 118
	public class HISBaoCaoProperties1
	{
		// Token: 0x060003B1 RID: 945 RVA: 0x0001D394 File Offset: 0x0001B594
		public HISBaoCaoProperties1()
		{
			this.BaoCao79A = true;
			this.BaoCao80A = true;
			this.BaoCao25A = true;
			this.BaoCao80A_TH = true;
			this.PathHoanKyQuiChiTiet = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_BAOCAO_TAMUNG_CHITIET.rpt");
			this.PathKyQuiTongHop = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_BAOCAO_TAMUNG_TONGHOP.rpt");
			this.PathHoanKyQuiChiTiet = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_BAOCAO_HOANUNG_CHITIET.rpt");
			this.PathHoanKyQuiTongHop = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_BAOCAO_HOANUNG_TONGHOP.rpt");
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0001D438 File Offset: 0x0001B638
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0001D44F File Offset: 0x0001B64F
		[ReadOnly(false)]
		[Category("Cấu Hình Báo Cáo 79A ")]
		[Description("Lấy xuất File Excel của báo cáo 79A")]
		[DisplayName("Xuất Excel báo cáo 79A")]
		[Browsable(true)]
		public bool BaoCao79A { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0001D458 File Offset: 0x0001B658
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0001D46F File Offset: 0x0001B66F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Xuất Excel báo cáo 80A")]
		[Category("Cấu Hình Báo Cáo 80A ")]
		[Description("Lấy xuất File Excel của báo cáo 80A")]
		public bool BaoCao80A { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0001D478 File Offset: 0x0001B678
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0001D48F File Offset: 0x0001B68F
		[Category("Cấu Hình Báo Cáo 80A ")]
		[Description("Lấy xuất File Excel của báo cáo 80A tổng hợp")]
		[DisplayName("Xuất Excel báo cáo 80A tổng hợp")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool BaoCao80A_TH { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0001D498 File Offset: 0x0001B698
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0001D4AF File Offset: 0x0001B6AF
		[Category("Cấu Hình Báo Cáo 25A ")]
		[Browsable(true)]
		[Description("Lấy xuất File Excel của báo cáo 25A")]
		[DisplayName("Xuất Excel báo cáo 25A")]
		[ReadOnly(false)]
		public bool BaoCao25A { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0001D4B8 File Offset: 0x0001B6B8
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0001D4CF File Offset: 0x0001B6CF
		[DisplayName("Đường dẫn báo cáo chi tiết ")]
		[Description("đường dẫn báo cáo ký quĩ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		public string PathKyQuiChiTiet { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0001D4D8 File Offset: 0x0001B6D8
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0001D4EF File Offset: 0x0001B6EF
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		[Browsable(true)]
		[Description("đường dẫn báo cáo ký quĩ")]
		[DisplayName("Đường dẫn báo cáo tổng hợp ")]
		[ReadOnly(false)]
		public string PathKyQuiTongHop { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0001D4F8 File Offset: 0x0001B6F8
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0001D50F File Offset: 0x0001B70F
		[Browsable(true)]
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		[Description("đường dẫn báo cáo hoàn ký quĩ")]
		[DisplayName("Đường dẫn báo cáo hoàn ký quĩ chi tiết ")]
		[ReadOnly(false)]
		public string PathHoanKyQuiChiTiet { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001D518 File Offset: 0x0001B718
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001D52F File Offset: 0x0001B72F
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Đường dẫn báo cáo tổng hợp hoàn ký quĩ ")]
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		[Description("đường dẫn báo cáo hoàn  ký quĩ")]
		public string PathHoanKyQuiTongHop { get; set; }
	}
}
