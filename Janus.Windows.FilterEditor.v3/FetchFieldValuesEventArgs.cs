using System;
using Janus.Data;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x0200000B RID: 11
	public class FetchFieldValuesEventArgs : EventArgs
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x0000550A File Offset: 0x0000370A
		internal FetchFieldValuesEventArgs(IJanusCondition condition)
		{
			this.a = condition;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005519 File Offset: 0x00003719
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005521 File Offset: 0x00003721
		public TriState HasValueList
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000552A File Offset: 0x0000372A
		public IJanusCondition FilterCondition
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00005532 File Offset: 0x00003732
		// (set) Token: 0x060000BD RID: 189 RVA: 0x0000553A File Offset: 0x0000373A
		public IJanusValueItemCollection ValueList
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0400005C RID: 92
		private TriState a;

		// Token: 0x0400005D RID: 93
		private IJanusCondition a;

		// Token: 0x0400005E RID: 94
		private IJanusValueItemCollection a;
	}
}
