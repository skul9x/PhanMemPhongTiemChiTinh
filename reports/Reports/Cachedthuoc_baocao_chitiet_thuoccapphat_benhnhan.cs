using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012B RID: 299
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_chitiet_thuoccapphat_benhnhan : Component, ICachedReport
	{
		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x0001E340 File Offset: 0x0001C540
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x0001E353 File Offset: 0x0001C553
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

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x0001E358 File Offset: 0x0001C558
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x0001E36B File Offset: 0x0001C56B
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

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x0001E370 File Offset: 0x0001C570
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x0001E387 File Offset: 0x0001C587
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

		// Token: 0x060011F1 RID: 4593 RVA: 0x0001E38C File Offset: 0x0001C58C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_chitiet_thuoccapphat_benhnhan
			{
				Site = this.Site
			};
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x0001E3B4 File Offset: 0x0001C5B4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
