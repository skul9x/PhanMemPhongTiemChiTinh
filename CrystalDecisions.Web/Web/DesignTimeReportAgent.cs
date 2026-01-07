using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000030 RID: 48
	public class DesignTimeReportAgent : ReportAgent
	{
		// Token: 0x06000317 RID: 791 RVA: 0x00014C72 File Offset: 0x00013C72
		internal DesignTimeReportAgent()
		{
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00014C8B File Offset: 0x00013C8B
		internal DesignTimeReportAgent(ReportAgent agent) : base(agent)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00014CA8 File Offset: 0x00013CA8
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00014CC0 File Offset: 0x00013CC0
		public override object ReportSource
		{
			get
			{
				return base.ReportSource;
			}
			set
			{
				try
				{
					base.ReportSource = value;
					this.m_PageContent = null;
					this.m_TotallerContent = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00014D00 File Offset: 0x00013D00
		internal override int LastPageNumber
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00014D14 File Offset: 0x00013D14
		internal override bool DesignMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00014D27 File Offset: 0x00013D27
		internal override void ResetCachedPage()
		{
			this.m_PageContent = null;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00014D31 File Offset: 0x00013D31
		internal override void ResetCachedTotaller()
		{
			this.m_TotallerContent = null;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00014D3C File Offset: 0x00013D3C
		internal override HtmlContent RenderPage(string sPostBackPrefix, string controlID, bool bSeparatePages, int iZoomFactor, bool bShowAllPageIds)
		{
			if (this.m_PageContent == null)
			{
				base.RenderPage(sPostBackPrefix, controlID, bSeparatePages, iZoomFactor, bShowAllPageIds);
				this.m_PageContent = new HtmlContent(this.m_HtmlContent);
			}
			return this.m_PageContent;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00014D88 File Offset: 0x00013D88
		internal override HtmlContent RenderTotaller(string sPostBackPrefix, GroupTreeStyle style, string treeImagePrefix)
		{
			if (this.m_TotallerContent == null)
			{
				base.RenderTotaller(sPostBackPrefix, style, treeImagePrefix);
				this.m_TotallerContent = new HtmlContent(this.m_HtmlContent);
			}
			return this.m_TotallerContent;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00014DD0 File Offset: 0x00013DD0
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00014E44 File Offset: 0x00013E44
		public override string SelectionFormula
		{
			get
			{
				string result;
				try
				{
					result = base.SelectionFormula;
				}
				catch
				{
					if (this.m_PageRequestContext == null)
					{
						this.RequestContext = this.CreateRequestContext();
					}
					if (this.m_PageRequestContext != null)
					{
						result = this.m_PageRequestContext.ReportState.RecordSelectionFormula;
					}
					else
					{
						result = string.Empty;
					}
				}
				return result;
			}
			set
			{
				try
				{
					base.SelectionFormula = value;
				}
				catch
				{
					if (this.m_PageRequestContext == null)
					{
						this.RequestContext = this.CreateRequestContext();
					}
					if (this.m_PageRequestContext != null)
					{
						this.m_PageRequestContext.ReportState.RecordSelectionFormula = value;
					}
				}
			}
		}

		// Token: 0x04000228 RID: 552
		protected HtmlContent m_PageContent = null;

		// Token: 0x04000229 RID: 553
		protected HtmlContent m_TotallerContent = null;
	}
}
