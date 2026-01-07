using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008B RID: 139
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI : Component, ICachedReport
	{
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x000101A4 File Offset: 0x0000E3A4
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x000101B7 File Offset: 0x0000E3B7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsCacheable
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x000101BC File Offset: 0x0000E3BC
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x000101CF File Offset: 0x0000E3CF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool ShareDBLogonInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x000101D4 File Offset: 0x0000E3D4
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x000101EB File Offset: 0x0000E3EB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual TimeSpan CacheTimeOut
		{
			get
			{
				return CachedReportConstants.DEFAULT_TIMEOUT;
			}
			set
			{
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000101F0 File Offset: 0x0000E3F0
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI
			{
				Site = this.Site
			};
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00010218 File Offset: 0x0000E418
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
