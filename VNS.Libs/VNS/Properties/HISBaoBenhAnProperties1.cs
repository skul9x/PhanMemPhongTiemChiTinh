using System;
using System.ComponentModel;
using System.Drawing.Design;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000074 RID: 116
	public class HISBaoBenhAnProperties1
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0001CED8 File Offset: 0x0001B0D8
		public HISBaoBenhAnProperties1()
		{
			this.PathPhieuChamSoc = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRP_YTa_PhieuChamSocRpt.rpt");
			this.TieuDePhieuChamSoc = "PHIẾU CHĂM SÓC";
			this.PathPhieuRaVien = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "CRPT_GIAYRAVIEN.rpt");
			this.PathPhieuDieuTri = string.Format("{0}{1}", globalVariables.gv_strReportFolder, "crpt_PhieuDieuTri.rpt");
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0001CF4C File Offset: 0x0001B14C
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0001CF63 File Offset: 0x0001B163
		[DisplayName("Tiêu đề phiếu chăm sóc")]
		[ReadOnly(false)]
		[Description("Tiêu đề phiếu chăm sóc")]
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[Browsable(true)]
		public string TieuDePhieuChamSoc { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0001CF6C File Offset: 0x0001B16C
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0001CF83 File Offset: 0x0001B183
		[Description("Đường dẫn báo cáo phiếu chăm sóc")]
		[DisplayName("Đường dẫn báo cáo phiếu chăm sóc")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[Browsable(true)]
		public string PathPhieuChamSoc { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0001CF8C File Offset: 0x0001B18C
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0001CFA3 File Offset: 0x0001B1A3
		[Browsable(true)]
		[Category("Cấu hình in phiếu ra viện")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Description("Đường dẫn báo cáo phiếu ra viện")]
		[DisplayName("Đường dẫn báo cáo phiếu ra viện")]
		public string PathPhieuRaVien { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001CFAC File Offset: 0x0001B1AC
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0001CFC3 File Offset: 0x0001B1C3
		[DisplayName("Đường dẫn báo cáo phiếu in điều trị")]
		[Description("Đường dẫn báo cáo phiếu điều trị")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình in phiếu điều trị")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string PathPhieuDieuTri { get; set; }

		// Token: 0x040002D4 RID: 724
		private const string PhieuChamSoc = "Cấu hình in chăm sóc và theo dõi";

		// Token: 0x040002D5 RID: 725
		private const string PhieuRaVien = "Cấu hình in phiếu ra viện";

		// Token: 0x040002D6 RID: 726
		private const string PhieuDieuTri = "Cấu hình in phiếu điều trị";
	}
}
