using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C0 RID: 448
	public class TextInstanceInGridObject : TextObjectInstance
	{
		// Token: 0x0600095E RID: 2398 RVA: 0x00020772 File Offset: 0x0001F772
		public TextInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.TextInstanceInGridObject;
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00020794 File Offset: 0x0001F794
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x000207AC File Offset: 0x0001F7AC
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

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x000207B8 File Offset: 0x0001F7B8
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x000207D0 File Offset: 0x0001F7D0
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

		// Token: 0x04001094 RID: 4244
		protected short m_RowN = 0;

		// Token: 0x04001095 RID: 4245
		protected short m_ColumnN = 0;
	}
}
