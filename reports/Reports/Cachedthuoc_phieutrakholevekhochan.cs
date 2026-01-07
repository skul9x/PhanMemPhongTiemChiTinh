using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000041 RID: 65
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieutrakholevekhochan : Component, ICachedReport
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000089B8 File Offset: 0x00006BB8
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x000089CB File Offset: 0x00006BCB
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

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x000089D0 File Offset: 0x00006BD0
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x000089E3 File Offset: 0x00006BE3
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

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x000089E8 File Offset: 0x00006BE8
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x000089FF File Offset: 0x00006BFF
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

		// Token: 0x0600041B RID: 1051 RVA: 0x00008A04 File Offset: 0x00006C04
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieutrakholevekhochan
			{
				Site = this.Site
			};
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00008A2C File Offset: 0x00006C2C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
