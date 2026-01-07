using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000043 RID: 67
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapkho_theonhacungcap_P : Component, ICachedReport
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00008EBC File Offset: 0x000070BC
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00008ECF File Offset: 0x000070CF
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00008ED4 File Offset: 0x000070D4
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00008EE7 File Offset: 0x000070E7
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

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00008EEC File Offset: 0x000070EC
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00008F03 File Offset: 0x00007103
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

		// Token: 0x06000448 RID: 1096 RVA: 0x00008F08 File Offset: 0x00007108
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapkho_theonhacungcap_P
			{
				Site = this.Site
			};
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00008F30 File Offset: 0x00007130
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
