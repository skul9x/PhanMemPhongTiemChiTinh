using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C3 RID: 195
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_phieuvaovien : Component, ICachedReport
	{
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00014710 File Offset: 0x00012910
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00014723 File Offset: 0x00012923
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00014728 File Offset: 0x00012928
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0001473B File Offset: 0x0001293B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00014740 File Offset: 0x00012940
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x00014757 File Offset: 0x00012957
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001475C File Offset: 0x0001295C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_phieuvaovien
			{
				Site = this.Site
			};
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00014784 File Offset: 0x00012984
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
