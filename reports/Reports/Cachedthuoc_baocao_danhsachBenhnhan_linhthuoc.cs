using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012D RID: 301
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_danhsachBenhnhan_linhthuoc : Component, ICachedReport
	{
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0001E64C File Offset: 0x0001C84C
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0001E65F File Offset: 0x0001C85F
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

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0001E664 File Offset: 0x0001C864
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x0001E677 File Offset: 0x0001C877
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

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0001E67C File Offset: 0x0001C87C
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x0001E693 File Offset: 0x0001C893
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

		// Token: 0x06001210 RID: 4624 RVA: 0x0001E698 File Offset: 0x0001C898
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_danhsachBenhnhan_linhthuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x0001E6C0 File Offset: 0x0001C8C0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
