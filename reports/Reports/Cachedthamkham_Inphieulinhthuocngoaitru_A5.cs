using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B5 RID: 181
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_Inphieulinhthuocngoaitru_A5 : Component, ICachedReport
	{
		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00013780 File Offset: 0x00011980
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00013793 File Offset: 0x00011993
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

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00013798 File Offset: 0x00011998
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x000137AB File Offset: 0x000119AB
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

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x000137B0 File Offset: 0x000119B0
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x000137C7 File Offset: 0x000119C7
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

		// Token: 0x06000B05 RID: 2821 RVA: 0x000137CC File Offset: 0x000119CC
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_Inphieulinhthuocngoaitru_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x000137F4 File Offset: 0x000119F4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
