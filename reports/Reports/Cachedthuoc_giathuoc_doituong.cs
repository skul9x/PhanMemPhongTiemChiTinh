using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000139 RID: 313
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_giathuoc_doituong : Component, ICachedReport
	{
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x0001FC18 File Offset: 0x0001DE18
		// (set) Token: 0x060012DE RID: 4830 RVA: 0x0001FC2B File Offset: 0x0001DE2B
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

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0001FC30 File Offset: 0x0001DE30
		// (set) Token: 0x060012E0 RID: 4832 RVA: 0x0001FC43 File Offset: 0x0001DE43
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

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0001FC48 File Offset: 0x0001DE48
		// (set) Token: 0x060012E2 RID: 4834 RVA: 0x0001FC5F File Offset: 0x0001DE5F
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

		// Token: 0x060012E3 RID: 4835 RVA: 0x0001FC64 File Offset: 0x0001DE64
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_giathuoc_doituong
			{
				Site = this.Site
			};
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0001FC8C File Offset: 0x0001DE8C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
