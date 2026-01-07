using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000119 RID: 281
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaothanhlythuoc : Component, ICachedReport
	{
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0001C744 File Offset: 0x0001A944
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0001C757 File Offset: 0x0001A957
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

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0001C75C File Offset: 0x0001A95C
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x0001C76F File Offset: 0x0001A96F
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

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0001C774 File Offset: 0x0001A974
		// (set) Token: 0x060010D5 RID: 4309 RVA: 0x0001C78B File Offset: 0x0001A98B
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

		// Token: 0x060010D6 RID: 4310 RVA: 0x0001C790 File Offset: 0x0001A990
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaothanhlythuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
