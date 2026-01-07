using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.Libs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F8 RID: 248
	public partial class frm_QuickSearchDiseases : Form
	{
		// Token: 0x06001A51 RID: 6737 RVA: 0x0033FFA4 File Offset: 0x0033E1A4
		public frm_QuickSearchDiseases()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.InitEvents();
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00340020 File Offset: 0x0033E220
		private void InitEvents()
		{
			this.grdSearch.KeyDown += this.grdSearch_KeyDown;
			this.grdSearch.MouseDoubleClick += this.grdSearch_MouseDoubleClick;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdAccept.Click += this.cmdAccept_Click;
			base.Load += this.frm_QuickSearchDiseases_Load;
			base.KeyDown += this.frm_QuickSearchDiseases_KeyDown;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x003400B4 File Offset: 0x0033E2B4
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x003400C0 File Offset: 0x0033E2C0
		private void frm_QuickSearchDiseases_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose.PerformClick();
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00340107 File Offset: 0x0033E307
		private void frm_QuickSearchDiseases_Load(object sender, EventArgs e)
		{
			this.BindData();
			this.ModifyCommand();
			this.grdSearch.Focus();
			this.grdSearch.MoveFirst();
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x00340130 File Offset: 0x0033E330
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdSearch))
			{
				this.v_DiseasesCode = Utility.sDbnull(this.grdSearch.CurrentRow.Cells["ma_benh"].Value, "");
				if (!string.IsNullOrEmpty(this.v_DiseasesCode))
				{
					this.v_Disease_Id = Utility.Int32Dbnull(this.grdSearch.CurrentRow.Cells["id_benh"].Value, -1);
					this.m_blnCancel = true;
					base.Close();
				}
			}
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x003401D4 File Offset: 0x0033E3D4
		private void grdSearch_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			try
			{
				this.cmdAccept.PerformClick();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x00340208 File Offset: 0x0033E408
		private void grdSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.grdSearch.Focused)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.cmdAccept.PerformClick();
				}
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x00340248 File Offset: 0x0033E448
		private void BindData()
		{
			this.dt_DiseaseInfo = globalVariables.gv_dtDmucBenh;
			if (this.DiseaseType_ID != -1)
			{
				this._rowFilter = "id_loaibenh=" + this.DiseaseType_ID;
			}
			this.dt_DiseaseInfo.DefaultView.RowFilter = this._rowFilter;
			this.grdSearch.DataSource = this.dt_DiseaseInfo.DefaultView;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x003402B9 File Offset: 0x0033E4B9
		private void ModifyCommand()
		{
			this.cmdAccept.Enabled = (this.grdSearch.RowCount > 0);
		}

		// Token: 0x04002B07 RID: 11015
		public DataTable p_dtDiseases = new DataTable();

		// Token: 0x04002B08 RID: 11016
		private DataTable dt_DiseaseInfo = new DataTable();

		// Token: 0x04002B09 RID: 11017
		private string _rowFilter = "1=1";

		// Token: 0x04002B0A RID: 11018
		public bool m_blnCancel = false;

		// Token: 0x04002B0B RID: 11019
		public string v_DiseasesCode = "";

		// Token: 0x04002B0C RID: 11020
		public int v_Disease_Id = -1;

		// Token: 0x04002B0D RID: 11021
		public int DiseaseType_ID = -1;
	}
}
