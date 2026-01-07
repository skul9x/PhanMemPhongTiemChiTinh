using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000067 RID: 103
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieu_xuatkho_1lien : Component, ICachedReport
	{
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x0000C9BB File Offset: 0x0000ABBB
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

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0000C9D3 File Offset: 0x0000ABD3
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

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0000C9D8 File Offset: 0x0000ABD8
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0000C9EF File Offset: 0x0000ABEF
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

		// Token: 0x06000693 RID: 1683 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieu_xuatkho_1lien
			{
				Site = this.Site
			};
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000CA1C File Offset: 0x0000AC1C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
