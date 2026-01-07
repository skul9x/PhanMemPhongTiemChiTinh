using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000149 RID: 329
	public class InitCustomEditEventArgs : EventArgs
	{
		// Token: 0x06001957 RID: 6487 RVA: 0x0009A750 File Offset: 0x00098950
		internal InitCustomEditEventArgs(GridEXRow row, GridEXColumn column, GridEXFormatStyle style, object value, char editChar)
		{
			this.a = row;
			this.a = column;
			this.a = style;
			this.a = value;
			this.a = editChar;
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x0009A77D File Offset: 0x0009897D
		public char EditChar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x0009A785 File Offset: 0x00098985
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0009A78D File Offset: 0x0009898D
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x0009A795 File Offset: 0x00098995
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x0009A79D File Offset: 0x0009899D
		public Control EditControl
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

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x0009A7A6 File Offset: 0x000989A6
		public GridEXFormatStyle FormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x0009A7AE File Offset: 0x000989AE
		public object Value
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A88 RID: 2696
		private readonly char a;

		// Token: 0x04000A89 RID: 2697
		private readonly GridEXRow a;

		// Token: 0x04000A8A RID: 2698
		private readonly GridEXColumn a;

		// Token: 0x04000A8B RID: 2699
		private Control a;

		// Token: 0x04000A8C RID: 2700
		private readonly GridEXFormatStyle a;

		// Token: 0x04000A8D RID: 2701
		private readonly object a;
	}
}
