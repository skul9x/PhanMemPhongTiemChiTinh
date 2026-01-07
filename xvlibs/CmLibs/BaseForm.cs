using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CmLibs
{
	// Token: 0x02000002 RID: 2
	public partial class BaseForm : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public BaseForm()
		{
			this.VietBaInitialize();
			this.Text = this.Text + "-" + globalVariables.Branch_Name + "-VietBaIT JSC";
			base.KeyPreview = true;
			base.KeyDown += this.BaseForm_KeyDown;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000002B4
		private void BaseForm_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && !base.ActiveControl.Name.ToUpper().Equals("LSTDRUGTIP"))
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002110 File Offset: 0x00000310
		private void VietBaInitialize()
		{
			this.AssName = base.GetType().Assembly.ManifestModule.Name;
			if (globalVariables.SqlConn != null)
			{
			}
		}

		// Token: 0x04000001 RID: 1
		public string AssName = "";
	}
}
