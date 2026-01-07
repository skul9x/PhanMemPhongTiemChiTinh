using System;
using System.Collections;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000008 RID: 8
	public class ReportDocuments
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00005410 File Offset: 0x00004410
		public int Count
		{
			get
			{
				return this.documents.Count;
			}
		}

		// Token: 0x17000025 RID: 37
		public ReportDocumentBase this[int index]
		{
			get
			{
				return (ReportDocumentBase)this.documents[index];
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005454 File Offset: 0x00004454
		public IEnumerator GetEnumerator()
		{
			return this.documents.GetEnumerator();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005471 File Offset: 0x00004471
		public void Add(ReportDocumentBase doc)
		{
			this.documents.Add(doc);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005484 File Offset: 0x00004484
		public void RemoveAll()
		{
			if (this.documents.Count > 0)
			{
				this.documents.Clear();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000054B4 File Offset: 0x000044B4
		public void RemoveAt(int index)
		{
			if (index < this.documents.Count && index >= 0)
			{
				this.documents.RemoveAt(index);
			}
		}

		// Token: 0x0400002F RID: 47
		private ArrayList documents = new ArrayList();
	}
}
