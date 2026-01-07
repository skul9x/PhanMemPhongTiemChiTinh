using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012F RID: 303
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapkho_theonhacungcap : Component, ICachedReport
	{
		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0001EB50 File Offset: 0x0001CD50
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x0001EB63 File Offset: 0x0001CD63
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

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0001EB68 File Offset: 0x0001CD68
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x0001EB7B File Offset: 0x0001CD7B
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

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0001EB80 File Offset: 0x0001CD80
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x0001EB97 File Offset: 0x0001CD97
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

		// Token: 0x0600123D RID: 4669 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapkho_theonhacungcap
			{
				Site = this.Site
			};
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x0001EBC4 File Offset: 0x0001CDC4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
