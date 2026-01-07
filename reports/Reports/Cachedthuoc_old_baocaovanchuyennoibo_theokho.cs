using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000125 RID: 293
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaovanchuyennoibo_theokho : Component, ICachedReport
	{
		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0001DA1C File Offset: 0x0001BC1C
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x0001DA2F File Offset: 0x0001BC2F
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

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x0001DA34 File Offset: 0x0001BC34
		// (set) Token: 0x06001191 RID: 4497 RVA: 0x0001DA47 File Offset: 0x0001BC47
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

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0001DA4C File Offset: 0x0001BC4C
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x0001DA63 File Offset: 0x0001BC63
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

		// Token: 0x06001194 RID: 4500 RVA: 0x0001DA68 File Offset: 0x0001BC68
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaovanchuyennoibo_theokho
			{
				Site = this.Site
			};
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0001DA90 File Offset: 0x0001BC90
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
