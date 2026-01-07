using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.DUOC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000EC RID: 236
	public partial class frm_qhe_doituong_thuoc_coban : Form
	{
		// Token: 0x060016A5 RID: 5797 RVA: 0x002CB50C File Offset: 0x002C970C
		public frm_qhe_doituong_thuoc_coban(string arg)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.arg = arg;
			if (arg.Split(new char[]
			{
				'-'
			}).Length == 2)
			{
				this.arg = arg.Split(new char[]
				{
					'-'
				})[0];
				this.Kieuthuoc_vt = arg.Split(new char[]
				{
					'-'
				})[1];
			}
			this.InitEvents();
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			base.KeyPreview = true;
			this.ModifyUI();
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x002CB6B4 File Offset: 0x002C98B4
		private void ModifyUI()
		{
			string text = this.arg;
			if (text != null)
			{
				if (!(text == "THUOC"))
				{
					if (!(text == "GIATHUOC"))
					{
						if (text == "QHEGIATHUOC")
						{
							this.Text = "Quản lý thuốc + giá thuốc";
						}
					}
					else
					{
						this.cmdThemMoi.Visible = false;
						this.cmdCauhinhgia.Visible = true;
						this.cmdCapNhap.Visible = false;
						this.cmdXoathuoc.Visible = false;
						this.Text = "Quản lý giá thuốc";
					}
				}
				else
				{
					this.cmdCauhinh.Visible = false;
					this.cmdInGiathuoc.Visible = false;
					this.tabObjectType.Visible = false;
					this.tabObjectType.Width = 0;
					this.cmdCauhinhgia.Visible = false;
					this.Text = "Danh mục thuốc";
				}
			}
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x002CB7A0 File Offset: 0x002C99A0
		private void InitEvents()
		{
			this.cboloaithuoc.SelectedIndexChanged += this.cboloaithuoc_SelectedIndexChanged;
			this.cboloaithuoc.KeyDown += this.cboloaithuoc_KeyDown;
			this.cmdAdd.Click += this.cmdAdd_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.cmdSaveObjectAll.Click += this.cmdSaveObjectAll_Click;
			this.cmdDetailDeleteAll.Click += this.cmdDetailDeleteAll_Click;
			this.cmdThemMoi.Click += this.cmdThemMoi_Click;
			this.cmdInGiathuoc.Click += this.cmdInGiathuoc_Click;
			this.cmdIndanhsachthuoc.Click += this.cmdIndanhsachthuoc_Click;
			this.cmdExportExcel.Click += this.cmdExportExcel_Click;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdCapNhap.Click += this.cmdCapNhap_Click;
			this.cboKhoaTH.SelectedIndexChanged += this.cboKhoaTH_SelectedIndexChanged;
			this.chkExpand.CheckedChanged += this.chkExpand_CheckedChanged;
			base.Load += this.frm_qhe_doituong_thuoc_coban_Load;
			base.KeyDown += this.frm_qhe_doituong_thuoc_coban_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.optTatca.CheckedChanged += this._CheckedChanged;
			this.optHethieuluc.CheckedChanged += this._CheckedChanged;
			this.optHieuluc.CheckedChanged += this._CheckedChanged;
			this.mnuHethieuluc.Click += this.mnuHethieuluc_Click;
			this.mnuUpdate.Click += this.mnuUpdate_Click;
			this.mnuDelete.Click += this.mnuDelete_Click;
			this.cmdXoathuoc.Click += this.cmdXoathuoc_Click;
			this.cmdCauhinh.Click += this.cmdCauhinh_Click;
			this.cmdCauhinhgia.Click += this.cmdCauhinhgia_Click;
			this.grdQhe.CellUpdated += this.grdQhe_CellUpdated;
			this.grdQhe.EditingCell += this.grdQhe_EditingCell;
			this.optQhe_tatca.CheckedChanged += this._CheckedChanged;
			this.optCoQhe.CheckedChanged += this._CheckedChanged;
			this.optKhongQhe.CheckedChanged += this._CheckedChanged;
			this.optTatcachia.CheckedChanged += this._CheckedChanged;
			this.optCochia.CheckedChanged += this._CheckedChanged;
			this.optKhongchia.CheckedChanged += this._CheckedChanged;
			base.Shown += this.frm_qhe_doituong_thuoc_coban_Shown;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x002CBB00 File Offset: 0x002C9D00
		private void frm_qhe_doituong_thuoc_coban_Shown(object sender, EventArgs e)
		{
			if (this.AutoNew)
			{
				this.cmdThemMoi_Click(this.cmdThemMoi, e);
			}
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x002CBB2C File Offset: 0x002C9D2C
		private void cboloaithuoc_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Delete && Utility.sDbnull(this.cboloaithuoc.SelectedValue, "-1") != "-1")
				{
					this.cboloaithuoc.SelectedIndex = 0;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x002CBB98 File Offset: 0x002C9D98
		private void grdQhe_EditingCell(object sender, EditingCellEventArgs e)
		{
			try
			{
				if (this.grdQhe.CurrentColumn != null)
				{
					this.grdQhe.CurrentColumn.InputMask = "";
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x002CBBE8 File Offset: 0x002C9DE8
		private void grdQhe_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (this.grdQhe.CurrentColumn != null)
				{
					e.Column.InputMask = "{0:#,#.##}";
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x002CBC34 File Offset: 0x002C9E34
		private void cmdCauhinhgia_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._QheGiaThuocProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x002CBC54 File Offset: 0x002C9E54
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThuocProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x002CBC74 File Offset: 0x002C9E74
		private void cmdXoathuoc_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", true);
				if (Utility.isValidGrid(this.grdList))
				{
					int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, -1);
					string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TenThuoc].Value, "Không xác định");
					SqlQuery sqlQuery = new Select().From(TThuockho.Schema).Where(TThuockho.Columns.IdThuoc).IsEqualTo(num);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Thuốc đã có trong kho nên không thể xóa danh mục", true);
					}
					else
					{
						sqlQuery = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(num);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.SetMsg(this.lblMsg, "Thuốc đã có quan hệ đối tượng nên bạn không thể xóa", true);
						}
						else
						{
							sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdThuoc).IsEqualTo(num);
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.SetMsg(this.lblMsg, "Thuốc đã được bác sĩ sử dụng kê đơn nên không thể xóa", true);
							}
							else if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thuốc {0} ra khỏi hệ thống?", arg), "Xác nhận xóa thuốc", true))
							{
								int num2 = new Delete().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(num).Execute();
								if (num2 > 0)
								{
									this.m_blnCancel = false;
									this.grdList.CurrentRow.Delete();
									this.grdList.UpdateData();
									this.grdList.Refetch();
								}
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
				this.ModifyCommand_Quanhe();
				this.ModifyCommand();
			}
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x002CBECC File Offset: 0x002CA0CC
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			this.cmdXoathuoc_Click(this.cmdXoathuoc, e);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x002CBEDD File Offset: 0x002CA0DD
		private void mnuUpdate_Click(object sender, EventArgs e)
		{
			this.cmdCapNhap_Click(this.cmdCapNhap, e);
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x002CBEF0 File Offset: 0x002CA0F0
		private void mnuHethieuluc_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, -1);
					int num2 = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TrangThai].Value, -1);
					if (num2 == 0)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					new Update(DmucThuoc.Schema).Set(DmucThuoc.Columns.TrangThai).EqualTo(num2).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(num).Execute();
					this.grdList.CurrentRow.BeginEdit();
					this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TrangThai].Value = num2;
					this.grdList.CurrentRow.EndEdit();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x002CC024 File Offset: 0x002CA224
		private void _CheckedChanged(object sender, EventArgs e)
		{
			this.cboloaithuoc_SelectedIndexChanged(this.cboloaithuoc, e);
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x002CC038 File Offset: 0x002CA238
		private void cmdCapNhap_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdList))
			{
				this.m_enAction = action.Update;
				this.ShowInsertNewDrug();
				this.ModifyCommand();
				this.ModifyCommand_Quanhe();
			}
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x002CC074 File Offset: 0x002CA274
		private void cboloaithuoc_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					SqlQuery sqlQuery = new Select().From(VDmucThuoc.Schema);
					if (Utility.Int32Dbnull(this.cboloaithuoc.SelectedValue, -1) > -1)
					{
						sqlQuery.Where(VDmucThuoc.Columns.IdLoaithuoc).IsEqualTo(Utility.Int32Dbnull(this.cboloaithuoc.SelectedValue, -1));
					}
					if (sqlQuery.HasWhere)
					{
						sqlQuery.And(VDmucThuoc.Columns.KieuThuocvattu).IsEqualTo("THUOC");
					}
					else
					{
						sqlQuery.Where(VDmucThuoc.Columns.KieuThuocvattu).IsEqualTo("THUOC");
					}
					if (!this.optTatca.Checked)
					{
						sqlQuery.And(VDmucThuoc.Columns.TrangThai).IsEqualTo(this.optHieuluc.Checked ? 1 : 0);
					}
					if (!this.optTatcachia.Checked)
					{
						sqlQuery.And(VDmucThuoc.Columns.CoChiathuoc).IsEqualTo(this.optCochia.Checked ? 1 : 0);
					}
					if (!this.optQhe_tatca.Checked)
					{
						sqlQuery.And(VDmucThuoc.Columns.CoQhe).IsEqualTo(this.optCoQhe.Checked ? 1 : 0);
					}
					this.m_dataThuoc = SPs.DmucLaydanhsachThuocTheoquyennhanvien(new int?((int)globalVariables.gv_intIDNhanvien), new int?(Utility.Int32Dbnull(this.cboloaithuoc.SelectedValue, -1)), this.Kieuthuoc_vt, new byte?(this.optTatca.Checked ? 2 : (this.optHieuluc.Checked ? 1 : 0)), new byte?(this.optQhe_tatca.Checked ? 2 : (this.optCoQhe.Checked ? 1 : 0))).GetDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dataThuoc, true, true, "1=1", VDmucThuoc.Columns.SttHthiLoaithuoc + "," + DmucThuoc.Columns.TenThuoc);
					this.grdList.MoveFirst();
					this.grdList_SelectionChanged(this.grdList, e);
					if (!Utility.isValidGrid(this.grdList))
					{
						this.grdQhe.DataSource = null;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x002CC2F0 File Offset: 0x002CA4F0
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x002CC2FC File Offset: 0x002CA4FC
		private void ModifyCommand_Quanhe()
		{
			this.cmdDetailDeleteAll.Enabled = (this.grdQhe.RowCount > 0);
			this.cmdDelete.Enabled = (this.grdQhe.RowCount > 0);
			this.cmdSaveObjectAll.Enabled = (this.grdQhe.RowCount > 0);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x002CC358 File Offset: 0x002CA558
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					if (Utility.isValidGrid(this.grdList))
					{
						if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
						{
							int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TrangThai].Value, -1);
							if (num == 0)
							{
								this.mnuHethieuluc.Text = "Kích hoạt sử dụng thuốc";
							}
							else
							{
								this.mnuHethieuluc.Text = "Khóa thuốc";
							}
							this.id_loaithuoc = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdLoaithuoc].Value, -1);
							this.id_thuoc = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, -1);
							this._rowFilter = DmucThuoc.Columns.IdThuoc + "=" + this.id_thuoc;
							this.m_dtQheDoituongThuoc = new Select().From(VQheDoituongThuoc.Schema).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(this.id_thuoc).OrderAsc(new string[]
							{
								VQheDoituongThuoc.Columns.SttHthi
							}).ExecuteDataSet().Tables[0];
							if (!this.m_dtQheDoituongThuoc.Columns.Contains("IsNew"))
							{
								this.m_dtQheDoituongThuoc.Columns.Add("IsNew", typeof(int));
							}
							if (!this.m_dtQheDoituongThuoc.Columns.Contains("CHON"))
							{
								this.m_dtQheDoituongThuoc.Columns.Add("CHON", typeof(int));
							}
							Utility.SetDataSourceForDataGridEx(this.grdQhe, this.m_dtQheDoituongThuoc, true, true, this.rowFilters, "");
						}
						this.ModifyCommand();
						this.ModifyCommand_Quanhe();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x002CC5B0 File Offset: 0x002CA7B0
		private void cmdDetailDeleteAll_Click(object sender, EventArgs e)
		{
			GridEXRow[] checkedRows = this.grdQhe.GetCheckedRows();
			if (checkedRows.Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa", "Thông báo");
				this.grdQhe.Focus();
			}
			else
			{
				string msg = string.Format("Bạn có muốn xoá {0} bản ghi không", checkedRows.Length);
				if (Utility.AcceptQuestion(msg, "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in checkedRows)
					{
						new Delete().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdQuanhe).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdQuanhe].Value, -1)).Execute();
						gridEXRow.Delete();
						this.grdQhe.UpdateData();
						this.grdQhe.Refresh();
					}
					this.m_dtQheDoituongThuoc.AcceptChanges();
					this.ModifyCommand_Quanhe();
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x002CC6CC File Offset: 0x002CA8CC
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdQhe.CurrentRow != null)
				{
					if (Utility.AcceptQuestion("Bạn có muốn xoá thông tin bản ghi đang chọn không", "Thông báo", true))
					{
						new Delete().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdQuanhe).IsEqualTo(this.grdQhe.CurrentRow.Cells[QheDoituongThuoc.Columns.IdQuanhe].Value).Execute();
						this.grdQhe.CurrentRow.Delete();
						this.grdQhe.UpdateData();
						this.grdQhe.Refresh();
						this.m_dtQheDoituongThuoc.AcceptChanges();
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

		// Token: 0x060016BA RID: 5818 RVA: 0x002CC7B8 File Offset: 0x002CA9B8
		private void cmdAdd_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					frm_ChonDoituongKCB frm_ChonDoituongKCB = new frm_ChonDoituongKCB();
					string maKhoaTHIEN = (Utility.sDbnull(this.cboKhoaTH.SelectedValue, "-1") == "-1") ? "ALL" : Utility.sDbnull(this.cboKhoaTH.SelectedValue, "-1");
					frm_ChonDoituongKCB._enObjectType = enObjectType.Thuoc;
					frm_ChonDoituongKCB.m_dtObjectDataSource = this.m_dtQheDoituongThuoc;
					frm_ChonDoituongKCB.Original_Price = Utility.DecimaltoDbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.DonGia].Value, 0);
					frm_ChonDoituongKCB.MaKhoaTHIEN = maKhoaTHIEN;
					frm_ChonDoituongKCB.DetailService = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, 0);
					frm_ChonDoituongKCB.ShowDialog();
					if (!frm_ChonDoituongKCB.m_blnCancel)
					{
						this.cmdSaveObjectAll_Click(this.cmdSaveObjectAll, e);
					}
					this.ModifyCommand_Quanhe();
					this.ModifyCommand();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x002CC8F0 File Offset: 0x002CAAF0
		private QheDoituongThuoc CreateDmucDoituongkcbDetailService()
		{
			return new QheDoituongThuoc();
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x002CC90C File Offset: 0x002CAB0C
		private void ModifyCommand()
		{
			try
			{
				bool flag = Utility.isValidGrid(this.grdList);
				this.cmdXoathuoc.Enabled = (flag && this.grdList.RowCount > 0);
				this.cmdCapNhap.Enabled = (flag && this.grdList.RowCount > 0);
				this.cmdIndanhsachthuoc.Enabled = (this.grdList.RowCount > 0);
				this.cmdInGiathuoc.Enabled = (this.grdList.RowCount > 0);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x002CC9B8 File Offset: 0x002CABB8
		private void InitData()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
				DataTable dataTable2 = dataTable.Clone();
				if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 1").Length <= 0)
				{
					dataTable2 = dataTable.Copy();
				}
				else
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucLoaithuoc.Columns.IdLoaithuoc]), "1"))
						{
							dataTable2.ImportRow(dataRow);
						}
					}
				}
				DataBinding.BindDataCombobox(this.cboloaithuoc, dataTable2, DmucLoaithuoc.Columns.IdLoaithuoc, DmucLoaithuoc.Columns.TenLoaithuoc, "Chọn", false);
				this.dt_KhoaThucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox_Basic(this.cboKhoaTH, this.dt_KhoaThucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong);
				this.Laydanhmucthuoc();
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khoa");
			}
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x002CCB28 File Offset: 0x002CAD28
		private void Laydanhmucthuoc()
		{
			this.m_dataThuoc = new Select().From(VDmucThuoc.Schema).Where(VDmucThuoc.Columns.IdLoaithuoc).IsEqualTo(Utility.Int32Dbnull(this.cboloaithuoc.SelectedValue, -1)).OrderAsc(new string[]
			{
				VDmucThuoc.Columns.SttHthiLoaithuoc,
				VDmucThuoc.Columns.TenThuoc
			}).ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dataThuoc, true, true, "1=1", VDmucThuoc.Columns.SttHthiLoaithuoc + "," + DmucThuoc.Columns.TenThuoc);
			this.grdList.MoveFirst();
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x002CCBDC File Offset: 0x002CADDC
		private void frm_qhe_doituong_thuoc_coban_Load(object sender, EventArgs e)
		{
			this.THUOC_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_GIATHEO_KHOAKCB", "0", true) == "1");
			this.cboKhoaTH.Enabled = this.THUOC_GIATHEO_KHOAKCB;
			if (!this.THUOC_GIATHEO_KHOAKCB)
			{
				this.cboKhoaTH.Text = "Tất cả";
			}
			this.InitData();
			this.ModifyCommand_Quanhe();
			this.ModifyCommand();
			this.m_blnLoaded = true;
			this.cboloaithuoc_SelectedIndexChanged(this.cboloaithuoc, e);
			if (this.grdList.GetDataRows().Length > 0)
			{
				this.grdList.MoveFirst();
			}
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x002CCC84 File Offset: 0x002CAE84
		private void cmdSearchOnGrid_Click(object sender, EventArgs e)
		{
			this.grdList.FilterMode = FilterMode.Automatic;
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x002CCC94 File Offset: 0x002CAE94
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			this.SaveAll();
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x002CCCA0 File Offset: 0x002CAEA0
		private void SaveAll()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				decimal num = this.LayGiaDV();
				int num2 = -1;
				decimal num3 = 0m;
				decimal num4 = this.LayGiaBHYT();
				string text = "ALL";
				foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
				{
					num2 = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1);
					text = ((Utility.sDbnull(this.cboKhoaTH.SelectedValue, "-1") == "-1") ? "ALL" : Utility.sDbnull(this.cboKhoaTH.SelectedValue, "-1"));
					SqlQuery sqlQuery = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1)).And(QheDoituongThuoc.Columns.MaDoituongKcb).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.MaDoituongKcb].Value, "-1"));
					num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuTraituyen].Value, 0);
					int num5 = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaidoituongKcb].Value, 0);
					if (gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaidoituongKcb].Value.ToString() == "0" && num > 0m)
					{
						num4 = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0);
						if (PropertyLib._QheGiaThuocProperties.TudongDieuChinhGiaPTTT)
						{
							num3 = ((num - num4 > 0m) ? (num - num4) : 0m);
						}
					}
					if (sqlQuery.GetRecordCount() > 0)
					{
						new Update(QheDoituongThuoc.Schema).Set(QheDoituongThuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(QheDoituongThuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(QheDoituongThuoc.Columns.IdLoaithuoc).EqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaithuoc].Value, -1)).Set(QheDoituongThuoc.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0)).Set(QheDoituongThuoc.Columns.PhuthuDungtuyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuDungtuyen].Value, 0)).Set(QheDoituongThuoc.Columns.PhuthuTraituyen).EqualTo(num3).Set(QheDoituongThuoc.Columns.MaKhoaThuchien).EqualTo(text).Where(QheDoituongThuoc.Columns.IdQuanhe).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdQuanhe].Value, "-1")).Execute();
					}
					else
					{
						DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbController().FetchByQuery(DmucDoituongkcb.CreateQuery().AddWhere(DmucDoituongkcb.Columns.MaDoituongKcb, Comparison.Equals, Utility.sDbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.MaDoituongKcb].Value, "-1")));
						foreach (DmucDoituongkcb dmucDoituongkcb in dmucDoituongkcbCollection)
						{
							QheDoituongThuoc qheDoituongThuoc = new QheDoituongThuoc();
							qheDoituongThuoc.IdDoituongKcb = new int?((int)dmucDoituongkcb.IdDoituongKcb);
							qheDoituongThuoc.IdLoaithuoc = new short?(Utility.Int16Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaithuoc].Value, -1));
							qheDoituongThuoc.IdThuoc = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1);
							qheDoituongThuoc.TyleGiamgia = 0m;
							qheDoituongThuoc.KieuGiamgia = "%";
							qheDoituongThuoc.DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0);
							qheDoituongThuoc.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuDungtuyen].Value, 0));
							qheDoituongThuoc.PhuthuTraituyen = new decimal?(num3);
							qheDoituongThuoc.IdLoaidoituongKcb = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaidoituongKcb].Value, -1);
							qheDoituongThuoc.MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
							qheDoituongThuoc.NguoiTao = globalVariables.UserName;
							qheDoituongThuoc.NgayTao = new DateTime?(globalVariables.SysDate);
							qheDoituongThuoc.MaKhoaThuchien = text;
							qheDoituongThuoc.IsNew = true;
							qheDoituongThuoc.Save();
							gridEXRow.BeginEdit();
							gridEXRow.Cells[QheDoituongThuoc.Columns.IdQuanhe].Value = qheDoituongThuoc.IdQuanhe;
							gridEXRow.EndEdit();
						}
					}
					gridEXRow.BeginEdit();
					gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuTraituyen].Value = num3;
					gridEXRow.EndEdit();
					this.grdQhe.UpdateData();
					if (PropertyLib._QheGiaThuocProperties.TudongDieuChinhGiaDichVu)
					{
						SqlQuery sqlQuery2 = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(1).And(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.MaDoituongKcb].Value, "-1"));
						DmucDoituongkcb dmucDoituongkcb2 = sqlQuery2.ExecuteSingle<DmucDoituongkcb>();
						if (dmucDoituongkcb2 != null)
						{
							new Update(DmucThuoc.Schema).Set(DmucThuoc.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0)).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1)).Execute();
						}
					}
				}
				new Update(DmucThuoc.Schema).Set(DmucThuoc.Columns.DonGia).EqualTo(num).Set(DmucThuoc.Columns.GiaBhyt).EqualTo(num4).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, -1)).Execute();
				if (PropertyLib._QheGiaThuocProperties.TudongDieuChinhGiaBHYT)
				{
					if (num4 >= 0m)
					{
						QheDoituongThuocCollection qheDoituongThuocCollection = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(num2).And(QheDoituongThuoc.MaKhoaThuchienColumn).IsNotEqualTo(text).ExecuteAsCollection<QheDoituongThuocCollection>();
						foreach (QheDoituongThuoc qheDoituongThuoc2 in qheDoituongThuocCollection)
						{
							int num5 = qheDoituongThuoc2.IdLoaidoituongKcb;
							if (num5 == 1)
							{
								num = qheDoituongThuoc2.DonGia;
							}
						}
						num3 = 0m;
						foreach (QheDoituongThuoc qheDoituongThuoc2 in qheDoituongThuocCollection)
						{
							if (qheDoituongThuoc2.IdLoaidoituongKcb.ToString() == "0" && num > 0m)
							{
								num3 = ((num - num4 > 0m) ? (num - num4) : 0m);
								Update update = new Update(QheDoituongThuoc.Schema).Set(QheDoituongThuoc.DonGiaColumn).EqualTo(num4);
								if (PropertyLib._QheGiaThuocProperties.TudongDieuChinhGiaPTTT)
								{
									update.Set(QheDoituongThuoc.PhuthuTraituyenColumn).EqualTo(num3);
								}
								update.Where(QheDoituongThuoc.IdLoaidoituongKcbColumn).IsEqualTo(0).And(QheDoituongThuoc.IdThuocColumn).IsEqualTo(num2).And(QheDoituongThuoc.MaKhoaThuchienColumn).IsNotEqualTo(text).Execute();
							}
						}
					}
				}
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện cập nhập giá thành công", false);
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, "Lỗi trong quá trình cập nhập thông tin", false);
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x002CD674 File Offset: 0x002CB874
		private decimal GetLastPrice(decimal Price, int v_DiscountType, decimal v_DiscountRate)
		{
			decimal result = 0m;
			if (v_DiscountType == 1)
			{
				result = Price - v_DiscountRate;
			}
			if (v_DiscountType == 0)
			{
				result = Price * (100m - v_DiscountRate) / 100m;
			}
			return result;
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x002CD6D0 File Offset: 0x002CB8D0
		private void frm_qhe_doituong_thuoc_coban_KeyDown(object sender, KeyEventArgs e)
		{
			EventArgs e2 = new EventArgs();
			if (e.KeyCode == Keys.F5)
			{
				this.cboloaithuoc_SelectedIndexChanged(this.cboloaithuoc, e2);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose_Click(this.cmdClose, e);
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemMoi_Click(this.cmdThemMoi, e);
			}
			if (e.KeyCode == Keys.E && e.Control)
			{
				this.cmdCapNhap_Click(this.cmdCapNhap, e2);
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSaveObjectAll_Click(this.cmdSaveObjectAll, e2);
			}
			if (e.KeyCode == Keys.A && e.Control)
			{
				this.cmdAdd_Click(this.cmdAdd, e2);
			}
			if (e.KeyCode == Keys.Delete && e.Control)
			{
				this.cmdDetailDeleteAll_Click(this.cmdDetailDeleteAll, e2);
			}
			if (e.KeyCode == Keys.Delete)
			{
				this.cmdDelete_Click(this.cmdDelete, e2);
			}
			if (e.Control && e.Alt && e.Shift && e.KeyCode == Keys.G)
			{
				this.TaogiathuocQhe();
			}
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x002CD842 File Offset: 0x002CBA42
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand_Quanhe();
			this.ModifyCommand();
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x002CD853 File Offset: 0x002CBA53
		private void txtDetailLastPrice_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x002CD858 File Offset: 0x002CBA58
		private void cmdExportExcel_Click(object sender, EventArgs e)
		{
			frm_IE_Excel frm_IE_Excel = new frm_IE_Excel();
			frm_IE_Excel.ShowDialog();
			if (!frm_IE_Excel.m_blnCancel)
			{
				this.cboloaithuoc_SelectedIndexChanged(this.cboloaithuoc, e);
			}
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x002CD890 File Offset: 0x002CBA90
		private QheDoituongThuoc CreateObjectTypeService(GridEXRow gridExRow)
		{
			return new QheDoituongThuoc
			{
				DonGia = Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0),
				PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.PhuthuDungtuyen].Value, 0)),
				IdThuoc = (int)Utility.Int16Dbnull(gridExRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value),
				IdDoituongKcb = new int?((int)Utility.Int16Dbnull(gridExRow.Cells[QheDoituongThuoc.Columns.IdDoituongKcb].Value, -1)),
				TyleGiamgia = Utility.Int16Dbnull(gridExRow.Cells[QheDoituongThuoc.Columns.TyleGiamgia].Value, -1),
				KieuGiamgia = Utility.sDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.KieuGiamgia].Value)
			};
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x002CD998 File Offset: 0x002CBB98
		private decimal GetLastPrice(GridEXRow gridExRow)
		{
			decimal result;
			if (gridExRow.Cells[QheDoituongThuoc.Columns.KieuGiamgia].Value.ToString() == "0")
			{
				result = Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0) * (100m - Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.TyleGiamgia].Value)) / 100m;
			}
			else
			{
				result = Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0) - Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongThuoc.Columns.TyleGiamgia].Value, 0);
			}
			return result;
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x002CDA76 File Offset: 0x002CBC76
		private void cmDeteleServiceDetail_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x002CDA79 File Offset: 0x002CBC79
		private void txtDetailLastPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x002CDA83 File Offset: 0x002CBC83
		private void cmdSaveObjectAll_Click(object sender, EventArgs e)
		{
			this.SaveAll();
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x002CDA90 File Offset: 0x002CBC90
		private decimal LayGiaDV()
		{
			foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
			{
				if (gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value.ToString() == "1")
				{
					return Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0);
				}
			}
			return -1m;
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x002CDB20 File Offset: 0x002CBD20
		private decimal LayGiaBHYT()
		{
			foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
			{
				if (gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value.ToString() == "0")
				{
					return Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0);
				}
			}
			return -1m;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x002CDBB0 File Offset: 0x002CBDB0
		private void SaveQheDoituongDichvuCSL()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdList.GetRows())
				{
					SqlQuery sqlQuery = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1)).And(QheDoituongThuoc.Columns.IdLoaidoituongKcb).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						new Update(QheDoituongThuoc.Schema).Set(QheDoituongThuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(QheDoituongThuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(QheDoituongThuoc.Columns.IdLoaithuoc).EqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaithuoc].Value, -1)).Set(QheDoituongThuoc.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0)).Set(QheDoituongThuoc.Columns.PhuthuDungtuyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuDungtuyen].Value, 0)).Set(QheDoituongThuoc.Columns.PhuthuTraituyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuTraituyen].Value, 0)).Set(QheDoituongThuoc.Columns.MaKhoaThuchien).EqualTo(Utility.sDbnull(this.cboKhoaTH.SelectedValue, "")).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(this.id_thuoc).And(QheDoituongThuoc.Columns.IdLoaidoituongKcb).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1)).Execute();
					}
					else
					{
						new QheDoituongThuocController().Insert(new int?(-1), new short?(Utility.Int16Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdLoaithuoc].Value, -1)), Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1), 0m, "%", Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuDungtuyen].Value, 0)), Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.PhuthuTraituyen].Value, 0)), "", globalVariables.UserName, new DateTime?(globalVariables.SysDate), null, null, Utility.sDbnull(this.cboKhoaTH.SelectedValue, ""));
					}
					SqlQuery sqlQuery2 = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(1);
					DmucDoituongkcb dmucDoituongkcb = sqlQuery2.ExecuteSingle<DmucDoituongkcb>();
					if (dmucDoituongkcb != null && dmucDoituongkcb.MaDoituongKcb == "DV")
					{
						new Update(DmucThuoc.Schema).Set(DmucThuoc.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.DonGia].Value, 0)).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1)).Execute();
					}
				}
				Utility.ShowMsg("Bạn thực hiện cập nhập giá thành công", "Thông báo");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x002CE038 File Offset: 0x002CC238
		private void chkExpand_CheckedChanged(object sender, EventArgs e)
		{
			this.grdList.GroupMode = (this.chkExpand.Checked ? GroupMode.Default : GroupMode.Expanded);
			this.chkExpand.Text = (this.chkExpand.Checked ? "Mở rộng" : "Thu lại");
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x002CE08A File Offset: 0x002CC28A
		private void groupBox5_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x002CE090 File Offset: 0x002CC290
		private void cmdInGiathuoc_Click(object sender, EventArgs e)
		{
			try
			{
				this.m_dtGiathuoc = SPs.ThuocLaydulieuQhedoituongThuocIngia("THUOC", this.cboKhoaTH.SelectedValue.ToString()).GetDataSet().Tables[0];
				THU_VIEN_CHUNG.CreateXML(this.m_dtGiathuoc, "thuoc_giathuoc_doituong");
				this.PrintReport(this.m_dtGiathuoc);
			}
			catch
			{
			}
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x002CE108 File Offset: 0x002CC308
		private void cmdIndanhsachthuoc_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaydanhmucthuocIn("THUOC", new int?((int)((short)this.cboloaithuoc.SelectedValue))).GetDataSet().Tables[0];
				string text = "";
				string text2 = "";
				ReportDocument report = Utility.GetReport("thuoc_danhmucthuoc", ref text, ref text2);
				if (report != null)
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview(PropertyLib._ThuocProperties.TieudeInDanhmucThuoc, report, false, true);
					Utility.WaitNow(this);
					if (!PropertyLib._ThuocProperties.NhomthuocIndanhmuc)
					{
						dataTable.DefaultView.Sort = "ten_thuoc asc";
					}
					else
					{
						dataTable.DefaultView.Sort = "stt_hthi_loaithuoc asc,ten_thuoc asc";
					}
					report.SetDataSource(dataTable.DefaultView);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Nhomthuoc", PropertyLib._ThuocProperties.NhomthuocIndanhmuc ? 1 : 0);
					Utility.SetParameterValue(report, "sTitleReport", PropertyLib._ThuocProperties.TieudeInDanhmucThuoc);
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
					Utility.DefaultNow(this);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x002CE270 File Offset: 0x002CC470
		private void PrintReport(DataTable dtData)
		{
			string formTitle = "";
			string text = "";
			ReportDocument report = Utility.GetReport("thuoc_giathuoc_doituong", ref formTitle, ref text);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(formTitle, report, true, dtData.Rows.Count > 0);
				Utility.WaitNow(this);
				if (!PropertyLib._ThuocProperties.NhomthuocIngia)
				{
					dtData.DefaultView.Sort = "ten_thuoc asc";
				}
				else
				{
					dtData.DefaultView.Sort = "stt_hthi_loaithuoc asc,ten_thuoc asc";
				}
				report.SetDataSource(dtData.DefaultView);
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Nhomthuoc", PropertyLib._ThuocProperties.NhomthuocIngia ? 1 : 0);
				Utility.SetParameterValue(report, "sTitleReport", PropertyLib._ThuocProperties.TieudeBaocaoGiathuoc);
				Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x002CE39C File Offset: 0x002CC59C
		private void TaogiathuocQhe()
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn tạo dữ liệu test giá thuốc quan hệ cho toàn bộ thuốc trong kho", "cảnh báo", true))
				{
					DmucThuocCollection dmucThuocCollection = new DmucThuocController().FetchAll();
					DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbController().FetchAll();
					Random random = new Random();
					foreach (DmucThuoc dmucThuoc in dmucThuocCollection)
					{
						foreach (DmucDoituongkcb dmucDoituongkcb in dmucDoituongkcbCollection)
						{
							new QheDoituongThuoc
							{
								IdDoituongKcb = new int?((int)dmucDoituongkcb.IdDoituongKcb),
								IdLoaithuoc = new short?(dmucThuoc.IdLoaithuoc),
								IdThuoc = dmucThuoc.IdThuoc,
								TyleGiamgia = 0m,
								KieuGiamgia = "%",
								DonGia = random.Next(1000, 5000),
								PhuthuDungtuyen = new decimal?(0m),
								IdLoaidoituongKcb = (int)dmucDoituongkcb.IdLoaidoituongKcb,
								PhuthuTraituyen = new decimal?(0m),
								MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb,
								MaKhoaThuchien = "ALL",
								NguoiTao = globalVariables.UserName,
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiSua = globalVariables.UserName,
								NgaySua = new DateTime?(globalVariables.SysDate),
								IsNew = true
							}.Save();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x002CE5CC File Offset: 0x002CC7CC
		private DataTable GetDataCheck()
		{
			DataTable dataTable = this.m_dataThuoc.Copy();
			foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
			{
				DataRow[] array = dataTable.Select(DmucThuoc.Columns.IdThuoc + "=" + Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongThuoc.Columns.IdThuoc].Value, -1));
				if (array.GetLength(0) <= 0)
				{
					array[0].Delete();
				}
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x002CE678 File Offset: 0x002CC878
		public void cmdThemMoi_Click(object sender, EventArgs e)
		{
			frm_themmoi_thuoc frm_themmoi_thuoc = new frm_themmoi_thuoc("DRUGONLY");
			frm_themmoi_thuoc.m_dtDrugDataSource = this.m_dataThuoc;
			frm_themmoi_thuoc.m_enAction = action.Insert;
			frm_themmoi_thuoc.m_blnCallFromMenu = false;
			frm_themmoi_thuoc.grdList = this.grdList;
			frm_themmoi_thuoc.CallFrom = CallAction.FromMenu;
			frm_themmoi_thuoc.objThuoc = this.GetObjectForUpdateOrDelete();
			if (frm_themmoi_thuoc.objThuoc != null || frm_themmoi_thuoc.m_enAction != action.Update)
			{
				frm_themmoi_thuoc.ShowDialog();
				this.m_blnCancel = frm_themmoi_thuoc.m_blnCancel;
				this.ModifyCommand();
				this.ModifyCommand_Quanhe();
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x002CE70C File Offset: 0x002CC90C
		private DmucThuoc GetObjectForUpdateOrDelete()
		{
			DmucThuoc result = new DmucThuoc();
			try
			{
				int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(DmucThuoc.Columns.IdThuoc), -1);
				if (!Utility.isValidGrid(this.grdList))
				{
					return null;
				}
				result = ReadOnlyRecord<DmucThuoc>.FetchByID(keyValue);
			}
			catch
			{
				return null;
			}
			return result;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x002CE778 File Offset: 0x002CC978
		private void ShowInsertNewDrug()
		{
			this.m_enAction = action.Update;
			frm_themmoi_thuoc frm_themmoi_thuoc = new frm_themmoi_thuoc("DRUGONLY");
			frm_themmoi_thuoc.txtID.Text = Utility.sDbnull(this.grdList.GetValue(DmucThuoc.Columns.IdThuoc));
			frm_themmoi_thuoc.m_dtDrugDataSource = this.m_dataThuoc;
			frm_themmoi_thuoc.m_enAction = action.Update;
			frm_themmoi_thuoc.m_blnCallFromMenu = false;
			frm_themmoi_thuoc.grdList = this.grdList;
			frm_themmoi_thuoc.CallFrom = CallAction.FromMenu;
			frm_themmoi_thuoc.objThuoc = this.GetObjectForUpdateOrDelete();
			if (frm_themmoi_thuoc.objThuoc != null || this.m_enAction != action.Update)
			{
				frm_themmoi_thuoc.ShowDialog();
				this.m_blnCancel = frm_themmoi_thuoc.m_blnCancel;
			}
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x002CE824 File Offset: 0x002CCA24
		private void cboKhoaTH_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				this.grdList_SelectionChanged(this.grdList, e);
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x002CE84C File Offset: 0x002CCA4C
		private void grdDieuChinh_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == TThuockho.Columns.SoLuong)
			{
				int value = Utility.Int32Dbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.SoLuong].Value);
				int varIdThuoc = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value);
				int varIdKho = Utility.Int32Dbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.IdKho].Value);
				decimal num = Utility.DecimaltoDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.Vat].Value);
				decimal varGiaNhap = Utility.DecimaltoDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.GiaNhap].Value);
				decimal varGiaBan = Utility.DecimaltoDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.GiaBan].Value);
				decimal value2 = Utility.DecimaltoDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.GiaBhyt].Value);
				int num2 = Utility.Int32Dbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
				string varSoLo = Utility.sDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.SoLo].Value);
				string varSoDky = Utility.sDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.SoDky].Value);
				string varSoQdinhthau = Utility.sDbnull(this.grdDieuChinh.CurrentRow.Cells[TThuockho.Columns.SoQdinhthau].Value);
				if (num2 <= 0)
				{
					TThuockho.Insert(varIdKho, varIdThuoc, globalVariables.SysDate.AddYears(1), varGiaNhap, varGiaBan, value, 0m, varSoLo, "", new int?(100), new long?(-1L), new DateTime?(globalVariables.SysDate), new decimal?(value2), new decimal?(0m), new decimal?(0m), new byte?(0), new byte?(1), this.Kieuthuoc_vt, varSoDky, varSoQdinhthau);
				}
				else
				{
					TThuockho.Update((long)num2, varIdKho, varIdThuoc, globalVariables.SysDate.AddYears(1), varGiaNhap, varGiaBan, value, 0m, varSoLo, "", new int?(100), new long?(-1L), new DateTime?(globalVariables.SysDate), new decimal?(value2), new decimal?(0m), new decimal?(0m), new byte?(0), new byte?(1), this.Kieuthuoc_vt, varSoDky, varSoQdinhthau);
				}
			}
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x002CEB1C File Offset: 0x002CCD1C
		private void uiButton1_Click(object sender, EventArgs e)
		{
			frm_AddUpdateSoTon frm_AddUpdateSoTon = new frm_AddUpdateSoTon();
			frm_AddUpdateSoTon.ShowDialog();
		}

		// Token: 0x04002646 RID: 9798
		private DataTable m_dtQheDoituongThuoc = new DataTable();

		// Token: 0x04002647 RID: 9799
		private DataTable m_dataThuoc = new DataTable();

		// Token: 0x04002648 RID: 9800
		private action m_enAction = action.Insert;

		// Token: 0x04002649 RID: 9801
		private string arg = "QHEGIATHUOC-THUOC";

		// Token: 0x0400264A RID: 9802
		private string Kieuthuoc_vt = "THUOC";

		// Token: 0x0400264B RID: 9803
		public bool m_blnCancel = true;

		// Token: 0x0400264C RID: 9804
		public bool AutoNew = false;

		// Token: 0x0400264D RID: 9805
		private DataTable m_dtObjectRelationService = new DataTable();

		// Token: 0x0400264E RID: 9806
		private DataTable m_dtReportObjectType = new DataTable();

		// Token: 0x0400264F RID: 9807
		private DataSet ds = new DataSet();

		// Token: 0x04002650 RID: 9808
		private bool m_blnLoaded = false;

		// Token: 0x04002651 RID: 9809
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002652 RID: 9810
		private string _rowFilter = "1=1";

		// Token: 0x04002653 RID: 9811
		private int id_thuoc = -1;

		// Token: 0x04002654 RID: 9812
		private string rowFilters = "1=1";

		// Token: 0x04002655 RID: 9813
		private int ServiceObject_Type_ID = -1;

		// Token: 0x04002656 RID: 9814
		private int ObjectType_ID = -1;

		// Token: 0x04002657 RID: 9815
		private Query m_Query = QheDoituongThuoc.CreateQuery();

		// Token: 0x04002658 RID: 9816
		private int id_loaithuoc = -1;

		// Token: 0x04002659 RID: 9817
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x0400265A RID: 9818
		private int v_ObjectType_id_loaithuoc = -1;

		// Token: 0x0400265B RID: 9819
		private int v_ObjectType_ID = -1;

		// Token: 0x0400265C RID: 9820
		private int v_id_thuoc = -1;

		// Token: 0x0400265D RID: 9821
		private DataTable dt_KhoaThucHien;

		// Token: 0x0400265E RID: 9822
		private bool THUOC_GIATHEO_KHOAKCB = false;

		// Token: 0x0400265F RID: 9823
		private DataTable m_dtServiceList = new DataTable();

		// Token: 0x04002660 RID: 9824
		private DataTable m_dtServiceTypeList = new DataTable();

		// Token: 0x04002661 RID: 9825
		private int v_ObjectType_Id = -1;

		// Token: 0x04002662 RID: 9826
		private DataTable m_dtGiathuoc = new DataTable();
	}
}
