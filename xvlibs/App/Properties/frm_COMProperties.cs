using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace App.Properties
{
	// Token: 0x0200003C RID: 60
	public partial class frm_COMProperties : Form
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600015C RID: 348 RVA: 0x0000B280 File Offset: 0x00009480
		// (remove) Token: 0x0600015D RID: 349 RVA: 0x0000B2BC File Offset: 0x000094BC
		public event frm_COMProperties.OnOpenCOM _OnOpenCOM;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600015E RID: 350 RVA: 0x0000B2F8 File Offset: 0x000094F8
		// (remove) Token: 0x0600015F RID: 351 RVA: 0x0000B334 File Offset: 0x00009534
		public event frm_COMProperties.OnCloseCOM _OnCloseCOM;

		// Token: 0x06000160 RID: 352 RVA: 0x0000B370 File Offset: 0x00009570
		public frm_COMProperties(string _FolderPath, object _property)
		{
			this.InitializeComponent();
			this._FolderPath = _FolderPath;
			this._property = _property;
			base.Load += this.frm_COMProperties_Load;
			base.FormClosing += this.frm_COMProperties_FormClosing;
			base.KeyDown += this.frm_COMProperties_KeyDown;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B3F0 File Offset: 0x000095F0
		private void frm_COMProperties_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel_Click(this.cmdCancel, new EventArgs());
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000B421 File Offset: 0x00009621
		private void frm_COMProperties_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000B424 File Offset: 0x00009624
		private void frm_COMProperties_Load(object sender, EventArgs e)
		{
			this.grdProperties.SelectedObject = this._property;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000B43C File Offset: 0x0000963C
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(this._property);
			base.DialogResult = DialogResult.OK;
			if (((GCOMProperty)this._property).hasGCOM)
			{
				this._OnOpenCOM();
			}
			else
			{
				this._OnCloseCOM();
			}
			base.Close();
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000B496 File Offset: 0x00009696
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000B4A0 File Offset: 0x000096A0
		private void cmdOpenCom_Click(object sender, EventArgs e)
		{
			this._OnOpenCOM();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000B4AF File Offset: 0x000096AF
		private void cmdCloseCom_Click(object sender, EventArgs e)
		{
			this._OnCloseCOM();
		}

		// Token: 0x04000173 RID: 371
		private string _FolderPath = "";

		// Token: 0x04000174 RID: 372
		private object _property = null;

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x0600016B RID: 363
		public delegate void OnOpenCOM();

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x0600016F RID: 367
		public delegate void OnCloseCOM();
	}
}
