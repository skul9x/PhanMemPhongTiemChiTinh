using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000079 RID: 121
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_14A_MOI : Component, ICachedReport
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0000E2D8 File Offset: 0x0000C4D8
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x0000E2EB File Offset: 0x0000C4EB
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

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x0000E303 File Offset: 0x0000C503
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

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0000E308 File Offset: 0x0000C508
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0000E31F File Offset: 0x0000C51F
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

		// Token: 0x06000793 RID: 1939 RVA: 0x0000E324 File Offset: 0x0000C524
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_14A_MOI
			{
				Site = this.Site
			};
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0000E34C File Offset: 0x0000C54C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
