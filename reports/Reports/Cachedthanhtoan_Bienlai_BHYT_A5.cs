using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D5 RID: 213
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A5 : Component, ICachedReport
	{
		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00015F88 File Offset: 0x00014188
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x00015F9B File Offset: 0x0001419B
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

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00015FA0 File Offset: 0x000141A0
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x00015FB3 File Offset: 0x000141B3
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

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00015FB8 File Offset: 0x000141B8
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x00015FCF File Offset: 0x000141CF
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

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00015FD4 File Offset: 0x000141D4
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00015FFC File Offset: 0x000141FC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
