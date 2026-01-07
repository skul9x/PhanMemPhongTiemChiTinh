using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000135 RID: 309
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_thuochethan : Component, ICachedReport
	{
		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x0001F6D8 File Offset: 0x0001D8D8
		// (set) Token: 0x060012A6 RID: 4774 RVA: 0x0001F6EB File Offset: 0x0001D8EB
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

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x0001F6F0 File Offset: 0x0001D8F0
		// (set) Token: 0x060012A8 RID: 4776 RVA: 0x0001F703 File Offset: 0x0001D903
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

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x0001F708 File Offset: 0x0001D908
		// (set) Token: 0x060012AA RID: 4778 RVA: 0x0001F71F File Offset: 0x0001D91F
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

		// Token: 0x060012AB RID: 4779 RVA: 0x0001F724 File Offset: 0x0001D924
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_thuochethan
			{
				Site = this.Site
			};
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0001F74C File Offset: 0x0001D94C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
