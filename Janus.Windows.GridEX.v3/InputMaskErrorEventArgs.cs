using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014F RID: 335
	public class InputMaskErrorEventArgs
	{
		// Token: 0x06001976 RID: 6518 RVA: 0x0009A8D0 File Offset: 0x00098AD0
		internal InputMaskErrorEventArgs(GridEXColumn column, string text, InputMaskErrorAction action)
		{
			this.a = action;
			this.a = text;
			this.a = column;
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x0009A8ED File Offset: 0x00098AED
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x0009A8F5 File Offset: 0x00098AF5
		// (set) Token: 0x06001979 RID: 6521 RVA: 0x0009A8FD File Offset: 0x00098AFD
		public string Text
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

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x0009A906 File Offset: 0x00098B06
		// (set) Token: 0x0600197B RID: 6523 RVA: 0x0009A90E File Offset: 0x00098B0E
		public InputMaskErrorAction Action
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

		// Token: 0x04000AA3 RID: 2723
		private InputMaskErrorAction a;

		// Token: 0x04000AA4 RID: 2724
		private readonly GridEXColumn a;

		// Token: 0x04000AA5 RID: 2725
		private string a;
	}
}
