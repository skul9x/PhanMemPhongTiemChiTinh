using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000065 RID: 101
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapxuattonkhole : Component, ICachedReport
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0000C678 File Offset: 0x0000A878
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0000C68B File Offset: 0x0000A88B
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

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000C690 File Offset: 0x0000A890
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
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

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0000C6BF File Offset: 0x0000A8BF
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

		// Token: 0x06000673 RID: 1651 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapxuattonkhole
			{
				Site = this.Site
			};
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
