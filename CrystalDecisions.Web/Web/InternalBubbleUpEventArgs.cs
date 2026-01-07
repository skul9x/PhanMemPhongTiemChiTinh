using System;
using System.Collections;

namespace CrystalDecisions.Web
{
	// Token: 0x02000015 RID: 21
	public class InternalBubbleUpEventArgs : ViewerEventArgs
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000442A File Offset: 0x0000342A
		public InternalBubbleUpEventArgs()
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000443C File Offset: 0x0000343C
		public InternalBubbleUpEventArgs(Hashtable argumentTable)
		{
			this.m_ArgumentTable = argumentTable;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00004458 File Offset: 0x00003458
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00004470 File Offset: 0x00003470
		public Hashtable ArgumentTable
		{
			get
			{
				return this.m_ArgumentTable;
			}
			set
			{
				this.m_ArgumentTable = value;
			}
		}

		// Token: 0x040000A3 RID: 163
		protected Hashtable m_ArgumentTable = null;
	}
}
