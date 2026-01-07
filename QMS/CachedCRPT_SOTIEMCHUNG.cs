using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace QMS
{
	// Token: 0x02000004 RID: 4
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_SOTIEMCHUNG : Component, ICachedReport
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000233F File Offset: 0x0000053F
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002357 File Offset: 0x00000557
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000235C File Offset: 0x0000055C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002373 File Offset: 0x00000573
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

		// Token: 0x0600001B RID: 27 RVA: 0x00002378 File Offset: 0x00000578
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_SOTIEMCHUNG
			{
				Site = this.Site
			};
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000023A0 File Offset: 0x000005A0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
