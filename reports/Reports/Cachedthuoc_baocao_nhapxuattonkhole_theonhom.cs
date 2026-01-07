using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000131 RID: 305
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapxuattonkhole_theonhom : Component, ICachedReport
	{
		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x0001EFA0 File Offset: 0x0001D1A0
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x0001EFB3 File Offset: 0x0001D1B3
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

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
		// (set) Token: 0x06001262 RID: 4706 RVA: 0x0001EFCB File Offset: 0x0001D1CB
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

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x0001EFE7 File Offset: 0x0001D1E7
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

		// Token: 0x06001265 RID: 4709 RVA: 0x0001EFEC File Offset: 0x0001D1EC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapxuattonkhole_theonhom
			{
				Site = this.Site
			};
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0001F014 File Offset: 0x0001D214
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
