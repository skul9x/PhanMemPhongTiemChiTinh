using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004F RID: 79
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_huythuoc : Component, ICachedReport
	{
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000A008 File Offset: 0x00008208
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0000A01B File Offset: 0x0000821B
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

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000A020 File Offset: 0x00008220
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0000A033 File Offset: 0x00008233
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

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0000A038 File Offset: 0x00008238
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0000A04F File Offset: 0x0000824F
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

		// Token: 0x060004FB RID: 1275 RVA: 0x0000A054 File Offset: 0x00008254
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_huythuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000A07C File Offset: 0x0000827C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
