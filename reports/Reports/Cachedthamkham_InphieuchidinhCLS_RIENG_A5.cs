using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AB RID: 171
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuchidinhCLS_RIENG_A5 : Component, ICachedReport
	{
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00012A3C File Offset: 0x00010C3C
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00012A4F File Offset: 0x00010C4F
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

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00012A54 File Offset: 0x00010C54
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00012A67 File Offset: 0x00010C67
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

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00012A6C File Offset: 0x00010C6C
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x00012A83 File Offset: 0x00010C83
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

		// Token: 0x06000A78 RID: 2680 RVA: 0x00012A88 File Offset: 0x00010C88
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuchidinhCLS_RIENG_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00012AB0 File Offset: 0x00010CB0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
