using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000242 RID: 578
	public class RenderDetailTagEvent : RenderEventArgsBase
	{
		// Token: 0x06000E26 RID: 3622 RVA: 0x0003A6BA File Offset: 0x000396BA
		public RenderDetailTagEvent()
		{
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0003A6CC File Offset: 0x000396CC
		public RenderDetailTagEvent(CrystalHtmlTextWriter writer) : base(writer)
		{
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0003A6DF File Offset: 0x000396DF
		public RenderDetailTagEvent(CrystalHtmlTextWriter writer, bool bCanSupportAdornment) : base(writer)
		{
			this.m_bCanSupportAdornment = bCanSupportAdornment;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0003A6FC File Offset: 0x000396FC
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0003A714 File Offset: 0x00039714
		public bool CanSupportAdornment
		{
			get
			{
				return this.m_bCanSupportAdornment;
			}
			set
			{
				this.m_bCanSupportAdornment = value;
			}
		}

		// Token: 0x0400136F RID: 4975
		private bool m_bCanSupportAdornment = true;
	}
}
