using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006C RID: 108
	public class HISBaoBenhAnProperties1
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0002138C File Offset: 0x0001F58C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x000213A3 File Offset: 0x0001F5A3
		[Description("Tiêu đề phiếu chăm sóc")]
		[DisplayName("Tiêu đề phiếu chăm sóc")]
		[ReadOnly(false)]
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[Browsable(true)]
		public string TieuDePhieuChamSoc { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x000213AC File Offset: 0x0001F5AC
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x000213C3 File Offset: 0x0001F5C3
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Category("Cấu hình in chăm sóc và theo dõi")]
		[Description("Đường dẫn báo cáo phiếu chăm sóc")]
		[DisplayName("Đường dẫn báo cáo phiếu chăm sóc")]
		public string PathPhieuChamSoc { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x000213CC File Offset: 0x0001F5CC
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x000213E3 File Offset: 0x0001F5E3
		[ReadOnly(false)]
		[Browsable(true)]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[Category("Cấu hình in phiếu ra viện")]
		[Description("Đường dẫn báo cáo phiếu ra viện")]
		[DisplayName("Đường dẫn báo cáo phiếu ra viện")]
		public string PathPhieuRaVien { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x000213EC File Offset: 0x0001F5EC
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00021403 File Offset: 0x0001F603
		[DisplayName("Đường dẫn báo cáo phiếu in điều trị")]
		[Editor(typeof(FileLocationEditor), typeof(UITypeEditor))]
		[ReadOnly(false)]
		[Category("Cấu hình in phiếu điều trị")]
		[Description("Đường dẫn báo cáo phiếu điều trị")]
		[Browsable(true)]
		public string PathPhieuDieuTri { get; set; }

		// Token: 0x0400029C RID: 668
		private const string PhieuChamSoc = "Cấu hình in chăm sóc và theo dõi";

		// Token: 0x0400029D RID: 669
		private const string PhieuRaVien = "Cấu hình in phiếu ra viện";

		// Token: 0x0400029E RID: 670
		private const string PhieuDieuTri = "Cấu hình in phiếu điều trị";
	}
}
