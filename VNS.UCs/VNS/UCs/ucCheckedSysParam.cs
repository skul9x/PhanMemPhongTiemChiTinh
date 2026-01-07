using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace VNS.UCs
{
	// Token: 0x02000017 RID: 23
	public class ucCheckedSysParam : UserControl
	{
		// Token: 0x0600013A RID: 314 RVA: 0x000078F0 File Offset: 0x00005AF0
		public ucCheckedSysParam()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000790C File Offset: 0x00005B0C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007943 File Offset: 0x00005B43
		private void InitializeComponent()
		{
			this.components = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x04000078 RID: 120
		private IContainer components = null;
	}
}
