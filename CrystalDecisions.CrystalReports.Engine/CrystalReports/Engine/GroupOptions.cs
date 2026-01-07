using System;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200001F RID: 31
	[CLSCompliant(true)]
	public class GroupOptions : EngineObjectBase
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000042CC File Offset: 0x000032CC
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000042DF File Offset: 0x000032DF
		public virtual int Condition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000042E4 File Offset: 0x000032E4
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000042FC File Offset: 0x000032FC
		internal ISCRGroup RasGroup
		{
			get
			{
				return this.m_rasGroup;
			}
			set
			{
				if (this.m_rasGroup == null)
				{
					this.m_rasGroup = value;
				}
				else if (this.m_rasGroup != value)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x0400001E RID: 30
		private ISCRGroup m_rasGroup;
	}
}
