using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B3 RID: 179
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_Inphieulinhthuocngoaitru_A4 : Component, ICachedReport
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00013570 File Offset: 0x00011770
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00013583 File Offset: 0x00011783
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

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00013588 File Offset: 0x00011788
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0001359B File Offset: 0x0001179B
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

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000135A0 File Offset: 0x000117A0
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x000135B7 File Offset: 0x000117B7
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

		// Token: 0x06000AED RID: 2797 RVA: 0x000135BC File Offset: 0x000117BC
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_Inphieulinhthuocngoaitru_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x000135E4 File Offset: 0x000117E4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
