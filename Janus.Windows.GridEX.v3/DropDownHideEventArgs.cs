using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014A RID: 330
	public class DropDownHideEventArgs : EventArgs
	{
		// Token: 0x0600195F RID: 6495 RVA: 0x0009A7B6 File Offset: 0x000989B6
		internal DropDownHideEventArgs(GridEXColumn column, bool valueSelected)
		{
			this.a = column;
			this.a = valueSelected;
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x0009A7CC File Offset: 0x000989CC
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x0009A7D4 File Offset: 0x000989D4
		public bool ValueSelected
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A8E RID: 2702
		private readonly GridEXColumn a;

		// Token: 0x04000A8F RID: 2703
		private readonly bool a;
	}
}
