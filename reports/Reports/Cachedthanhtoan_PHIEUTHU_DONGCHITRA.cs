using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000107 RID: 263
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PHIEUTHU_DONGCHITRA : Component, ICachedReport
	{
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0001ABFC File Offset: 0x00018DFC
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0001AC0F File Offset: 0x00018E0F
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

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0001AC14 File Offset: 0x00018E14
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0001AC27 File Offset: 0x00018E27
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

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0001AC2C File Offset: 0x00018E2C
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0001AC43 File Offset: 0x00018E43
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

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0001AC48 File Offset: 0x00018E48
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PHIEUTHU_DONGCHITRA
			{
				Site = this.Site
			};
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0001AC70 File Offset: 0x00018E70
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
