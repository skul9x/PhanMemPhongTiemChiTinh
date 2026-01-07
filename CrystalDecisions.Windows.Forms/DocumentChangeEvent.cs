using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001D RID: 29
	internal class DocumentChangeEvent : EventArgs
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00008C96 File Offset: 0x00007C96
		public DocumentChangeEvent(ReportDocumentBase curDoc)
		{
			this.doc = curDoc;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00008CB8 File Offset: 0x00007CB8
		public ReportDocumentBase ReportDocument
		{
			get
			{
				return this.doc;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00008CD0 File Offset: 0x00007CD0
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00008CE8 File Offset: 0x00007CE8
		public bool Handled
		{
			get
			{
				return this.m_bHandled;
			}
			set
			{
				this.m_bHandled = value;
			}
		}

		// Token: 0x04000069 RID: 105
		private bool m_bHandled = false;

		// Token: 0x0400006A RID: 106
		private ReportDocumentBase doc = null;
	}
}
