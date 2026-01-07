using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C1 RID: 193
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuXQ_A5 : Component, ICachedReport
	{
		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0001456C File Offset: 0x0001276C
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0001457F File Offset: 0x0001277F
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

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00014584 File Offset: 0x00012784
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x00014597 File Offset: 0x00012797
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

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0001459C File Offset: 0x0001279C
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x000145B3 File Offset: 0x000127B3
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

		// Token: 0x06000BA0 RID: 2976 RVA: 0x000145B8 File Offset: 0x000127B8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuXQ_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000145E0 File Offset: 0x000127E0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
