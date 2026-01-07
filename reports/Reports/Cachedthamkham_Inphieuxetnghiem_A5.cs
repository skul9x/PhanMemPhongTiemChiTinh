using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BD RID: 189
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_Inphieuxetnghiem_A5 : Component, ICachedReport
	{
		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000140E0 File Offset: 0x000122E0
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x000140F3 File Offset: 0x000122F3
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

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x000140F8 File Offset: 0x000122F8
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0001410B File Offset: 0x0001230B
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

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00014110 File Offset: 0x00012310
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x00014127 File Offset: 0x00012327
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

		// Token: 0x06000B6D RID: 2925 RVA: 0x0001412C File Offset: 0x0001232C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_Inphieuxetnghiem_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00014154 File Offset: 0x00012354
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
