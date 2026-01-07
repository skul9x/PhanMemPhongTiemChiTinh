using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010D RID: 269
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Thongkechiphikhambenh_v2 : Component, ICachedReport
	{
		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x0001B4FC File Offset: 0x000196FC
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x0001B50F File Offset: 0x0001970F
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

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x0001B514 File Offset: 0x00019714
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x0001B527 File Offset: 0x00019727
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

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x0001B52C File Offset: 0x0001972C
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x0001B543 File Offset: 0x00019743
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

		// Token: 0x0600101C RID: 4124 RVA: 0x0001B548 File Offset: 0x00019748
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Thongkechiphikhambenh_v2
			{
				Site = this.Site
			};
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0001B570 File Offset: 0x00019770
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
