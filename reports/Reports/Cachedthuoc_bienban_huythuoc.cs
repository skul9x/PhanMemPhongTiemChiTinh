using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000049 RID: 73
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_bienban_huythuoc : Component, ICachedReport
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00009774 File Offset: 0x00007974
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00009787 File Offset: 0x00007987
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

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000978C File Offset: 0x0000798C
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0000979F File Offset: 0x0000799F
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

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x000097A4 File Offset: 0x000079A4
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x000097BB File Offset: 0x000079BB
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

		// Token: 0x060004A2 RID: 1186 RVA: 0x000097C0 File Offset: 0x000079C0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_bienban_huythuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000097E8 File Offset: 0x000079E8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
