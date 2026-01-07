using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A1 RID: 161
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InDonthuocA4 : Component, ICachedReport
	{
		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00011B6C File Offset: 0x0000FD6C
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x00011B7F File Offset: 0x0000FD7F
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

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00011B84 File Offset: 0x0000FD84
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x00011B97 File Offset: 0x0000FD97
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

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00011B9C File Offset: 0x0000FD9C
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x00011BB3 File Offset: 0x0000FDB3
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

		// Token: 0x060009E0 RID: 2528 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InDonthuocA4
			{
				Site = this.Site
			};
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00011BE0 File Offset: 0x0000FDE0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
