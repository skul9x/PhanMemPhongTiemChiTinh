using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013F RID: 319
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieucapphatthuocnoitru : Component, ICachedReport
	{
		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x0002041C File Offset: 0x0001E61C
		// (set) Token: 0x06001333 RID: 4915 RVA: 0x0002042F File Offset: 0x0001E62F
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

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00020434 File Offset: 0x0001E634
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x00020447 File Offset: 0x0001E647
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

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0002044C File Offset: 0x0001E64C
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x00020463 File Offset: 0x0001E663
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

		// Token: 0x06001338 RID: 4920 RVA: 0x00020468 File Offset: 0x0001E668
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieucapphatthuocnoitru
			{
				Site = this.Site
			};
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00020490 File Offset: 0x0001E690
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
