using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace App.Properties
{
	// Token: 0x0200003F RID: 63
	public partial class frm_Properties : Form
	{
		// Token: 0x06000172 RID: 370 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		public frm_Properties(string _FolderPath, object _property)
		{
			this.InitializeComponent();
			this._FolderPath = _FolderPath;
			this._property = _property;
			base.Load += this.frm_Properties_Load;
			base.FormClosing += this.frm_Properties_FormClosing;
			base.KeyDown += this.frm_Properties_KeyDown;
			this.grdProperties.PropertyValueChanged += this.grdProperties_PropertyValueChanged;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000BA69 File Offset: 0x00009C69
		private void grdProperties_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000BA6C File Offset: 0x00009C6C
		private void frm_Properties_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel_Click(this.cmdCancel, new EventArgs());
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000BA9D File Offset: 0x00009C9D
		private void frm_Properties_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		private void frm_Properties_Load(object sender, EventArgs e)
		{
			this.grdProperties.SelectedObject = this._property;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000BAB5 File Offset: 0x00009CB5
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(this._property);
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000BAD3 File Offset: 0x00009CD3
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0400017D RID: 381
		private string _FolderPath = "";

		// Token: 0x0400017E RID: 382
		private object _property = null;
	}
}
