using System;
using System.Collections;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008D RID: 141
	public class CrystalReportDataViewEnumerator : IEnumerator
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x0002053D File Offset: 0x0001F53D
		public CrystalReportDataViewEnumerator(CrystalReportDataView reportDataView, object objEnum)
		{
			this.m_reportDataView = reportDataView;
			this.m_InnerEnumerator = (IEnumerator)objEnum;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0002056C File Offset: 0x0001F56C
		public virtual object Current
		{
			get
			{
				object objDataRowView = this.m_InnerEnumerator.Current;
				return new CrystalReportDataRowView(this.m_reportDataView, objDataRowView);
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00020598 File Offset: 0x0001F598
		public virtual bool MoveNext()
		{
			return this.m_InnerEnumerator.MoveNext();
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000205B5 File Offset: 0x0001F5B5
		public virtual void Reset()
		{
			this.m_InnerEnumerator.Reset();
		}

		// Token: 0x04000467 RID: 1127
		protected CrystalReportDataView m_reportDataView = null;

		// Token: 0x04000468 RID: 1128
		protected IEnumerator m_InnerEnumerator = null;
	}
}
