using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001AC RID: 428
	public class Paragraphs
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0001F6C4 File Offset: 0x0001E6C4
		public int Count
		{
			get
			{
				return this.m_Paragraphs.Count;
			}
		}

		// Token: 0x17000233 RID: 563
		public Paragraph this[int index]
		{
			get
			{
				return (Paragraph)this.m_Paragraphs[index];
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001F708 File Offset: 0x0001E708
		public IEnumerator GetEnumerator()
		{
			return this.m_Paragraphs.GetEnumerator();
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001F725 File Offset: 0x0001E725
		public void Add(Paragraph paragraph)
		{
			this.m_Paragraphs.Add(paragraph);
		}

		// Token: 0x04001064 RID: 4196
		private ArrayList m_Paragraphs = new ArrayList();
	}
}
