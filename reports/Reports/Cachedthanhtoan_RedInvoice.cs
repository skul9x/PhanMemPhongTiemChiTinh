using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000109 RID: 265
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_RedInvoice : Component, ICachedReport
	{
		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0001ADC4 File Offset: 0x00018FC4
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x0001ADD7 File Offset: 0x00018FD7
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

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0001ADDC File Offset: 0x00018FDC
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0001ADEF File Offset: 0x00018FEF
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

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0001ADF4 File Offset: 0x00018FF4
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x0001AE0B File Offset: 0x0001900B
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

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0001AE10 File Offset: 0x00019010
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_RedInvoice
			{
				Site = this.Site
			};
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0001AE38 File Offset: 0x00019038
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
