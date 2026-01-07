using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000073 RID: 115
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_05A_CT : Component, ICachedReport
	{
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0000DA68 File Offset: 0x0000BC68
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0000DA7B File Offset: 0x0000BC7B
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0000DA80 File Offset: 0x0000BC80
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0000DA93 File Offset: 0x0000BC93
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

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0000DA98 File Offset: 0x0000BC98
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0000DAAF File Offset: 0x0000BCAF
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

		// Token: 0x0600073B RID: 1851 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_05A_CT
			{
				Site = this.Site
			};
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0000DADC File Offset: 0x0000BCDC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
