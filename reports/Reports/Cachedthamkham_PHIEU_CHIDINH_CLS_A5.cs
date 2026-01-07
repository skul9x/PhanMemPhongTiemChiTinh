using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C7 RID: 199
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_PHIEU_CHIDINH_CLS_A5 : Component, ICachedReport
	{
		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00014CE0 File Offset: 0x00012EE0
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x00014CF3 File Offset: 0x00012EF3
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

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00014CF8 File Offset: 0x00012EF8
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00014D0B File Offset: 0x00012F0B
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

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00014D10 File Offset: 0x00012F10
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00014D27 File Offset: 0x00012F27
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

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00014D2C File Offset: 0x00012F2C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_PHIEU_CHIDINH_CLS_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00014D54 File Offset: 0x00012F54
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
