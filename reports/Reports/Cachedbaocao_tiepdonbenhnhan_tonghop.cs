using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000011 RID: 17
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_tiepdonbenhnhan_tonghop : Component, ICachedReport
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00003B1C File Offset: 0x00001D1C
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00003B2F File Offset: 0x00001D2F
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00003B34 File Offset: 0x00001D34
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00003B47 File Offset: 0x00001D47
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003B4C File Offset: 0x00001D4C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00003B63 File Offset: 0x00001D63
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

		// Token: 0x0600010C RID: 268 RVA: 0x00003B68 File Offset: 0x00001D68
		public virtual ReportDocument CreateReport()
		{
			return new baocao_tiepdonbenhnhan_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00003B90 File Offset: 0x00001D90
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
