using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007F RID: 127
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_25A_CT_MAU1 : Component, ICachedReport
	{
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x0000EBEB File Offset: 0x0000CDEB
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

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0000EC03 File Offset: 0x0000CE03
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

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0000EC08 File Offset: 0x0000CE08
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0000EC1F File Offset: 0x0000CE1F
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

		// Token: 0x060007EF RID: 2031 RVA: 0x0000EC24 File Offset: 0x0000CE24
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_25A_CT_MAU1
			{
				Site = this.Site
			};
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0000EC4C File Offset: 0x0000CE4C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
