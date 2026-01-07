using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000143 RID: 323
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieunhapkho : Component, ICachedReport
	{
		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x000209EC File Offset: 0x0001EBEC
		// (set) Token: 0x0600136F RID: 4975 RVA: 0x000209FF File Offset: 0x0001EBFF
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

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x00020A04 File Offset: 0x0001EC04
		// (set) Token: 0x06001371 RID: 4977 RVA: 0x00020A17 File Offset: 0x0001EC17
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

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00020A1C File Offset: 0x0001EC1C
		// (set) Token: 0x06001373 RID: 4979 RVA: 0x00020A33 File Offset: 0x0001EC33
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

		// Token: 0x06001374 RID: 4980 RVA: 0x00020A38 File Offset: 0x0001EC38
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieunhapkho
			{
				Site = this.Site
			};
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00020A60 File Offset: 0x0001EC60
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
