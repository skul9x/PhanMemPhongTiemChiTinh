using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000123 RID: 291
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaothuocton_theothuoc : Component, ICachedReport
	{
		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0001D710 File Offset: 0x0001B910
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0001D723 File Offset: 0x0001B923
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

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0001D728 File Offset: 0x0001B928
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0001D73B File Offset: 0x0001B93B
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

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0001D740 File Offset: 0x0001B940
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0001D757 File Offset: 0x0001B957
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

		// Token: 0x06001175 RID: 4469 RVA: 0x0001D75C File Offset: 0x0001B95C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaothuocton_theothuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0001D784 File Offset: 0x0001B984
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
