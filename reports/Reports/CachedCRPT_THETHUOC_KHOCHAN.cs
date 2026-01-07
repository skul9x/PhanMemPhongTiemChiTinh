using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000061 RID: 97
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_THETHUOC_KHOCHAN : Component, ICachedReport
	{
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0000BDFC File Offset: 0x00009FFC
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0000BE0F File Offset: 0x0000A00F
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

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0000BE14 File Offset: 0x0000A014
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0000BE27 File Offset: 0x0000A027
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

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0000BE2C File Offset: 0x0000A02C
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0000BE43 File Offset: 0x0000A043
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

		// Token: 0x06000624 RID: 1572 RVA: 0x0000BE48 File Offset: 0x0000A048
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_THETHUOC_KHOCHAN
			{
				Site = this.Site
			};
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0000BE70 File Offset: 0x0000A070
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
