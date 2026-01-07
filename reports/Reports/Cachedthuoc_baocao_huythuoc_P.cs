using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004D RID: 77
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_huythuoc_P : Component, ICachedReport
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00009D44 File Offset: 0x00007F44
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00009D57 File Offset: 0x00007F57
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

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00009D5C File Offset: 0x00007F5C
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00009D6F File Offset: 0x00007F6F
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

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00009D74 File Offset: 0x00007F74
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00009D8B File Offset: 0x00007F8B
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

		// Token: 0x060004DE RID: 1246 RVA: 0x00009D90 File Offset: 0x00007F90
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_huythuoc_P
			{
				Site = this.Site
			};
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00009DB8 File Offset: 0x00007FB8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
