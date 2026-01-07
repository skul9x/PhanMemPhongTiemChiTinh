using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000013 RID: 19
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_tiepdonbenhnhan_chitiet : Component, ICachedReport
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00003F00 File Offset: 0x00002100
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00003F13 File Offset: 0x00002113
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00003F18 File Offset: 0x00002118
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00003F2B File Offset: 0x0000212B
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00003F30 File Offset: 0x00002130
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00003F47 File Offset: 0x00002147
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

		// Token: 0x06000131 RID: 305 RVA: 0x00003F4C File Offset: 0x0000214C
		public virtual ReportDocument CreateReport()
		{
			return new baocao_tiepdonbenhnhan_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00003F74 File Offset: 0x00002174
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
