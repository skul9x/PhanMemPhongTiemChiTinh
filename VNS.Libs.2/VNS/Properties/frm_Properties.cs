using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x02000004 RID: 4
	public partial class frm_Properties : Form
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002C98 File Offset: 0x00000E98
		public frm_Properties(object _property)
		{
			this.InitializeComponent();
			this._property = _property;
			base.Load += this.frm_Properties_Load;
			base.FormClosing += this.frm_Properties_FormClosing;
			base.KeyDown += this.frm_Properties_KeyDown;
			this.grdProperties.PropertyValueChanged += this.grdProperties_PropertyValueChanged;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002D1B File Offset: 0x00000F1B
		private void grdProperties_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D20 File Offset: 0x00000F20
		private void frm_Properties_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel_Click(this.cmdCancel, new EventArgs());
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D51 File Offset: 0x00000F51
		private void frm_Properties_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002D54 File Offset: 0x00000F54
		private void frm_Properties_Load(object sender, EventArgs e)
		{
			this.grdProperties.SelectedObject = this._property;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D69 File Offset: 0x00000F69
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(this._property);
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D87 File Offset: 0x00000F87
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x0400000A RID: 10
		private object _property = null;
	}
}
