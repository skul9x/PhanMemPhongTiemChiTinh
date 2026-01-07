using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000147 RID: 327
	public class EditingCellEventArgs : EventArgs
	{
		// Token: 0x06001951 RID: 6481 RVA: 0x0009A710 File Offset: 0x00098910
		internal EditingCellEventArgs(GridEXColumn column, object value)
		{
			this.a = column;
			this.a = value;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0009A726 File Offset: 0x00098926
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x0009A72E File Offset: 0x0009892E
		// (set) Token: 0x06001954 RID: 6484 RVA: 0x0009A736 File Offset: 0x00098936
		public bool Cancel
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

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x0009A73F File Offset: 0x0009893F
		// (set) Token: 0x06001956 RID: 6486 RVA: 0x0009A747 File Offset: 0x00098947
		public object Value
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

		// Token: 0x04000A82 RID: 2690
		private readonly GridEXColumn a;

		// Token: 0x04000A83 RID: 2691
		private bool a;

		// Token: 0x04000A84 RID: 2692
		private object a;
	}
}
