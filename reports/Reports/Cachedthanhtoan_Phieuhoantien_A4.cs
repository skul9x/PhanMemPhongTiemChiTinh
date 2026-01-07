using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FD RID: 253
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Phieuhoantien_A4 : Component, ICachedReport
	{
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x00019EDC File Offset: 0x000180DC
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x00019EEF File Offset: 0x000180EF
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

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x00019EF4 File Offset: 0x000180F4
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x00019F07 File Offset: 0x00018107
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

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x00019F0C File Offset: 0x0001810C
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x00019F23 File Offset: 0x00018123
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

		// Token: 0x06000F34 RID: 3892 RVA: 0x00019F28 File Offset: 0x00018128
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Phieuhoantien_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00019F50 File Offset: 0x00018150
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
