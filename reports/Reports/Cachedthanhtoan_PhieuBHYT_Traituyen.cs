using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F1 RID: 241
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_Traituyen : Component, ICachedReport
	{
		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00018E20 File Offset: 0x00017020
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00018E33 File Offset: 0x00017033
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

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00018E38 File Offset: 0x00017038
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x00018E4B File Offset: 0x0001704B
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

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00018E50 File Offset: 0x00017050
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00018E67 File Offset: 0x00017067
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

		// Token: 0x06000E85 RID: 3717 RVA: 0x00018E6C File Offset: 0x0001706C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_Traituyen
			{
				Site = this.Site
			};
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00018E94 File Offset: 0x00017094
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
