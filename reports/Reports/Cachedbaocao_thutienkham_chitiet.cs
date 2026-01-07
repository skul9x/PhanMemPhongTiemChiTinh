using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000009 RID: 9
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thutienkham_chitiet : Component, ICachedReport
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002C9B File Offset: 0x00000E9B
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002CB3 File Offset: 0x00000EB3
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002CB8 File Offset: 0x00000EB8
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002CCF File Offset: 0x00000ECF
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

		// Token: 0x0600007F RID: 127 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thutienkham_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002CFC File Offset: 0x00000EFC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
