using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000069 RID: 105
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieu_xuatkho_2lien : Component, ICachedReport
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x0000CCEB File Offset: 0x0000AEEB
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

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0000CD03 File Offset: 0x0000AF03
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

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0000CD08 File Offset: 0x0000AF08
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0000CD1F File Offset: 0x0000AF1F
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000CD24 File Offset: 0x0000AF24
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieu_xuatkho_2lien
			{
				Site = this.Site
			};
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
