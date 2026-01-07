using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B7 RID: 183
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InPhieutomtatdieutringoaitru_A4 : Component, ICachedReport
	{
		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x000139D8 File Offset: 0x00011BD8
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x000139EB File Offset: 0x00011BEB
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

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x000139F0 File Offset: 0x00011BF0
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00013A03 File Offset: 0x00011C03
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

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00013A08 File Offset: 0x00011C08
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00013A1F File Offset: 0x00011C1F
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

		// Token: 0x06000B1F RID: 2847 RVA: 0x00013A24 File Offset: 0x00011C24
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InPhieutomtatdieutringoaitru_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00013A4C File Offset: 0x00011C4C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
