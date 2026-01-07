using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C4 RID: 452
	public class TextLines
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00020B90 File Offset: 0x0001FB90
		public int Count
		{
			get
			{
				return this.m_TextLines.Count;
			}
		}

		// Token: 0x17000277 RID: 631
		public TextLine this[int index]
		{
			get
			{
				return (TextLine)this.m_TextLines[index];
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00020BD4 File Offset: 0x0001FBD4
		public IEnumerator GetEnumerator()
		{
			return this.m_TextLines.GetEnumerator();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00020BF1 File Offset: 0x0001FBF1
		public void Add(TextLine textLine)
		{
			this.m_TextLines.Add(textLine);
		}

		// Token: 0x040010A3 RID: 4259
		private ArrayList m_TextLines = new ArrayList();
	}
}
