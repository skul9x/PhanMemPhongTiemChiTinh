using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000037 RID: 55
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocaotrathuocnhacungcap : Component, ICachedReport
	{
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00007A34 File Offset: 0x00005C34
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00007A47 File Offset: 0x00005C47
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

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00007A4C File Offset: 0x00005C4C
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00007A5F File Offset: 0x00005C5F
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00007A64 File Offset: 0x00005C64
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00007A7B File Offset: 0x00005C7B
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

		// Token: 0x0600037E RID: 894 RVA: 0x00007A80 File Offset: 0x00005C80
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocaotrathuocnhacungcap
			{
				Site = this.Site
			};
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00007AA8 File Offset: 0x00005CA8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
