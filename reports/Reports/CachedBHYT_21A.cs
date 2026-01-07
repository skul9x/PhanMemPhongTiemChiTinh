using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007D RID: 125
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_21A : Component, ICachedReport
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0000E860 File Offset: 0x0000CA60
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0000E873 File Offset: 0x0000CA73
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

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0000E878 File Offset: 0x0000CA78
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x0000E88B File Offset: 0x0000CA8B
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

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0000E890 File Offset: 0x0000CA90
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0000E8A7 File Offset: 0x0000CAA7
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

		// Token: 0x060007CD RID: 1997 RVA: 0x0000E8AC File Offset: 0x0000CAAC
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_21A
			{
				Site = this.Site
			};
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0000E8D4 File Offset: 0x0000CAD4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
