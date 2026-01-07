using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A3 RID: 419
	public class FieldFormat
	{
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001E578 File Offset: 0x0001D578
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0001E590 File Offset: 0x0001D590
		public StringFieldFormat StringFieldFormat
		{
			get
			{
				return this.m_StringFieldFormat;
			}
			set
			{
				this.m_StringFieldFormat = value;
			}
		}

		// Token: 0x04001027 RID: 4135
		private StringFieldFormat m_StringFieldFormat = null;
	}
}
