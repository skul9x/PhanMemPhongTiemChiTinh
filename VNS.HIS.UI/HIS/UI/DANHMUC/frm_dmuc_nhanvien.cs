using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000105 RID: 261
	public partial class frm_dmuc_nhanvien : Form
	{
		// Token: 0x06001B6A RID: 7018 RVA: 0x00361D40 File Offset: 0x0035FF40
		public frm_dmuc_nhanvien()
		{
			try
			{
				this.InitializeComponent();
				Utility.SetVisualStyle(this);
				base.KeyDown += this.frm_dmuc_nhanvien_KeyDown;
				this.grdStaffList.ApplyingFilter += this.grdStaffList_ApplyingFilter;
				this.grdStaffList.SelectionChanged += this.grdStaffList_SelectionChanged;
				this.grdStaffList.FilterApplied += this.grdStaffList_FilterApplied;
				this.m_dtStaffType = THU_VIEN_CHUNG.LayDulieuDanhmucChung("LOAINHANVIEN", true);
				this.grdStaffList.CellValueChanged += this.grdStaffList_CellValueChanged;
				this.grdStaffList.UpdatingCell += this.grdStaffList_UpdatingCell;
				this.grdStaffList.CellUpdated += this.grdStaffList_CellUpdated;
			}
			catch
			{
			}
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x00361E6C File Offset: 0x0036006C
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x00361E78 File Offset: 0x00360078
		private void frm_dmuc_nhanvien_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitData();
				this.Timkiemdulieu();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00361ECC File Offset: 0x003600CC
		private void frm_dmuc_nhanvien_KeyDown(object sender, KeyEventArgs e)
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
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00361F90 File Offset: 0x00360190
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = (this.grdStaffList.RowCount > 0 && this.grdStaffList.CurrentRow.RowType == RowType.Record);
				this.cmdDelete.Enabled = (this.grdStaffList.RowCount > 0 && this.grdStaffList.CurrentRow.RowType == RowType.Record);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0036201C File Offset: 0x0036021C
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.Timkiemdulieu();
			this.ModifyCommand();
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00362030 File Offset: 0x00360230
		private bool IsValidData4Delete()
		{
			bool result;
			try
			{
				this.v_StaffList_Id = Utility.Int32Dbnull(this.grdStaffList.GetValue(DmucNhanvien.Columns.IdNhanvien), -1);
				SqlQuery sqlQuery = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdBacsiChidinh).IsEqualTo(this.v_StaffList_Id);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Nhân viên này đã được sử dụng nên bạn không thể xóa");
					result = false;
				}
				else
				{
					sqlQuery = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdBacsiChidinh).IsEqualTo(this.v_StaffList_Id);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Nhân viên này đã được sử dụng nên bạn không thể xóa");
						result = false;
					}
					else
					{
						sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdBacsikham).IsEqualTo(this.v_StaffList_Id);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Nhân viên này đã được sử dụng nên bạn không thể xóa");
							result = false;
						}
						else
						{
							sqlQuery = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdNhanvienThanhtoan).IsEqualTo(this.v_StaffList_Id);
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Nhân viên này đã được sử dụng nên bạn không thể xóa");
								result = false;
							}
							else
							{
								result = true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x003621B8 File Offset: 0x003603B8
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidData4Delete())
				{
					foreach (GridEXRow gridEXRow in this.grdStaffList.GetCheckedRows())
					{
						this.v_StaffList_Id = Utility.Int32Dbnull(gridEXRow.Cells[DmucNhanvien.Columns.IdNhanvien].Value, -1);
						string text = dmucnhanvien_busrule.Delete(this.v_StaffList_Id);
						if (text == string.Empty)
						{
							gridEXRow.Delete();
						}
						else
						{
							Utility.ShowMsg(text);
						}
					}
					this.ModifyCommand();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00362294 File Offset: 0x00360494
		private void grdStaffList_SelectionChanged(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdStaffList))
			{
				if (this.grdStaffList.CurrentRow != null)
				{
					this.v_StaffList_Id = Utility.Int32Dbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.IdNhanvien].Value, -1);
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00362300 File Offset: 0x00360500
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_nhanvien
			{
				em_Action = action.Insert,
				p_dtStaffList = this.m_dtStaffList
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00362338 File Offset: 0x00360538
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdStaffList))
			{
				if (this.v_StaffList_Id > -1)
				{
					new frm_themmoi_nhanvien
					{
						em_Action = action.Update,
						txtID = 
						{
							Text = this.v_StaffList_Id.ToString()
						},
						UserName = Utility.sDbnull(this.grdStaffList.GetValue("user_name")),
						p_dtStaffList = this.m_dtStaffList
					}.ShowDialog();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x003623C0 File Offset: 0x003605C0
		private void InitData()
		{
			try
			{
				this.m_dtDepartment = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", -1);
				DataBinding.BindDataCombox(this.cboStaffType, this.m_dtStaffType, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "--- Chọn kiểu nhân viên---", true);
				DataBinding.BindDataCombox(this.cboParent, this.m_dtDepartment, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "--- Khoa phòng---", true);
			}
			catch
			{
			}
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00362440 File Offset: 0x00360640
		private void Timkiemdulieu()
		{
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucNhanvien.Schema);
				if (Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1) != -1)
				{
					if (sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucNhanvien.Columns.IdPhong).IsEqualTo(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1));
					}
					else
					{
						sqlQuery.And(VDmucNhanvien.Columns.IdPhong).IsEqualTo(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1));
					}
				}
				if (Utility.Int32Dbnull(this.cboParent.SelectedValue, -1) != -1)
				{
					if (sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucNhanvien.Columns.IdKhoa).IsEqualTo(Utility.Int32Dbnull(this.cboParent.SelectedValue, -1));
					}
					else
					{
						sqlQuery.And(VDmucNhanvien.Columns.IdKhoa).IsEqualTo(Utility.Int32Dbnull(this.cboParent.SelectedValue, -1));
					}
				}
				if (Utility.sDbnull(this.cboStaffType.SelectedValue, "-1") != "-1")
				{
					if (sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucNhanvien.Columns.MaLoainhanvien).IsEqualTo(Utility.sDbnull(this.cboStaffType.SelectedValue, "-1"));
					}
					else
					{
						sqlQuery.And(VDmucNhanvien.Columns.MaLoainhanvien).IsEqualTo(Utility.sDbnull(this.cboStaffType.SelectedValue, "-1"));
					}
				}
				if (this.chknoUID.Checked)
				{
					if (sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucNhanvien.Columns.UserName).IsEqualTo("");
					}
					else
					{
						sqlQuery.And(VDmucNhanvien.Columns.UserName).IsEqualTo("");
					}
				}
				else if (sqlQuery.HasWhere)
				{
					sqlQuery.Where(VDmucNhanvien.Columns.UserName).IsNotEqualTo("");
				}
				else
				{
					sqlQuery.And(VDmucNhanvien.Columns.UserName).IsNotEqualTo("");
				}
				this.m_dtStaffList = sqlQuery.ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdStaffList, this.m_dtStaffList, true, true, "", "");
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x003626D4 File Offset: 0x003608D4
		private void grdStaffList_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x003626E0 File Offset: 0x003608E0
		private void cboParent_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.Int32Dbnull(this.cboParent.SelectedValue, -1), -1);
				DataBinding.BindDataCombox(this.cboDepartment, dataTable, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn phòng---", true);
			}
			catch
			{
			}
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00362744 File Offset: 0x00360944
		private void grdStaffList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x0036274E File Offset: 0x0036094E
		private void cmdReportAsUser_Click(object sender, EventArgs e)
		{
			this.ReportAsUserName();
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00362758 File Offset: 0x00360958
		private void ReportAsUserName()
		{
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x0036275B File Offset: 0x0036095B
		private void cmdGanSysTrinhKy_Click(object sender, EventArgs e)
		{
			this.ReportAsUserName();
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00362765 File Offset: 0x00360965
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00362770 File Offset: 0x00360970
		private void grdStaffList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdStaffList.UpdateData();
				this.grdStaffList.Refresh();
				this.m_dtStaffList.AcceptChanges();
				int num = new Update(DmucNhanvien.Schema).Set(DmucNhanvien.Columns.TenNhanvien).EqualTo(Utility.sDbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.TenNhanvien].Value, "")).Set(DmucNhanvien.Columns.MaNhanvien).EqualTo(Utility.sDbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.MaNhanvien].Value, "")).Set(DmucNhanvien.Columns.MotaThem).EqualTo(Utility.sDbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.MotaThem].Value, "")).Set(DmucNhanvien.Columns.TrangThai).EqualTo(Utility.Int16Dbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.TrangThai].Value)).Where(DmucNhanvien.Columns.IdNhanvien).IsEqualTo(Utility.Int32Dbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.IdNhanvien].Value, -1)).Execute();
				if (num > 0)
				{
					this.grdStaffList.UpdateData();
					this.grdStaffList.Refresh();
					this.m_dtStaffList.AcceptChanges();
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

		// Token: 0x06001B7F RID: 7039 RVA: 0x00362938 File Offset: 0x00360B38
		private void grdStaffList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				object obj = new object();
				if (e.Column.Key == DmucNhanvien.Columns.MaNhanvien)
				{
					obj = e.Value;
					SqlQuery sqlQuery = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.MaNhanvien).IsEqualTo(Utility.sDbnull(obj)).And(DmucNhanvien.Columns.IdNhanvien).IsNotEqualTo(Utility.Int32Dbnull(this.grdStaffList.CurrentRow.Cells[DmucNhanvien.Columns.MaNhanvien].Value, -1));
					if (string.IsNullOrEmpty(obj.ToString().Trim()))
					{
						e.Cancel = true;
						Utility.ShowMsg("Mã nhân viên không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
					}
					if (sqlQuery.GetRecordCount() > 0)
					{
						e.Cancel = true;
						Utility.ShowMsg("Đã tồn tại mã nhân viên", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
					}
				}
				else if (e.Column.Key == DmucNhanvien.Columns.TenNhanvien)
				{
					obj = e.Value;
					if (string.IsNullOrEmpty(obj.ToString().Trim()))
					{
						e.Cancel = true;
						Utility.ShowMsg("Tên nhân viên không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00362AB8 File Offset: 0x00360CB8
		private void grdStaffList_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00362ABC File Offset: 0x00360CBC
		private void grdStaffList_DoubleClick(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdStaffList))
			{
				if (this.v_StaffList_Id > -1)
				{
					new frm_themmoi_nhanvien
					{
						em_Action = action.Update,
						txtID = 
						{
							Text = this.v_StaffList_Id.ToString()
						},
						UserName = Utility.sDbnull(this.grdStaffList.GetValue("user_name")),
						p_dtStaffList = this.m_dtStaffList
					}.ShowDialog();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x04002CED RID: 11501
		private DataTable m_dtStaffList = new DataTable();

		// Token: 0x04002CEE RID: 11502
		private DataTable m_dtStaffType = new DataTable();

		// Token: 0x04002CEF RID: 11503
		private DataTable m_dtRank = new DataTable();

		// Token: 0x04002CF0 RID: 11504
		private int v_StaffList_Id = -1;

		// Token: 0x04002CF1 RID: 11505
		private DataTable m_dtDepartment = new DataTable();
	}
}
