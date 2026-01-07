using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000147 RID: 327
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieuxacnhan_trathuoc_benhnhan : Component, ICachedReport
	{
		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00020F98 File Offset: 0x0001F198
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x00020FAB File Offset: 0x0001F1AB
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

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00020FB0 File Offset: 0x0001F1B0
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x00020FC3 File Offset: 0x0001F1C3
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

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x00020FC8 File Offset: 0x0001F1C8
		// (set) Token: 0x060013AE RID: 5038 RVA: 0x00020FDF File Offset: 0x0001F1DF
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

		// Token: 0x060013AF RID: 5039 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieuxacnhan_trathuoc_benhnhan
			{
				Site = this.Site
			};
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0002100C File Offset: 0x0001F20C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
