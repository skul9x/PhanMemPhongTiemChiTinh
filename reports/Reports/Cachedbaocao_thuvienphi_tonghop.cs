using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000D RID: 13
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thuvienphi_tonghop : Component, ICachedReport
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000033C0 File Offset: 0x000015C0
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000033D3 File Offset: 0x000015D3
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000033D8 File Offset: 0x000015D8
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000033EB File Offset: 0x000015EB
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00003407 File Offset: 0x00001607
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

		// Token: 0x060000C5 RID: 197 RVA: 0x0000340C File Offset: 0x0000160C
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thuvienphi_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003434 File Offset: 0x00001634
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
