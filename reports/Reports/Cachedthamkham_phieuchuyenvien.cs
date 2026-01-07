using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001D RID: 29
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_phieuchuyenvien : Component, ICachedReport
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00004EF0 File Offset: 0x000030F0
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00004F03 File Offset: 0x00003103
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00004F08 File Offset: 0x00003108
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00004F1B File Offset: 0x0000311B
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00004F20 File Offset: 0x00003120
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00004F37 File Offset: 0x00003137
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

		// Token: 0x060001D1 RID: 465 RVA: 0x00004F3C File Offset: 0x0000313C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_phieuchuyenvien
			{
				Site = this.Site
			};
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00004F64 File Offset: 0x00003164
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
