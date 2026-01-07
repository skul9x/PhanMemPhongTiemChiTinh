using System;
using System.ComponentModel;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000010 RID: 16
	public class HISBaoCaoProperties1
	{
		// Token: 0x0600012A RID: 298 RVA: 0x0000455C File Offset: 0x0000275C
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00004600 File Offset: 0x00002800
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00004617 File Offset: 0x00002817
		[DisplayName("Xuất Excel báo cáo 79A")]
		[Category("Cấu Hình Báo Cáo 79A ")]
		[Description("Lấy xuất File Excel của báo cáo 79A")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool BaoCao79A { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00004620 File Offset: 0x00002820
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00004637 File Offset: 0x00002837
		[Description("Lấy xuất File Excel của báo cáo 80A")]
		[Category("Cấu Hình Báo Cáo 80A ")]
		[DisplayName("Xuất Excel báo cáo 80A")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool BaoCao80A { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004640 File Offset: 0x00002840
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00004657 File Offset: 0x00002857
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình Báo Cáo 80A ")]
		[Description("Lấy xuất File Excel của báo cáo 80A tổng hợp")]
		[DisplayName("Xuất Excel báo cáo 80A tổng hợp")]
		public bool BaoCao80A_TH { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004660 File Offset: 0x00002860
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00004677 File Offset: 0x00002877
		[Browsable(true)]
		[Description("Lấy xuất File Excel của báo cáo 25A")]
		[DisplayName("Xuất Excel báo cáo 25A")]
		[Category("Cấu Hình Báo Cáo 25A ")]
		[ReadOnly(false)]
		public bool BaoCao25A { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00004680 File Offset: 0x00002880
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00004697 File Offset: 0x00002897
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		[DisplayName("Đường dẫn báo cáo chi tiết ")]
		[Description("đường dẫn báo cáo ký quĩ")]
		[Browsable(true)]
		public string PathKyQuiChiTiet { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000046A0 File Offset: 0x000028A0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000046B7 File Offset: 0x000028B7
		[DisplayName("Đường dẫn báo cáo tổng hợp ")]
		[Description("đường dẫn báo cáo ký quĩ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		public string PathKyQuiTongHop { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000046C0 File Offset: 0x000028C0
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000046D7 File Offset: 0x000028D7
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		[DisplayName("Đường dẫn báo cáo hoàn ký quĩ chi tiết ")]
		[Browsable(true)]
		[Description("đường dẫn báo cáo hoàn ký quĩ")]
		public string PathHoanKyQuiChiTiet { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000046E0 File Offset: 0x000028E0
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000046F7 File Offset: 0x000028F7
		[DisplayName("Đường dẫn báo cáo tổng hợp hoàn ký quĩ ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("đường dẫn báo cáo hoàn  ký quĩ")]
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		public string PathHoanKyQuiTongHop { get; set; }
	}
}
