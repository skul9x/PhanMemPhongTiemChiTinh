using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace QMS
{
	// Token: 0x02000007 RID: 7
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_SOKHAM : Component, ICachedReport
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000329C File Offset: 0x0000149C
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000032AF File Offset: 0x000014AF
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000032B4 File Offset: 0x000014B4
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000032C7 File Offset: 0x000014C7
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000032CC File Offset: 0x000014CC
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000032E3 File Offset: 0x000014E3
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

		// Token: 0x06000041 RID: 65 RVA: 0x000032E8 File Offset: 0x000014E8
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_SOKHAM
			{
				Site = this.Site
			};
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003310 File Offset: 0x00001510
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
