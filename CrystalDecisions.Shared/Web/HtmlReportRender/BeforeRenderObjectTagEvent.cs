using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000244 RID: 580
	public class BeforeRenderObjectTagEvent : RenderEventArgsBase
	{
		// Token: 0x06000E2F RID: 3631 RVA: 0x0003A71E File Offset: 0x0003971E
		public BeforeRenderObjectTagEvent()
		{
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0003A753 File Offset: 0x00039753
		public BeforeRenderObjectTagEvent(CrystalHtmlTextWriter writer) : base(writer)
		{
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0003A78C File Offset: 0x0003978C
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0003A7A4 File Offset: 0x000397A4
		public bool NeedIdAttribute
		{
			get
			{
				return this.m_bNeedIdAttribute;
			}
			set
			{
				this.m_bNeedIdAttribute = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0003A7B0 File Offset: 0x000397B0
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x0003A7C8 File Offset: 0x000397C8
		public bool NeedPosSizeAttribute
		{
			get
			{
				return this.m_bPosSizeAttribute;
			}
			set
			{
				this.m_bPosSizeAttribute = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0003A7D4 File Offset: 0x000397D4
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x0003A7EC File Offset: 0x000397EC
		public bool NeedStyleAttribute
		{
			get
			{
				return this.m_bNeedStyleAttribute;
			}
			set
			{
				this.m_bNeedStyleAttribute = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0003A7F8 File Offset: 0x000397F8
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x0003A810 File Offset: 0x00039810
		public bool AlwaysNeedAlignAttribute
		{
			get
			{
				return this.m_bAlwaysNeedAlignAttribute;
			}
			set
			{
				this.m_bAlwaysNeedAlignAttribute = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0003A81C File Offset: 0x0003981C
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0003A834 File Offset: 0x00039834
		public bool NeedAlignAttributeWhenNoBorders
		{
			get
			{
				return this.m_bNeedAlignAttributeWhenNoBorders;
			}
			set
			{
				this.m_bNeedAlignAttributeWhenNoBorders = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0003A840 File Offset: 0x00039840
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0003A858 File Offset: 0x00039858
		public bool NeedEventAttribute
		{
			get
			{
				return this.m_bNeedEventAttribute;
			}
			set
			{
				this.m_bNeedEventAttribute = value;
			}
		}

		// Token: 0x04001370 RID: 4976
		private bool m_bNeedIdAttribute = false;

		// Token: 0x04001371 RID: 4977
		private bool m_bNeedStyleAttribute = true;

		// Token: 0x04001372 RID: 4978
		private bool m_bAlwaysNeedAlignAttribute = true;

		// Token: 0x04001373 RID: 4979
		private bool m_bNeedAlignAttributeWhenNoBorders = true;

		// Token: 0x04001374 RID: 4980
		private bool m_bNeedEventAttribute = true;

		// Token: 0x04001375 RID: 4981
		private bool m_bPosSizeAttribute = true;
	}
}
