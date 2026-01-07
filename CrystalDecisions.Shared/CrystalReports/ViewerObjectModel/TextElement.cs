using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001BE RID: 446
	public class TextElement : ParagraphElement
	{
		// Token: 0x06000944 RID: 2372 RVA: 0x000202BD File Offset: 0x0001F2BD
		public TextElement()
		{
			this.m_Kind = ParagraphElementKind.TextElement;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x000202EC File Offset: 0x0001F2EC
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x00020304 File Offset: 0x0001F304
		public string Text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				this.m_Text = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00020310 File Offset: 0x0001F310
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x00020328 File Offset: 0x0001F328
		public int CharacterSpacing
		{
			get
			{
				return this.m_CharacterSpacing;
			}
			set
			{
				this.m_CharacterSpacing = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00020334 File Offset: 0x0001F334
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0002034C File Offset: 0x0001F34C
		public bool RightToLeftReading
		{
			get
			{
				return this.m_RightToLeftReading;
			}
			set
			{
				this.m_RightToLeftReading = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00020358 File Offset: 0x0001F358
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x00020370 File Offset: 0x0001F370
		public bool[] NeedsToJoinTheNext
		{
			get
			{
				return this.m_NeedsToJoinTheNext;
			}
			set
			{
				this.m_NeedsToJoinTheNext = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0002037C File Offset: 0x0001F37C
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x00020394 File Offset: 0x0001F394
		public bool[] IsWhiteSpace
		{
			get
			{
				return this.m_IsWhiteSpace;
			}
			set
			{
				this.m_IsWhiteSpace = value;
			}
		}

		// Token: 0x0400108A RID: 4234
		private string m_Text;

		// Token: 0x0400108B RID: 4235
		private int m_CharacterSpacing = 0;

		// Token: 0x0400108C RID: 4236
		private bool m_RightToLeftReading = false;

		// Token: 0x0400108D RID: 4237
		private bool[] m_NeedsToJoinTheNext = null;

		// Token: 0x0400108E RID: 4238
		private bool[] m_IsWhiteSpace = null;
	}
}
