using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C5 RID: 197
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_PHIEU_CHIDINH_CLS : Component, ICachedReport
	{
		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000149F8 File Offset: 0x00012BF8
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00014A0B File Offset: 0x00012C0B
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

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00014A10 File Offset: 0x00012C10
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x00014A23 File Offset: 0x00012C23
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

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00014A28 File Offset: 0x00012C28
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00014A3F File Offset: 0x00012C3F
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

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00014A44 File Offset: 0x00012C44
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_PHIEU_CHIDINH_CLS
			{
				Site = this.Site
			};
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00014A6C File Offset: 0x00012C6C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
