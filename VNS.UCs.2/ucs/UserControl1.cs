using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace UCs
{
	// Token: 0x0200002B RID: 43
	public class UserControl1 : UserControl
	{
		// Token: 0x060002EB RID: 747 RVA: 0x00012F39 File Offset: 0x00011139
		public UserControl1()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00012F54 File Offset: 0x00011154
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00012F8C File Offset: 0x0001118C
		private void InitializeComponent()
		{
			this.components = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x04000138 RID: 312
		private IContainer components = null;
	}
}
