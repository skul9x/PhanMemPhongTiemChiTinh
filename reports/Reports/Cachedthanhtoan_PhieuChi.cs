using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F9 RID: 249
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuChi : Component, ICachedReport
	{
		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00019978 File Offset: 0x00017B78
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x0001998B File Offset: 0x00017B8B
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

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00019990 File Offset: 0x00017B90
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x000199A3 File Offset: 0x00017BA3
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

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x000199A8 File Offset: 0x00017BA8
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x000199BF File Offset: 0x00017BBF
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

		// Token: 0x06000EFB RID: 3835 RVA: 0x000199C4 File Offset: 0x00017BC4
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuChi
			{
				Site = this.Site
			};
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000199EC File Offset: 0x00017BEC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
