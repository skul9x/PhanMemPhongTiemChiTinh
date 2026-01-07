using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000153 RID: 339
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_Tonghoptonthuoctheongay : Component, ICachedReport
	{
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x00021E5C File Offset: 0x0002005C
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x00021E6F File Offset: 0x0002006F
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

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x00021E74 File Offset: 0x00020074
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x00021E87 File Offset: 0x00020087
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

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x00021E8C File Offset: 0x0002008C
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x00021EA3 File Offset: 0x000200A3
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

		// Token: 0x06001450 RID: 5200 RVA: 0x00021EA8 File Offset: 0x000200A8
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_Tonghoptonthuoctheongay
			{
				Site = this.Site
			};
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x00021ED0 File Offset: 0x000200D0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
