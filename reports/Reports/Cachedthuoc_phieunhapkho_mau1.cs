using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005B RID: 91
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieunhapkho_mau1 : Component, ICachedReport
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0000B1C0 File Offset: 0x000093C0
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0000B1D3 File Offset: 0x000093D3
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

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0000B1D8 File Offset: 0x000093D8
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0000B1EB File Offset: 0x000093EB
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

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000B1F0 File Offset: 0x000093F0
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0000B207 File Offset: 0x00009407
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

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000B20C File Offset: 0x0000940C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieunhapkho_mau1
			{
				Site = this.Site
			};
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000B234 File Offset: 0x00009434
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
