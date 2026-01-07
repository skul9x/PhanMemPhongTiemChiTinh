using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200007B RID: 123
	public class RestoreMdiChildFormEventArgs : EventArgs
	{
		// Token: 0x060010AB RID: 4267 RVA: 0x00063C97 File Offset: 0x00061E97
		internal RestoreMdiChildFormEventArgs(UIMdiChildTab tab)
		{
			this.a = tab;
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x00063CA6 File Offset: 0x00061EA6
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x00063CAE File Offset: 0x00061EAE
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x00063CB6 File Offset: 0x00061EB6
		public Form Form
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

		// Token: 0x04000626 RID: 1574
		private UIMdiChildTab a;

		// Token: 0x04000627 RID: 1575
		private Form a;
	}
}
