using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000115 RID: 277
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaonhapkho_theongay : Component, ICachedReport
	{
		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0001C174 File Offset: 0x0001A374
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0001C187 File Offset: 0x0001A387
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

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0001C18C File Offset: 0x0001A38C
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0001C19F File Offset: 0x0001A39F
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

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0001C1A4 File Offset: 0x0001A3A4
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0001C1BB File Offset: 0x0001A3BB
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

		// Token: 0x0600109A RID: 4250 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaonhapkho_theongay
			{
				Site = this.Site
			};
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0001C1E8 File Offset: 0x0001A3E8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
