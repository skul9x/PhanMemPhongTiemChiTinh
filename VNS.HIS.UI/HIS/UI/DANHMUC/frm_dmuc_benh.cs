using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000112 RID: 274
	public partial class frm_dmuc_benh : Form
	{
		// Token: 0x06001C85 RID: 7301 RVA: 0x0037DB1C File Offset: 0x0037BD1C
		public frm_dmuc_benh()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			this.m_dtDiseaseType = new Select().From(DmucLoaibenh.Schema).ExecuteDataSet().Tables[0];
			this.grdDiease.ApplyingFilter += this.grdDiease_ApplyingFilter;
			this.grdDiease.SelectionChanged += this.grdDiease_SelectionChanged;
			this.grdDiease.FilterApplied += this.grdDiease_FilterApplied;
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x0037DBDE File Offset: 0x0037BDDE
		private void frm_dmuc_benh_Load(object sender, EventArgs e)
		{
			this.IntialData();
			this.SearchMethod();
			this.ModifyCommand();
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x0037DBF6 File Offset: 0x0037BDF6
		private void IntialData()
		{
			DataBinding.BindDataCombox(this.cboDieaseType, this.m_dtDiseaseType, DmucLoaibenh.Columns.MaLoaibenh, DmucLoaibenh.Columns.TenLoaibenh);
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x0037DC18 File Offset: 0x0037BE18
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = (this.grdDiease.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdDiease.RowCount > 0);
				this.cmdPrint.Enabled = (this.grdDiease.RowCount > 0);
				if (this.grdDiease.RowCount > 0)
				{
					this.cmdEdit.Enabled = (this.grdDiease.CurrentRow.RowType == RowType.Record);
					this.cmdDelete.Enabled = (this.grdDiease.CurrentRow.RowType == RowType.Record);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x0037DCE4 File Offset: 0x0037BEE4
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x0037DCF0 File Offset: 0x0037BEF0
		private void frm_dmuc_benh_KeyDown(object sender, KeyEventArgs e)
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
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x0037DDD0 File Offset: 0x0037BFD0
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_themmoi_benh
				{
					m_dtDisease = this.m_dtDiease,
					grdDiease = this.grdDiease,
					em_Action = action.Insert
				}.ShowDialog();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0037DE34 File Offset: 0x0037C034
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchMethod();
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0037DEEC File Offset: 0x0037C0EC
		private void SearchMethod()
		{
			try
			{
				EnumerableRowCollection<DataRow> source = from p in globalVariables.gv_dtDmucBenh.AsEnumerable()
				where (string.IsNullOrEmpty(this.txtDieaseName.Text) || p.Field(DmucBenh.Columns.TenBenh).Contains(this.txtDieaseName.Text)) && (string.IsNullOrEmpty(this.txtDieaseCode.Text) || p.Field(DmucBenh.Columns.MaBenh) == this.txtDieaseCode.Text) && (this.cboDieaseType.SelectedIndex <= 0 || p.Field(DmucBenh.Columns.MaLoaibenh) == Utility.sDbnull(this.cboDieaseType.SelectedValue, "-1"))
				select p;
				if (source.Count<DataRow>() > 0)
				{
					this.m_dtDiease = source.CopyToDataTable<DataRow>();
				}
				else
				{
					this.m_dtDiease = globalVariables.gv_dtDmucBenh.Clone();
				}
				Utility.SetDataSourceForDataGridEx(this.grdDiease, this.m_dtDiease, true, true, "", "");
				this.ModifyCommand();
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0037DF94 File Offset: 0x0037C194
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidDelete())
				{
					if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn  hay không", "Thông báo", true))
					{
						int num = new Delete().From(DmucBenh.Schema).Where(DmucBenh.Columns.IdBenh).IsEqualTo(this.v_Disease_Id).Execute();
						if (num > 0)
						{
							this.grdDiease.CurrentRow.Delete();
							this.grdDiease.UpdateData();
							this.grdDiease.Refresh();
							this.m_dtDiease.AcceptChanges();
							DataRow[] array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.IdBenh + "=" + this.v_Disease_Id.ToString());
							if (array.Length > 0)
							{
								globalVariables.gv_dtDmucBenh.Rows.Remove(array[0]);
							}
							globalVariables.gv_dtDmucBenh.AcceptChanges();
							Utility.ShowMsg("Bạn xóa thông tin bệnh đang chọn thành công", "Thông báo");
						}
						else
						{
							Utility.ShowMsg("Có lỗi trong khi xóa thông tin bệnh", "Thông báo");
						}
					}
					this.ModifyCommand();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0037E0E4 File Offset: 0x0037C2E4
		private bool isValidDelete()
		{
			SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema);
			SqlQuery sqlQuery2 = new Select().From(KcbChandoanKetluan.Schema);
			bool result;
			if (sqlQuery.Where(KcbChandoanKetluan.Columns.MabenhChinh).IsEqualTo(this.v_Disease_Id).GetRecordCount() > 0)
			{
				Utility.ShowMsg("ICD bạn đang chọn xóa đã được sử dụng nên bạn không thể xóa");
				result = false;
			}
			else if (sqlQuery2.Where(KcbChandoanKetluan.Columns.MabenhPhu).IsEqualTo(this.v_Disease_Id).GetRecordCount() > 0)
			{
				Utility.ShowMsg("ICD bạn đang chọn xóa đã được sử dụng nên bạn không thể xóa");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x0037E18C File Offset: 0x0037C38C
		private void grdDiease_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdDiease.CurrentRow != null && this.grdDiease.CurrentRow.RowType == RowType.Record)
				{
					this.v_Disease_Id = Utility.Int32Dbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.IdBenh].Value, -1);
				}
				this.ModifyCommand();
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0037E220 File Offset: 0x0037C420
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.v_Disease_Id > -1)
				{
					new frm_themmoi_benh
					{
						m_dtDisease = this.m_dtDiease,
						grdDiease = this.grdDiease,
						em_Action = action.Update,
						txtDiease_ID = 
						{
							Text = this.v_Disease_Id.ToString()
						}
					}.ShowDialog();
					this.ModifyCommand();
				}
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0037E2AC File Offset: 0x0037C4AC
		private void grdDiease_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x0037E2B6 File Offset: 0x0037C4B6
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0037E2C5 File Offset: 0x0037C4C5
		private void grdDiease_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x0037E2D0 File Offset: 0x0037C4D0
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdDiease.GetCheckedRows())
				{
					new Update(DmucBenh.Schema).Set(DmucBenh.Columns.MaLoaibenh).EqualTo(Utility.Int32Dbnull(this.cboDieaseType.SelectedValue, -1)).Where(DmucBenh.Columns.IdBenh).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucBenh.Columns.IdBenh].Value, -1)).Execute();
				}
				Utility.ShowMsg("Bạn thực hiện thành công");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0037E39C File Offset: 0x0037C59C
		private void grdDiease_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			object obj = new object();
			if (e.Column.Key == DmucBenh.Columns.MaBenh)
			{
				obj = e.Value;
				SqlQuery sqlQuery = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.MaBenh).IsEqualTo(Utility.sDbnull(obj)).And(DmucBenh.Columns.IdBenh).IsNotEqualTo(Utility.Int32Dbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.IdBenh].Value, -1));
				if (string.IsNullOrEmpty(obj.ToString().Trim()))
				{
					e.Cancel = true;
					Utility.ShowMsg("Mã bệnh không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Đã tồn tại mã bệnh", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
			}
			else if (e.Column.Key == DmucBenh.Columns.TenBenh)
			{
				obj = e.Value;
				if (string.IsNullOrEmpty(obj.ToString().Trim()))
				{
					e.Cancel = true;
					Utility.ShowMsg("Tên bệnh không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0037E4F4 File Offset: 0x0037C6F4
		private void grdDiease_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				int num = new Update(DmucBenh.Schema).Set(DmucBenh.Columns.TenBenh).EqualTo(Utility.sDbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.TenBenh].Value, "")).Set(DmucBenh.Columns.MaBenh).EqualTo(Utility.sDbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.MaBenh].Value, "")).Set(DmucBenh.Columns.MotaThem).EqualTo(Utility.sDbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.MotaThem].Value, "")).Where(DmucBenh.Columns.IdBenh).IsEqualTo(Utility.Int32Dbnull(this.grdDiease.CurrentRow.Cells[DmucBenh.Columns.IdBenh].Value, -1)).Execute();
				if (num > 0)
				{
					this.grdDiease.UpdateData();
					this.grdDiease.Refresh();
					this.m_dtDiease.AcceptChanges();
					Utility.ShowMsg("Bạn thực hiện cập nhập thông tin thành công");
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình cập nhập dữ liệu");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04002EAA RID: 11946
		private int v_Disease_Id = -1;

		// Token: 0x04002EAB RID: 11947
		private DataTable m_dtDiseaseType = new DataTable();

		// Token: 0x04002EAC RID: 11948
		private DataTable m_dtDiease = new DataTable();
	}
}
