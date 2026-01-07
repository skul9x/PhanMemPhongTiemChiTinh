using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000019 RID: 25
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_chidinhcls_chitiet : Component, ICachedReport
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600018E RID: 398 RVA: 0x000048FC File Offset: 0x00002AFC
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000490F File Offset: 0x00002B0F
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

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00004914 File Offset: 0x00002B14
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00004927 File Offset: 0x00002B27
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

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000492C File Offset: 0x00002B2C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00004943 File Offset: 0x00002B43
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

		// Token: 0x06000194 RID: 404 RVA: 0x00004948 File Offset: 0x00002B48
		public virtual ReportDocument CreateReport()
		{
			return new baocao_chidinhcls_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00004970 File Offset: 0x00002B70
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
