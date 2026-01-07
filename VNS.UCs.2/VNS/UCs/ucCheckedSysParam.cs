using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace VNS.UCs
{
	// Token: 0x0200001F RID: 31
	public class ucCheckedSysParam : UserControl
	{
		// Token: 0x0600029A RID: 666 RVA: 0x00010A0D File Offset: 0x0000EC0D
		public ucCheckedSysParam()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00010A28 File Offset: 0x0000EC28
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00010A60 File Offset: 0x0000EC60
		private void InitializeComponent()
		{
			this.components = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x0400010C RID: 268
		private IContainer components = null;
	}
}
