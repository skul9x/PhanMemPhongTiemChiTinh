using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace UCs
{
	// Token: 0x02000015 RID: 21
	public class UserControl1 : UserControl
	{
		// Token: 0x06000136 RID: 310 RVA: 0x0000786C File Offset: 0x00005A6C
		public UserControl1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007888 File Offset: 0x00005A88
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000078BF File Offset: 0x00005ABF
		private void InitializeComponent()
		{
			this.components = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x04000077 RID: 119
		private IContainer components = null;
	}
}
