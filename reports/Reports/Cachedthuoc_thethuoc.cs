using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003F RID: 63
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_thethuoc : Component, ICachedReport
	{
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000086AC File Offset: 0x000068AC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000086BF File Offset: 0x000068BF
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000086C4 File Offset: 0x000068C4
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x000086D7 File Offset: 0x000068D7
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

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000086DC File Offset: 0x000068DC
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x000086F3 File Offset: 0x000068F3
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

		// Token: 0x060003FC RID: 1020 RVA: 0x000086F8 File Offset: 0x000068F8
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_thethuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00008720 File Offset: 0x00006920
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
