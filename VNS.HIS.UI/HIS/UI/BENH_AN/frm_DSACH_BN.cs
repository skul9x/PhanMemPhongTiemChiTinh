using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.BENH_AN
{
	// Token: 0x0200005E RID: 94
	public partial class frm_DSACH_BN : Form
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x000E3FB4 File Offset: 0x000E21B4
		public frm_DSACH_BN()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000E4004 File Offset: 0x000E2204
		private void frm_DSACH_BN_Load(object sender, EventArgs e)
		{
			try
			{
				this.grdPatient.DataSource = this.dtPatient;
				this.grdPatient.ColumnAutoSizeMode = ColumnAutoSizeMode.AllCellsAndHeader;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình load thông tin bệnh nhân");
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000E4058 File Offset: 0x000E2258
		private void grdPatient_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					this.MaLuotkham = Utility.sDbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, "");
					this.IdBenhnhan = Utility.sDbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value, "");
					this.Lan_Vao_Vien_Thu = this.grdPatient.CurrentRow.RowIndex + 1;
					this.has_Cancel = false;
					base.Close();
				}
				else if (e.KeyCode == Keys.Escape)
				{
					base.Close();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chọn bệnh nhân");
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000E4144 File Offset: 0x000E2344
		private void grdPatient_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.MaLuotkham = Utility.sDbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, "");
				this.IdBenhnhan = Utility.sDbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value, "");
				this.Lan_Vao_Vien_Thu = this.grdPatient.CurrentRow.RowIndex + 1;
				this.has_Cancel = false;
				base.Close();
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chọn bệnh nhân");
			}
		}

		// Token: 0x04000C00 RID: 3072
		public string IdBenhnhan = "";

		// Token: 0x04000C01 RID: 3073
		public string MaLuotkham = "";

		// Token: 0x04000C02 RID: 3074
		public bool has_Cancel = true;

		// Token: 0x04000C03 RID: 3075
		public int DepartmentId = -1;

		// Token: 0x04000C04 RID: 3076
		public int Lan_Vao_Vien_Thu;

		// Token: 0x04000C05 RID: 3077
		public DataTable dtPatient;
	}
}
