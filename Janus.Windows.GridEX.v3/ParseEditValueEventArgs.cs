using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000151 RID: 337
	public class ParseEditValueEventArgs : EventArgs
	{
		// Token: 0x06001981 RID: 6529 RVA: 0x0009A955 File Offset: 0x00098B55
		internal ParseEditValueEventArgs(GridEXRow row, GridEXColumn column, object proposedValue, object value)
		{
			this.a = row;
			this.a = column;
			this.b = proposedValue;
			this.a = value;
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x0009A97A File Offset: 0x00098B7A
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x0009A982 File Offset: 0x00098B82
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x0009A98A File Offset: 0x00098B8A
		// (set) Token: 0x06001985 RID: 6533 RVA: 0x0009A992 File Offset: 0x00098B92
		public Exception ParseException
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

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001986 RID: 6534 RVA: 0x0009A99B File Offset: 0x00098B9B
		public object Value
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x0009A9A3 File Offset: 0x00098BA3
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x0009A9AB File Offset: 0x00098BAB
		public object ConvertedValue
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a = null;
				}
			}
		}

		// Token: 0x04000AA9 RID: 2729
		private readonly GridEXRow a;

		// Token: 0x04000AAA RID: 2730
		private readonly GridEXColumn a;

		// Token: 0x04000AAB RID: 2731
		private Exception a;

		// Token: 0x04000AAC RID: 2732
		private object a;

		// Token: 0x04000AAD RID: 2733
		private object b;
	}
}
