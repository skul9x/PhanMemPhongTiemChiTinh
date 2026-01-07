using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000047 RID: 71
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_thanhly : Component, ICachedReport
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x000094B0 File Offset: 0x000076B0
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x000094C3 File Offset: 0x000076C3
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

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000094C8 File Offset: 0x000076C8
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x000094DB File Offset: 0x000076DB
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

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000094E0 File Offset: 0x000076E0
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x000094F7 File Offset: 0x000076F7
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

		// Token: 0x06000485 RID: 1157 RVA: 0x000094FC File Offset: 0x000076FC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_thanhly
			{
				Site = this.Site
			};
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00009524 File Offset: 0x00007724
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
