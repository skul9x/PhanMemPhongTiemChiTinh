using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000EF RID: 239
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_TRABNHAN_KD : Component, ICachedReport
	{
		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00018AF0 File Offset: 0x00016CF0
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00018B03 File Offset: 0x00016D03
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

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00018B08 File Offset: 0x00016D08
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00018B1B File Offset: 0x00016D1B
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

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00018B20 File Offset: 0x00016D20
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00018B37 File Offset: 0x00016D37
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

		// Token: 0x06000E65 RID: 3685 RVA: 0x00018B3C File Offset: 0x00016D3C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_TRABNHAN_KD
			{
				Site = this.Site
			};
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00018B64 File Offset: 0x00016D64
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
