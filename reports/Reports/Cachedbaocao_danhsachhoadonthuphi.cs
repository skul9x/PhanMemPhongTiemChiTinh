using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000B RID: 11
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_danhsachhoadonthuphi : Component, ICachedReport
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000305B File Offset: 0x0000125B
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003060 File Offset: 0x00001260
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00003073 File Offset: 0x00001273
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00003078 File Offset: 0x00001278
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000308F File Offset: 0x0000128F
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

		// Token: 0x060000A3 RID: 163 RVA: 0x00003094 File Offset: 0x00001294
		public virtual ReportDocument CreateReport()
		{
			return new baocao_danhsachhoadonthuphi
			{
				Site = this.Site
			};
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000030BC File Offset: 0x000012BC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
