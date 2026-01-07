using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000CB RID: 203
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_PHIEU_CHIDINH_CLS_DV : Component, ICachedReport
	{
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x000152B0 File Offset: 0x000134B0
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x000152C3 File Offset: 0x000134C3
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

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x000152C8 File Offset: 0x000134C8
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x000152DB File Offset: 0x000134DB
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

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x000152E0 File Offset: 0x000134E0
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x000152F7 File Offset: 0x000134F7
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

		// Token: 0x06000C2D RID: 3117 RVA: 0x000152FC File Offset: 0x000134FC
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_PHIEU_CHIDINH_CLS_DV
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00015324 File Offset: 0x00013524
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
