using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C9 RID: 201
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_PHIEU_CHIDINH_CLS_A5_DV : Component, ICachedReport
	{
		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00014FC8 File Offset: 0x000131C8
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00014FDB File Offset: 0x000131DB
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

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x00014FE0 File Offset: 0x000131E0
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00014FF3 File Offset: 0x000131F3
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

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00014FF8 File Offset: 0x000131F8
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x0001500F File Offset: 0x0001320F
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

		// Token: 0x06000C0F RID: 3087 RVA: 0x00015014 File Offset: 0x00013214
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_PHIEU_CHIDINH_CLS_A5_DV
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0001503C File Offset: 0x0001323C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
