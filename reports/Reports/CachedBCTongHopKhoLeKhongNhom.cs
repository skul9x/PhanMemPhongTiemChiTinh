using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000071 RID: 113
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBCTongHopKhoLeKhongNhom : Component, ICachedReport
	{
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0000D684 File Offset: 0x0000B884
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x0000D697 File Offset: 0x0000B897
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

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0000D69C File Offset: 0x0000B89C
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x0000D6AF File Offset: 0x0000B8AF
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

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0000D6B4 File Offset: 0x0000B8B4
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x0000D6CB File Offset: 0x0000B8CB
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

		// Token: 0x06000716 RID: 1814 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		public virtual ReportDocument CreateReport()
		{
			return new BCTongHopKhoLeKhongNhom
			{
				Site = this.Site
			};
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
