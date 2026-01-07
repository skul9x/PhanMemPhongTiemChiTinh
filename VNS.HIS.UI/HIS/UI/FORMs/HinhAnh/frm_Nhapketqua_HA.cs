using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Dock;
using RicherTextBox;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.HinhAnh
{
	// Token: 0x020000B7 RID: 183
	public partial class frm_Nhapketqua_HA : Form
	{
		// Token: 0x06000F4B RID: 3915 RVA: 0x001DD528 File Offset: 0x001DB728
		public frm_Nhapketqua_HA()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x001DD562 File Offset: 0x001DB762
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x001DD56C File Offset: 0x001DB76C
		private void frm_Nhapketqua_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x001DD56F File Offset: 0x001DB76F
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.KetQua = this.txtsDesc.Rtf;
			this.b_Cancel = true;
			base.Close();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x001DD594 File Offset: 0x001DB794
		private void frm_Nhapketqua_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x001DD5BF File Offset: 0x001DB7BF
		private void uiGroupBox1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040019CA RID: 6602
		public bool b_Cancel = false;

		// Token: 0x040019CB RID: 6603
		public string KetQua = "";
	}
}
