using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000110 RID: 272
	public partial class frm_dmuc_noiKCBBD : Form
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x0037ACA4 File Offset: 0x00378EA4
		public frm_dmuc_noiKCBBD()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			this.grdInsClinic.SelectionChanged += this.grdInsClinic_SelectionChanged;
			this.grdInsClinic.ApplyingFilter += this.grdInsClinic_ApplyingFilter;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x0037AD13 File Offset: 0x00378F13
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x0037AD1D File Offset: 0x00378F1D
		private void IntialData()
		{
			DataBinding.BindDataCombox(this.cboDieaseType, globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.LoaiDiachinhColumn + "=0").CopyToDataTable<DataRow>(), DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh);
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0037AD54 File Offset: 0x00378F54
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = (this.grdInsClinic.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdInsClinic.RowCount > 0);
				if (this.grdInsClinic.RowCount > 0)
				{
					this.cmdEdit.Enabled = (this.grdInsClinic.RowCount > 0 && this.grdInsClinic.CurrentRow.RowType == RowType.Record);
					this.cmdDelete.Enabled = (this.grdInsClinic.RowCount > 0 && this.grdInsClinic.CurrentRow.RowType == RowType.Record);
				}
				this.toolStripButton2.Enabled = (this.grdInsClinic.RowCount > 0 && this.grdInsClinic.CurrentRow.RowType == RowType.Record);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x0037AE5C File Offset: 0x0037905C
		private void MethodSearch()
		{
			SqlQuery sqlQuery = new Select().From(DmucNoiKCBBD.Schema);
			string text = "";
			if (!string.IsNullOrEmpty(this.txtClinicCode.Text))
			{
				if (Utility.DoTrim(text) == "")
				{
					text = DmucNoiKCBBD.Columns.MaKcbbd + "='" + Utility.DoTrim(this.txtClinicCode.Text) + "'";
				}
			}
			if (!string.IsNullOrEmpty(this.txtClinicName.Text) && Utility.DoTrim(text) != "")
			{
				sqlQuery.And(DmucNoiKCBBD.Columns.TenKcbbd).Like("%" + this.txtClinicName.Text + "%");
				if (Utility.DoTrim(text) == "")
				{
					text = DmucNoiKCBBD.Columns.TenKcbbd + " like %" + this.txtClinicName.Text + "%";
				}
				else
				{
					text = string.Concat(new string[]
					{
						" AND ",
						DmucNoiKCBBD.Columns.TenKcbbd,
						" like %",
						this.txtClinicName.Text,
						"%"
					});
				}
			}
			if (this.cboDieaseType.SelectedIndex > 0)
			{
				sqlQuery.And(DmucNoiKCBBD.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.cboDieaseType.SelectedValue, ""));
				if (Utility.DoTrim(text) == "")
				{
					text = DmucNoiKCBBD.Columns.MaDiachinh + " ='" + Utility.sDbnull(this.cboDieaseType.SelectedValue, "") + "'";
				}
				else
				{
					text = string.Concat(new string[]
					{
						" AND ",
						DmucNoiKCBBD.Columns.MaDiachinh,
						" ='",
						Utility.sDbnull(this.cboDieaseType.SelectedValue, ""),
						"'"
					});
				}
			}
			if (Utility.DoTrim(text) == "")
			{
				text = "1=1";
			}
			globalVariables.gv_dtDmucNoiKCBBD.DefaultView.RowFilter = text;
			Utility.SetDataSourceForDataGridEx(this.grdInsClinic, globalVariables.gv_dtDmucNoiKCBBD, true, true, text, DmucNoiKCBBD.TenKcbbdColumn.ColumnName);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x0037B0B9 File Offset: 0x003792B9
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.MethodSearch();
			this.ModifyCommand();
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x0037B0CA File Offset: 0x003792CA
		private void frm_dmuc_noiKCBBD_Load(object sender, EventArgs e)
		{
			this.IntialData();
			this.MethodSearch();
			this.ModifyCommand();
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0037B0E4 File Offset: 0x003792E4
		private void frm_dmuc_noiKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.toolStripButton2.PerformClick();
			}
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0037B1C4 File Offset: 0x003793C4
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_themmoi_noiKCBBD
				{
					grdList = this.grdInsClinic,
					em_Action = action.Insert
				}.ShowDialog();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0037B20C File Offset: 0x0037940C
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdInsClinic.CurrentRow != null && this.grdInsClinic.CurrentRow.RowType == RowType.Record)
				{
					this.v_ClinicID = Utility.Int32Dbnull(this.grdInsClinic.CurrentRow.Cells[DmucNoiKCBBD.Columns.IdKcbbd].Value, -1);
					new frm_themmoi_noiKCBBD
					{
						grdList = this.grdInsClinic,
						txtClinic_ID = 
						{
							Text = this.v_ClinicID.ToString()
						},
						em_Action = action.Update
					}.ShowDialog();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0037B2C8 File Offset: 0x003794C8
		private void grdInsClinic_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdInsClinic.CurrentRow != null)
				{
					this.v_ClinicID = Utility.Int32Dbnull(this.grdInsClinic.CurrentRow.Cells[DmucNoiKCBBD.Columns.IdKcbbd].Value, -1);
				}
				this.ModifyCommand();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0037B33C File Offset: 0x0037953C
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.grdInsClinic.CurrentRow != null && this.grdInsClinic.CurrentRow.RowType == RowType.Record)
			{
				string val = Utility.sDbnull(this.grdInsClinic.GetValue(DmucNoiKCBBD.Columns.MaKcbbd), "");
				string arg = Utility.sDbnull(this.grdInsClinic.GetValue(DmucNoiKCBBD.Columns.TenKcbbd), "");
				SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaKcbbd).IsEqualTo(val);
				if (sqlQuery.GetRecordCount() > 0)
				{
					string message = string.Format("Hiện tại {0} đã được dùng trong phần thông tin bệnh nhân,Bạn không thể xóa", arg);
					Utility.ShowMsg(message, "Thông báo", MessageBoxIcon.Exclamation);
					this.grdInsClinic.Focus();
				}
				else if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn hay không", "Thông báo", true))
				{
					int num = new Delete().From(DmucNoiKCBBD.Schema).Where(DmucNoiKCBBD.Columns.IdKcbbd).IsEqualTo(this.v_ClinicID).Execute();
					if (num > 0)
					{
						this.grdInsClinic.CurrentRow.Delete();
						this.grdInsClinic.UpdateData();
						this.grdInsClinic.Refresh();
						Utility.ShowMsg("Bạn xóa thông tin bệnh đang chọn thành công", "Thông báo");
					}
					else
					{
						Utility.ShowMsg("Có lỗi trong khi xóa thông tin bệnh", "Thông báo");
					}
				}
			}
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x0037B4BB File Offset: 0x003796BB
		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.txtClinicName.Clear();
			this.txtClinicCode.Clear();
			this.cboDieaseType.SelectedIndex = 0;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0037B4E3 File Offset: 0x003796E3
		private void grdInsClinic_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x0037B4ED File Offset: 0x003796ED
		private void toolStripButton2_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0037B4FC File Offset: 0x003796FC
		private void grdInsClinic_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x04002E7C RID: 11900
		private int v_ClinicID = -1;
	}
}
