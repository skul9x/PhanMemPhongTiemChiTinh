using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A4 RID: 420
	public class FieldInstanceInGridObject : FieldObjectInstance
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x0001E59A File Offset: 0x0001D59A
		public FieldInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.FieldInstanceInGridObject;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x0001E5BC File Offset: 0x0001D5BC
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x0001E5D4 File Offset: 0x0001D5D4
		public short RowNumber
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x0001E5E0 File Offset: 0x0001D5E0
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x0001E5F8 File Offset: 0x0001D5F8
		public short ColumnNumber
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

		// Token: 0x04001028 RID: 4136
		private short m_RowN = 0;

		// Token: 0x04001029 RID: 4137
		private short m_ColumnN = 0;
	}
}
