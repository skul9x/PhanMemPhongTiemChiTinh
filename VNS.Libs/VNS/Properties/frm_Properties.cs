using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x0200006A RID: 106
	public partial class frm_Properties : Form
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0001BCFC File Offset: 0x00019EFC
		public frm_Properties(object _property)
		{
			this.InitializeComponent();
			this._property = _property;
			base.Load += this.frm_Properties_Load;
			base.FormClosing += this.frm_Properties_FormClosing;
			base.KeyDown += this.frm_Properties_KeyDown;
			this.grdProperties.PropertyValueChanged += this.grdProperties_PropertyValueChanged;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0001BD7F File Offset: 0x00019F7F
		private void grdProperties_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0001BD84 File Offset: 0x00019F84
		private void frm_Properties_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel_Click(this.cmdCancel, new EventArgs());
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001BDB5 File Offset: 0x00019FB5
		private void frm_Properties_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001BDB8 File Offset: 0x00019FB8
		private void frm_Properties_Load(object sender, EventArgs e)
		{
			this.grdProperties.SelectedObject = this._property;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001BDCD File Offset: 0x00019FCD
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(this._property);
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001BDEB File Offset: 0x00019FEB
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x04000298 RID: 664
		private object _property = null;
	}
}
