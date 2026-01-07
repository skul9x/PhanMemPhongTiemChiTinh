using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000039 RID: 57
	public class DesignTimeReportPartsAgent : ReportPartsAgent
	{
		// Token: 0x060003B9 RID: 953 RVA: 0x000183E2 File Offset: 0x000173E2
		public DesignTimeReportPartsAgent()
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000183F4 File Offset: 0x000173F4
		public DesignTimeReportPartsAgent(ReportPartsAgent agent) : base(agent)
		{
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00018408 File Offset: 0x00017408
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00018420 File Offset: 0x00017420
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
				}
				catch
				{
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00018458 File Offset: 0x00017458
		internal override bool DesignMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001846B File Offset: 0x0001746B
		internal override void ResetCachedPage()
		{
			this.m_PageContent = null;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00018478 File Offset: 0x00017478
		internal override HtmlContent Render(string sPostBackPrefix, string controlID, bool hasPageNavigationButtons)
		{
			if (this.m_PageContent == null)
			{
				base.Render(sPostBackPrefix, controlID, hasPageNavigationButtons);
				this.m_PageContent = new HtmlContent(this.m_HtmlContent);
			}
			return this.m_PageContent;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x000184C0 File Offset: 0x000174C0
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00018534 File Offset: 0x00017534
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
					if (this.m_RequestContext == null)
					{
						this.RequestContext = this.CreateRequestContext();
					}
					if (this.m_RequestContext != null)
					{
						result = this.m_RequestContext.ReportState.RecordSelectionFormula;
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
					if (this.m_RequestContext == null)
					{
						this.RequestContext = this.CreateRequestContext();
					}
					if (this.m_RequestContext != null)
					{
						this.m_RequestContext.ReportState.RecordSelectionFormula = value;
					}
				}
			}
		}

		// Token: 0x04000256 RID: 598
		protected HtmlContent m_PageContent = null;
	}
}
