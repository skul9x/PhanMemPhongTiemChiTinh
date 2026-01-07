using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000117 RID: 279
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaonhapkho_theothuoc : Component, ICachedReport
	{
		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0001C4A4 File Offset: 0x0001A6A4
		// (set) Token: 0x060010B5 RID: 4277 RVA: 0x0001C4B7 File Offset: 0x0001A6B7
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

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0001C4BC File Offset: 0x0001A6BC
		// (set) Token: 0x060010B7 RID: 4279 RVA: 0x0001C4CF File Offset: 0x0001A6CF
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

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x0001C4EB File Offset: 0x0001A6EB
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

		// Token: 0x060010BA RID: 4282 RVA: 0x0001C4F0 File Offset: 0x0001A6F0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaonhapkho_theothuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0001C518 File Offset: 0x0001A718
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
