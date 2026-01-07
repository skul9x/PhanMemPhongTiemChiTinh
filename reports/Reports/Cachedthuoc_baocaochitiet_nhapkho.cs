using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010F RID: 271
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocaochitiet_nhapkho : Component, ICachedReport
	{
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0001B7C0 File Offset: 0x000199C0
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x0001B7D3 File Offset: 0x000199D3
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

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0001B7D8 File Offset: 0x000199D8
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x0001B7EB File Offset: 0x000199EB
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

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0001B7F0 File Offset: 0x000199F0
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x0001B807 File Offset: 0x00019A07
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

		// Token: 0x06001039 RID: 4153 RVA: 0x0001B80C File Offset: 0x00019A0C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocaochitiet_nhapkho
			{
				Site = this.Site
			};
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0001B834 File Offset: 0x00019A34
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
