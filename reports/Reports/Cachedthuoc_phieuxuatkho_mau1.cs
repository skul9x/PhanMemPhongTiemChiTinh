using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000059 RID: 89
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieuxuatkho_mau1 : Component, ICachedReport
	{
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0000AF20 File Offset: 0x00009120
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0000AF33 File Offset: 0x00009133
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

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0000AF38 File Offset: 0x00009138
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0000AF4B File Offset: 0x0000914B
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

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0000AF50 File Offset: 0x00009150
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0000AF67 File Offset: 0x00009167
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

		// Token: 0x06000595 RID: 1429 RVA: 0x0000AF6C File Offset: 0x0000916C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieuxuatkho_mau1
			{
				Site = this.Site
			};
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000AF94 File Offset: 0x00009194
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
