using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004B RID: 75
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_bienban_thanhly : Component, ICachedReport
	{
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00009A38 File Offset: 0x00007C38
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00009A4B File Offset: 0x00007C4B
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

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00009A50 File Offset: 0x00007C50
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x00009A63 File Offset: 0x00007C63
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

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00009A68 File Offset: 0x00007C68
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x00009A7F File Offset: 0x00007C7F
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

		// Token: 0x060004BF RID: 1215 RVA: 0x00009A84 File Offset: 0x00007C84
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_bienban_thanhly
			{
				Site = this.Site
			};
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00009AAC File Offset: 0x00007CAC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
