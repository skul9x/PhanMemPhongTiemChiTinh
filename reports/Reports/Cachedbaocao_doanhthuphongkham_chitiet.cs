using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000015 RID: 21
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_doanhthuphongkham_chitiet : Component, ICachedReport
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00004254 File Offset: 0x00002454
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00004267 File Offset: 0x00002467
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

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000426C File Offset: 0x0000246C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000427F File Offset: 0x0000247F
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00004284 File Offset: 0x00002484
		// (set) Token: 0x06000151 RID: 337 RVA: 0x0000429B File Offset: 0x0000249B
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

		// Token: 0x06000152 RID: 338 RVA: 0x000042A0 File Offset: 0x000024A0
		public virtual ReportDocument CreateReport()
		{
			return new baocao_doanhthuphongkham_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000042C8 File Offset: 0x000024C8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
