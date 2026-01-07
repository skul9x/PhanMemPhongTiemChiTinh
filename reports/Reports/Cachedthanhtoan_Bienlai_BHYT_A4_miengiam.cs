using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000031 RID: 49
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A4_miengiam : Component, ICachedReport
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000319 RID: 793 RVA: 0x000070C8 File Offset: 0x000052C8
		// (set) Token: 0x0600031A RID: 794 RVA: 0x000070DB File Offset: 0x000052DB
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600031B RID: 795 RVA: 0x000070E0 File Offset: 0x000052E0
		// (set) Token: 0x0600031C RID: 796 RVA: 0x000070F3 File Offset: 0x000052F3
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

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600031D RID: 797 RVA: 0x000070F8 File Offset: 0x000052F8
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000710F File Offset: 0x0000530F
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

		// Token: 0x0600031F RID: 799 RVA: 0x00007114 File Offset: 0x00005314
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A4_miengiam
			{
				Site = this.Site
			};
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000713C File Offset: 0x0000533C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
