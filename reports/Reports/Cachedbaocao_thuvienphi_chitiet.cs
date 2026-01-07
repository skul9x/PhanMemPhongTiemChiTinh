using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000F RID: 15
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thuvienphi_chitiet : Component, ICachedReport
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00003780 File Offset: 0x00001980
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003793 File Offset: 0x00001993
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00003798 File Offset: 0x00001998
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000037AB File Offset: 0x000019AB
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000037C7 File Offset: 0x000019C7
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

		// Token: 0x060000E9 RID: 233 RVA: 0x000037CC File Offset: 0x000019CC
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thuvienphi_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000037F4 File Offset: 0x000019F4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
