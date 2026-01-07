using System;
using System.ComponentModel;
using System.Drawing.Design;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200000E RID: 14
	public class HISBaoBenhAnProperties1
	{
		// Token: 0x060000EA RID: 234 RVA: 0x000040A0 File Offset: 0x000022A0
		public HISBaoBenhAnProperties1()
		{
			this.PathPhieuChamSoc = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRP_YTa_PhieuChamSocRpt.rpt");
			this.TieuDePhieuChamSoc = "PHIẾU CHĂM SÓC";
			this.PathPhieuRaVien = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_GIAYRAVIEN.rpt");
			this.PathPhieuDieuTri = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_PhieuDieuTri.rpt");
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004114 File Offset: 0x00002314
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000412B File Offset: 0x0000232B
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[ReadOnly(false)]
		[Description("Tiêu đề phiếu chăm sóc")]
		[Browsable(true)]
		[DisplayName("Tiêu đề phiếu chăm sóc")]
		public string TieuDePhieuChamSoc { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00004134 File Offset: 0x00002334
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000414B File Offset: 0x0000234B
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[Description("Đường dẫn báo cáo phiếu chăm sóc")]
		[DisplayName("Đường dẫn báo cáo phiếu chăm sóc")]
		public string PathPhieuChamSoc { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00004154 File Offset: 0x00002354
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000416B File Offset: 0x0000236B
		[DisplayName("Đường dẫn báo cáo phiếu ra viện")]
		[Description("Đường dẫn báo cáo phiếu ra viện")]
		[Category("Cấu hình in phiếu ra viện")]
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		public string PathPhieuRaVien { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00004174 File Offset: 0x00002374
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000418B File Offset: 0x0000238B
		[ReadOnly(false)]
		[Category("Cấu hình in phiếu điều trị")]
		[Description("Đường dẫn báo cáo phiếu điều trị")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[DisplayName("Đường dẫn báo cáo phiếu in điều trị")]
		[Browsable(true)]
		public string PathPhieuDieuTri { get; set; }

		// Token: 0x04000067 RID: 103
		private const string PhieuChamSoc = "Cấu hình in chăm sóc và theo dõi";

		// Token: 0x04000068 RID: 104
		private const string PhieuRaVien = "Cấu hình in phiếu ra viện";

		// Token: 0x04000069 RID: 105
		private const string PhieuDieuTri = "Cấu hình in phiếu điều trị";
	}
}
