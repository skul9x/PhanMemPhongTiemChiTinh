using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A3 RID: 163
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InDonthuocA5 : Component, ICachedReport
	{
		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x00011E9C File Offset: 0x0001009C
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x00011EAF File Offset: 0x000100AF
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

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x00011EB4 File Offset: 0x000100B4
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x00011EC7 File Offset: 0x000100C7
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

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00011ECC File Offset: 0x000100CC
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x00011EE3 File Offset: 0x000100E3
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

		// Token: 0x06000A00 RID: 2560 RVA: 0x00011EE8 File Offset: 0x000100E8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InDonthuocA5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00011F10 File Offset: 0x00010110
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
