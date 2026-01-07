using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D3 RID: 211
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A4_new : Component, ICachedReport
	{
		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00015CC4 File Offset: 0x00013EC4
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x00015CD7 File Offset: 0x00013ED7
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

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00015CDC File Offset: 0x00013EDC
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00015CEF File Offset: 0x00013EEF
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

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00015CF4 File Offset: 0x00013EF4
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00015D0B File Offset: 0x00013F0B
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

		// Token: 0x06000C9A RID: 3226 RVA: 0x00015D10 File Offset: 0x00013F10
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A4_new
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00015D38 File Offset: 0x00013F38
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
