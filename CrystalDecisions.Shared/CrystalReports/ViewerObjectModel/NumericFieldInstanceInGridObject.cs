using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000194 RID: 404
	public class NumericFieldInstanceInGridObject : NumericFieldObjectInstance
	{
		// Token: 0x060007D3 RID: 2003 RVA: 0x0001CE59 File Offset: 0x0001BE59
		public NumericFieldInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.NumericFieldInstanceInGridObject;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0001CE7C File Offset: 0x0001BE7C
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0001CE94 File Offset: 0x0001BE94
		public int RowNumber
		{
			get
			{
				return this.m_RowN;
			}
			set
			{
				this.m_RowN = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0001CEA0 File Offset: 0x0001BEA0
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0001CEB8 File Offset: 0x0001BEB8
		public int ColumnNumber
		{
			get
			{
				return this.m_ColumnN;
			}
			set
			{
				this.m_ColumnN = value;
			}
		}

		// Token: 0x04000FF6 RID: 4086
		private int m_RowN = 0;

		// Token: 0x04000FF7 RID: 4087
		private int m_ColumnN = 0;
	}
}
