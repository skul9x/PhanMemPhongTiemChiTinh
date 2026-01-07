using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000089 RID: 137
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_InPhoi : Component, ICachedReport
	{
		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x0000FD54 File Offset: 0x0000DF54
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x0000FD67 File Offset: 0x0000DF67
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

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0000FD7F File Offset: 0x0000DF7F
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

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x0000FD84 File Offset: 0x0000DF84
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0000FD9B File Offset: 0x0000DF9B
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

		// Token: 0x0600089A RID: 2202 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_InPhoi
			{
				Site = this.Site
			};
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
