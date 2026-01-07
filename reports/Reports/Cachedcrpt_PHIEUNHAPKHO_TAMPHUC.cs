using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008F RID: 143
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedcrpt_PHIEUNHAPKHO_TAMPHUC : Component, ICachedReport
	{
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00010870 File Offset: 0x0000EA70
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00010883 File Offset: 0x0000EA83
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

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00010888 File Offset: 0x0000EA88
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0001089B File Offset: 0x0000EA9B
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

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x000108A0 File Offset: 0x0000EAA0
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x000108B7 File Offset: 0x0000EAB7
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

		// Token: 0x06000905 RID: 2309 RVA: 0x000108BC File Offset: 0x0000EABC
		public virtual ReportDocument CreateReport()
		{
			return new crpt_PHIEUNHAPKHO_TAMPHUC
			{
				Site = this.Site
			};
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000108E4 File Offset: 0x0000EAE4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
