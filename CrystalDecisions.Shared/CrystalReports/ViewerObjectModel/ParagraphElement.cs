using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001AA RID: 426
	public class ParagraphElement
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0001F5EC File Offset: 0x0001E5EC
		public ParagraphElementKind Kind
		{
			get
			{
				return this.m_Kind;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0001F604 File Offset: 0x0001E604
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0001F61C File Offset: 0x0001E61C
		public FontColor FontColor
		{
			get
			{
				return this.m_FontColor;
			}
			set
			{
				this.m_FontColor = value;
			}
		}

		// Token: 0x04001061 RID: 4193
		private FontColor m_FontColor = null;

		// Token: 0x04001062 RID: 4194
		protected ParagraphElementKind m_Kind = (ParagraphElementKind)0;
	}
}
