using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001B RID: 27
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_chidinhcls_tonghop : Component, ICachedReport
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00004C2C File Offset: 0x00002E2C
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00004C3F File Offset: 0x00002E3F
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

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00004C44 File Offset: 0x00002E44
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00004C57 File Offset: 0x00002E57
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

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00004C5C File Offset: 0x00002E5C
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00004C73 File Offset: 0x00002E73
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

		// Token: 0x060001B4 RID: 436 RVA: 0x00004C78 File Offset: 0x00002E78
		public virtual ReportDocument CreateReport()
		{
			return new baocao_chidinhcls_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00004CA0 File Offset: 0x00002EA0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
