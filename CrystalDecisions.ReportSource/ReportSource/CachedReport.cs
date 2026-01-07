using System;
using System.ComponentModel;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000017 RID: 23
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Browsable(false)]
	public class CachedReport : Component, ICachedReport
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00006454 File Offset: 0x00005454
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000646C File Offset: 0x0000546C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string UniqueID
		{
			get
			{
				return this.m_sUniqueID;
			}
			set
			{
				this.m_sUniqueID = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00006478 File Offset: 0x00005478
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00006490 File Offset: 0x00005490
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsDesignMode
		{
			get
			{
				return this.m_bIsDesignMode;
			}
			set
			{
				this.m_bIsDesignMode = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000649C File Offset: 0x0000549C
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000064B4 File Offset: 0x000054B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsCacheable
		{
			get
			{
				return this.m_bCacheable;
			}
			set
			{
				this.m_bCacheable = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000064C0 File Offset: 0x000054C0
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000064D3 File Offset: 0x000054D3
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000064D8 File Offset: 0x000054D8
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000064F0 File Offset: 0x000054F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual TimeSpan CacheTimeOut
		{
			get
			{
				return this.m_cacheTimeOut;
			}
			set
			{
				this.m_cacheTimeOut = value;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000064FC File Offset: 0x000054FC
		public virtual ReportDocument CreateReport()
		{
			return this.ReportDocument;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006518 File Offset: 0x00005518
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CacheKeyConstants.KEY_CR_VS2005_CRYSTALREPORTSOURCE_PREFIX);
			stringBuilder.Append(this.UniqueID);
			return stringBuilder.ToString();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006550 File Offset: 0x00005550
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006594 File Offset: 0x00005594
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ReportDocument ReportDocument
		{
			get
			{
				if (this.m_report == null)
				{
					this.m_report = new ReportDocument();
					this.m_report.IncUseCount();
				}
				return this.m_report;
			}
			set
			{
				if (this.m_report != null)
				{
					this.m_report.DecUseCount();
					this.m_report = null;
				}
				this.m_report = value;
				if (this.m_report != null)
				{
					this.m_report.IncUseCount();
				}
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000065E8 File Offset: 0x000055E8
		protected override void Dispose(bool bDisposeManaged)
		{
			if (bDisposeManaged)
			{
				if (this.m_report != null)
				{
					this.m_report.DecUseCount();
					this.m_report = null;
				}
			}
		}

		// Token: 0x0400004D RID: 77
		private bool m_bCacheable = false;

		// Token: 0x0400004E RID: 78
		private TimeSpan m_cacheTimeOut = new TimeSpan(0, 1, 0);

		// Token: 0x0400004F RID: 79
		private ReportDocument m_report = null;

		// Token: 0x04000050 RID: 80
		private string m_sUniqueID = "";

		// Token: 0x04000051 RID: 81
		private bool m_bIsDesignMode = false;
	}
}
