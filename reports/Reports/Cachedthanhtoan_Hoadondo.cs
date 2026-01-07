using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E7 RID: 231
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Hoadondo : Component, ICachedReport
	{
		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00017D7C File Offset: 0x00015F7C
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x00017D8F File Offset: 0x00015F8F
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

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00017D94 File Offset: 0x00015F94
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x00017DA7 File Offset: 0x00015FA7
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

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00017DAC File Offset: 0x00015FAC
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00017DC3 File Offset: 0x00015FC3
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

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00017DC8 File Offset: 0x00015FC8
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Hoadondo
			{
				Site = this.Site
			};
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00017DF0 File Offset: 0x00015FF0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
