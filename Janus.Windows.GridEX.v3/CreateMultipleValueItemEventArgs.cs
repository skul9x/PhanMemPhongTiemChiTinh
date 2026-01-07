using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000154 RID: 340
	public class CreateMultipleValueItemEventArgs : EventArgs
	{
		// Token: 0x0600198C RID: 6540 RVA: 0x0009A9DD File Offset: 0x00098BDD
		internal CreateMultipleValueItemEventArgs(GridEXColumn column, object itemValue)
		{
			this.a = column;
			this.a = itemValue;
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600198D RID: 6541 RVA: 0x0009A9F3 File Offset: 0x00098BF3
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0009A9FB File Offset: 0x00098BFB
		// (set) Token: 0x0600198F RID: 6543 RVA: 0x0009AA03 File Offset: 0x00098C03
		public object ItemValue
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

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x0009AA0C File Offset: 0x00098C0C
		// (set) Token: 0x06001991 RID: 6545 RVA: 0x0009AA14 File Offset: 0x00098C14
		public object Item
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x04000AB3 RID: 2739
		private readonly GridEXColumn a;

		// Token: 0x04000AB4 RID: 2740
		private object a;

		// Token: 0x04000AB5 RID: 2741
		private object b;
	}
}
