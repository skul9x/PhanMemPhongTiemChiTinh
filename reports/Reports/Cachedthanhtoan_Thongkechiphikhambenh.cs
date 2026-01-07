using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010B RID: 267
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Thongkechiphikhambenh : Component, ICachedReport
	{
		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0001B160 File Offset: 0x00019360
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0001B173 File Offset: 0x00019373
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

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0001B178 File Offset: 0x00019378
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0001B18B File Offset: 0x0001938B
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

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0001B190 File Offset: 0x00019390
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0001B1A7 File Offset: 0x000193A7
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

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0001B1AC File Offset: 0x000193AC
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Thongkechiphikhambenh
			{
				Site = this.Site
			};
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0001B1D4 File Offset: 0x000193D4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
