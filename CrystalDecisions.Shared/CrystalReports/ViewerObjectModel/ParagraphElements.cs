using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001AB RID: 427
	public class ParagraphElements
	{
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0001F63C File Offset: 0x0001E63C
		public int Count
		{
			get
			{
				return this.m_ParagraphElements.Count;
			}
		}

		// Token: 0x17000231 RID: 561
		public ParagraphElement this[int index]
		{
			get
			{
				return (ParagraphElement)this.m_ParagraphElements[index];
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0001F680 File Offset: 0x0001E680
		public IEnumerator GetEnumerator()
		{
			return this.m_ParagraphElements.GetEnumerator();
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0001F69D File Offset: 0x0001E69D
		public void Add(ParagraphElement paragraphElement)
		{
			this.m_ParagraphElements.Add(paragraphElement);
		}

		// Token: 0x04001063 RID: 4195
		private ArrayList m_ParagraphElements = new ArrayList();
	}
}
