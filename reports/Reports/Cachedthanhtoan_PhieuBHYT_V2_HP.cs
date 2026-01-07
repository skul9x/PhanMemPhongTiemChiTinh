using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F7 RID: 247
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_V2_HP : Component, ICachedReport
	{
		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x000196D8 File Offset: 0x000178D8
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x000196EB File Offset: 0x000178EB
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

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x000196F0 File Offset: 0x000178F0
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x00019703 File Offset: 0x00017903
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

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00019708 File Offset: 0x00017908
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x0001971F File Offset: 0x0001791F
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

		// Token: 0x06000EDF RID: 3807 RVA: 0x00019724 File Offset: 0x00017924
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_V2_HP
			{
				Site = this.Site
			};
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0001974C File Offset: 0x0001794C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
