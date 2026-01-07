using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000161 RID: 353
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedtiepdon_PhieuKCB_Dvu_A4 : Component, ICachedReport
	{
		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x00022E34 File Offset: 0x00021034
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x00022E47 File Offset: 0x00021047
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

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x00022E4C File Offset: 0x0002104C
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x00022E5F File Offset: 0x0002105F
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

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x00022E64 File Offset: 0x00021064
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x00022E7B File Offset: 0x0002107B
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

		// Token: 0x06001502 RID: 5378 RVA: 0x00022E80 File Offset: 0x00021080
		public virtual ReportDocument CreateReport()
		{
			return new tiepdon_PhieuKCB_Dvu_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x00022EA8 File Offset: 0x000210A8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
