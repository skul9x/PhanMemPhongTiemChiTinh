using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000103 RID: 259
	public partial class frm_dmuc_dichvucls : Form
	{
		// Token: 0x06001B34 RID: 6964 RVA: 0x0035B0E4 File Offset: 0x003592E4
		public frm_dmuc_dichvucls()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.FilterApplied += this.grdList_FilterApplied;
			this.grdList.CellUpdated += this.grdList_CellUpdated;
			this.cboDepartment.SelectedIndexChanged += this.cboDepartment_SelectedIndexChanged;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x0035B1BC File Offset: 0x003593BC
		private void grdList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdList.GetValue(DmucDichvucl.Columns.IdDichvu));
				if (e.Column.Key == DmucDichvucl.Columns.SttHthi)
				{
					new Update(DmucDichvucl.Schema).Set(DmucDichvucl.Columns.SttHthi).EqualTo(Utility.Int32Dbnull(this.grdList.GetValue(DmucDichvucl.Columns.SttHthi))).Set(DmucDichvucl.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(DmucDichvucl.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(DmucDichvucl.Columns.IdDichvu).IsEqualTo(Utility.Int32Dbnull(this.grdList.GetValue(DmucDichvucl.Columns.IdDichvu))).Execute();
				}
				Utility.GotoNewRowJanus(this.grdList, DmucDichvucl.Columns.IdDichvu, Utility.sDbnull(num));
			}
			catch
			{
			}
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x0035B2C8 File Offset: 0x003594C8
		private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1), 1);
				DataBinding.BindDataCombobox(this.cboPhongthuchien, dataTable, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa phòng", true);
			}
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x0035B31C File Offset: 0x0035951C
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x0035B326 File Offset: 0x00359526
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x0035B338 File Offset: 0x00359538
		private void InitData()
		{
			try
			{
				this.m_dtLoaiDichvuCLS = THU_VIEN_CHUNG.LayDulieuDanhmucChung("LOAIDICHVUCLS", true);
				DataTable dataTable = this.m_dtLoaiDichvuCLS.Clone();
				if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 0").Length <= 0)
				{
					dataTable = this.m_dtLoaiDichvuCLS.Copy();
				}
				else
				{
					foreach (object obj in this.m_dtLoaiDichvuCLS.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucChung.Columns.Ma]), "0"))
						{
							this.hanchequyendanhmuc = true;
							dataTable.ImportRow(dataRow);
						}
					}
				}
				DataBinding.BindDataCombox(this.cboServiceType, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "---Chọn---", false);
				DataTable data = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true);
				DataBinding.BindDataCombox(this.cbonhombaocao, data, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
				DataTable dataTable2 = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 1);
				DataBinding.BindDataCombobox(this.cboDepartment, dataTable2, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn---", true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("InitData()-->\n" + ex.Message);
			}
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x0035B4E0 File Offset: 0x003596E0
		private void Search()
		{
			SqlQuery sqlQuery = new Select().From(VDmucDichvucl.Schema);
			if (Utility.sDbnull(this.cboServiceType.SelectedValue, "-1") != "-1" || this.hanchequyendanhmuc)
			{
				if (sqlQuery.HasWhere)
				{
					sqlQuery.Where(VDmucDichvucl.Columns.IdLoaidichvu).IsEqualTo(Utility.sDbnull(this.cboServiceType.SelectedValue, this.hanchequyendanhmuc ? "0" : "-1"));
				}
				else
				{
					sqlQuery.And(VDmucDichvucl.Columns.IdLoaidichvu).IsEqualTo(Utility.sDbnull(this.cboServiceType.SelectedValue, this.hanchequyendanhmuc ? "0" : "-1"));
				}
			}
			if (Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1") != "-1")
			{
				if (sqlQuery.HasWhere)
				{
					sqlQuery.Where(VDmucDichvucl.Columns.NhomBaocao).IsEqualTo(Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1"));
				}
				else
				{
					sqlQuery.And(VDmucDichvucl.Columns.NhomBaocao).IsEqualTo(Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1"));
				}
			}
			if (Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1) != -1)
			{
				if (sqlQuery.HasWhere)
				{
					sqlQuery.Where(VDmucDichvucl.Columns.IdKhoaThuchien).IsEqualTo(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1));
				}
				else
				{
					sqlQuery.And(VDmucDichvucl.Columns.IdKhoaThuchien).IsEqualTo(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1));
				}
			}
			if (Utility.Int32Dbnull(this.cboPhongthuchien.SelectedValue, -1) != -1)
			{
				if (sqlQuery.HasWhere)
				{
					sqlQuery.Where(VDmucDichvucl.Columns.IdPhongThuchien).IsEqualTo(Utility.Int32Dbnull(this.cboPhongthuchien.SelectedValue, -1));
				}
				else
				{
					sqlQuery.And(VDmucDichvucl.Columns.IdPhongThuchien).IsEqualTo(Utility.Int32Dbnull(this.cboPhongthuchien.SelectedValue, -1));
				}
			}
			this.dtDataCLS = sqlQuery.ExecuteDataSet().Tables[0];
			this.dtDataCLS.AcceptChanges();
			Utility.SetDataSourceForDataGridEx(this.grdList, this.dtDataCLS, true, true, "1=1", "stt_hthi_loaidvu,ten_loaidichvu,stt_hthi,ten_dichvu");
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x0035B775 File Offset: 0x00359975
		private void frm_dmuc_dichvucls_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.m_blnLoaded = true;
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x0035B794 File Offset: 0x00359994
		private void ModifyCommand()
		{
			if (!Utility.isValidGrid(this.grdList))
			{
				this.cmdEdit.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdDeleteALL.Enabled = (this.grdList.RowCount > 0);
				this.cmdPrint.Enabled = (this.grdList.RowCount > 0);
				this.cmdSaveAll.Enabled = (this.grdList.RowCount > 0);
			}
			else
			{
				this.cmdEdit.Enabled = true;
				this.cmdDelete.Enabled = true;
				this.cmdDeleteALL.Enabled = (this.grdList.RowCount > 0);
				this.cmdPrint.Enabled = (this.grdList.RowCount > 0);
				this.cmdSaveAll.Enabled = (this.grdList.RowCount > 0);
			}
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x0035B887 File Offset: 0x00359A87
		private void txtFilter_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x0035B88C File Offset: 0x00359A8C
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.dtDataCLS.DefaultView.Count <= 0)
				{
					Utility.ShowMsg("Hiện thời không có bản ghi nào để thao tác", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					DmucDichvuclsChitiet dmucDichvuclsChitiet = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.IdDichvu).IsEqualTo(this.v_Service_ID).ExecuteSingle<DmucDichvuclsChitiet>();
					if (dmucDichvuclsChitiet != null)
					{
						Utility.ShowMsg("Dịch vụ bạn chọn xóa đã có chi tiết nên bạn không thể xóa");
					}
					else if (Utility.AcceptQuestion("Bạn có muốn xoá dịch vụ đang chọn không ", "Thông báo", true))
					{
						if (this.grdList.CurrentRow != null)
						{
							new Delete().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.IdDichvu).IsEqualTo(this.v_Service_ID).Execute();
							DataRow[] array = this.dtDataCLS.Select(DmucDichvucl.Columns.IdDichvu + "=" + this.v_Service_ID);
							if (array.GetLength(0) > 0)
							{
								array[0].Delete();
							}
							this.dtDataCLS.AcceptChanges();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x0035BA14 File Offset: 0x00359C14
		private void cmdDeleteALL_Click(object sender, EventArgs e)
		{
			try
			{
				GridEXRow[] checkedRows = this.grdList.GetCheckedRows();
				if (checkedRows.Length == 0)
				{
					Utility.ShowMsg("Bạn phải chọn một bản ghi thao tác", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					string text = "";
					if (this.grdList.CurrentRow != null)
					{
						string msg = string.Format("Bạn có muốn xoá {0} bản ghi đang chọn không", checkedRows.Length);
						if (Utility.AcceptQuestion(msg, "Thông báo", true))
						{
							foreach (GridEXRow gridEXRow in checkedRows)
							{
								int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvucl.Columns.IdDichvu].Value, 0);
								DmucDichvuclsChitiet dmucDichvuclsChitiet = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.IdDichvu).IsEqualTo(num).ExecuteSingle<DmucDichvuclsChitiet>();
								if (dmucDichvuclsChitiet != null)
								{
									text = text + Utility.sDbnull(gridEXRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "") + ";";
								}
								else
								{
									((DataRowView)gridEXRow.DataRow).Delete();
									new Delete().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.IdDichvu).IsEqualTo(num).Execute();
								}
							}
							if (Utility.DoTrim(text) != "")
							{
								Utility.ShowMsg("Một số dịch vụ chi tiết sau đã có chi tiết nên bạn không thể xóa\n" + text);
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x0035BC14 File Offset: 0x00359E14
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_themmoi_dichvucls
				{
					em_Action = action.Insert,
					grdService = this.grdList,
					dsService = this.dtDataCLS
				}.ShowDialog();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x0035BC78 File Offset: 0x00359E78
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_dichvucls frm_themmoi_dichvucls = new frm_themmoi_dichvucls();
				frm_themmoi_dichvucls.em_Action = action.Update;
				if (this.grdList.CurrentRow != null)
				{
					frm_themmoi_dichvucls.drServiceInfo = Utility.FetchOnebyCondition(this.dtDataCLS, DmucDichvucl.Columns.IdDichvu + "=" + this.v_Service_ID);
					frm_themmoi_dichvucls.txtID.Text = this.v_Service_ID.ToString();
					frm_themmoi_dichvucls.dsService = this.dtDataCLS;
					frm_themmoi_dichvucls.grdService = this.grdList;
					frm_themmoi_dichvucls.ShowDialog();
					this.ModifyCommand();
				}
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x0035BD30 File Offset: 0x00359F30
		private void frm_dmuc_dichvucls_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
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

		// Token: 0x06001B43 RID: 6979 RVA: 0x0035BDF3 File Offset: 0x00359FF3
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x0035BE04 File Offset: 0x0035A004
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				this.v_Service_ID = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucDichvucl.Columns.IdDichvu].Value, -1);
			}
			this.ModifyCommand();
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x0035BE76 File Offset: 0x0035A076
		private void grdList_FilterApplied(object sender, EventArgs e)
		{
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x0035BE7C File Offset: 0x0035A07C
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdList.GetRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						new Update(DmucDichvucl.Schema).Set(DmucDichvucl.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[DmucDichvucl.Columns.DonGia].Value, 0)).Set(DmucDichvucl.Columns.SttHthi).EqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvucl.Columns.SttHthi].Value, -1)).Set(DmucDichvucl.Columns.TenDichvu).EqualTo(Utility.sDbnull(gridEXRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "")).Set(DmucDichvucl.Columns.MotaThem).EqualTo(Utility.sDbnull(gridEXRow.Cells[DmucDichvucl.Columns.MotaThem].Value, "")).Where(DmucDichvucl.Columns.IdDichvu).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvucl.Columns.IdDichvu].Value, -1)).Execute();
					}
				}
				this.grdList.UpdateData();
				Utility.ShowMsg("Cập nhập thông tin thành công", "Thông báo");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin ", "Thông báo", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x04002C88 RID: 11400
		private DataTable m_dtLoaiDichvuCLS = new DataTable();

		// Token: 0x04002C89 RID: 11401
		private DataTable dtDataCLS = new DataTable();

		// Token: 0x04002C8A RID: 11402
		private string RowFilter = "1=1";

		// Token: 0x04002C8B RID: 11403
		private bool m_blnLoaded = false;

		// Token: 0x04002C8C RID: 11404
		private bool hanchequyendanhmuc = false;

		// Token: 0x04002C8D RID: 11405
		private int v_Service_ID = -1;
	}
}
