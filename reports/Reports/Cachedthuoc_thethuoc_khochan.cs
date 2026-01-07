using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005F RID: 95
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_thethuoc_khochan : Component, ICachedReport
	{
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0000BA07 File Offset: 0x00009C07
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

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0000BA0C File Offset: 0x00009C0C
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0000BA1F File Offset: 0x00009C1F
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

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0000BA24 File Offset: 0x00009C24
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0000BA3B File Offset: 0x00009C3B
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

		// Token: 0x060005FE RID: 1534 RVA: 0x0000BA40 File Offset: 0x00009C40
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_thethuoc_khochan
			{
				Site = this.Site
			};
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000BA68 File Offset: 0x00009C68
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
