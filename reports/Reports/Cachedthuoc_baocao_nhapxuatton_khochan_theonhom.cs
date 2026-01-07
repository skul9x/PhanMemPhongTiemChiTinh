using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000063 RID: 99
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapxuatton_khochan_theonhom : Component, ICachedReport
	{
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000C270 File Offset: 0x0000A470
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0000C283 File Offset: 0x0000A483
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

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000C288 File Offset: 0x0000A488
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x0000C29B File Offset: 0x0000A49B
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

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x0000C2B7 File Offset: 0x0000A4B7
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

		// Token: 0x0600064D RID: 1613 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapxuatton_khochan_theonhom
			{
				Site = this.Site
			};
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
