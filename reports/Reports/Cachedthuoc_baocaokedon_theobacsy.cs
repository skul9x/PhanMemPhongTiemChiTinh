using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000111 RID: 273
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocaokedon_theobacsy : Component, ICachedReport
	{
		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0001BB5C File Offset: 0x00019D5C
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x0001BB6F File Offset: 0x00019D6F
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

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0001BB74 File Offset: 0x00019D74
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x0001BB87 File Offset: 0x00019D87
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

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0001BB8C File Offset: 0x00019D8C
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x0001BBA3 File Offset: 0x00019DA3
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

		// Token: 0x0600105C RID: 4188 RVA: 0x0001BBA8 File Offset: 0x00019DA8
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocaokedon_theobacsy
			{
				Site = this.Site
			};
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0001BBD0 File Offset: 0x00019DD0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
