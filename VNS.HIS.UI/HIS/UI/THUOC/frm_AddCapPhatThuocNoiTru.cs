using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Baocao;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B2 RID: 178
	public partial class frm_AddCapPhatThuocNoiTru : Form
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000E8F RID: 3727 RVA: 0x001C9FA4 File Offset: 0x001C81A4
		// (remove) Token: 0x06000E90 RID: 3728 RVA: 0x001C9FE0 File Offset: 0x001C81E0
		public event frm_AddCapPhatThuocNoiTru.OnInsertCompleted _OnInsertCompleted;

		// Token: 0x06000E91 RID: 3729 RVA: 0x001CA01C File Offset: 0x001C821C
		public frm_AddCapPhatThuocNoiTru(string KIEUTHUOC_VT, int loaiphieu)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.KIEUTHUOC_VT = KIEUTHUOC_VT;
			this.loaiphieu = loaiphieu;
			this.log = LogManager.GetCurrentClassLogger();
			this.StaffId = (int)globalVariables.gv_intIDNhanvien;
			this.dtpInputDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x001CA0E4 File Offset: 0x001C82E4
		private void InitEvents()
		{
			base.KeyDown += this.frm_AddCapPhatThuocNoiTru_KeyDown;
			this.grdPres.CellValueChanged += this.grdPres_CellValueChanged;
			this.grdPres.SelectionChanged += this.grdPres_SelectionChanged;
			this.cmdOK.Click += this.cmdOK_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_AddCapPhatThuocNoiTru_Load;
			this.grdPres.ColumnHeaderClick += this.grdPres_ColumnHeaderClick;
			this.grdPres.RowCheckStateChanged += this.grdPres_RowCheckStateChanged;
			this.chkDaochon.CheckedChanged += this.chkDaochon_CheckedChanged;
			this.chkCheckAll.CheckedChanged += this.chkCheckAll_CheckedChanged;
			this.cboStatus.SelectedIndexChanged += this.cboStatus_SelectedIndexChanged;
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x001CA220 File Offset: 0x001C8420
		private void chkCheckAll_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_blnAllowCellChanged = false;
				foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
				{
					((DataRowView)gridEXRow.DataRow).Row["CHON"] = (this.chkCheckAll.Checked ? 1 : 0);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.m_blnAllowCellChanged = true;
				this.TongHopThuoc();
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x001CA2D0 File Offset: 0x001C84D0
		private void chkDaochon_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_blnAllowCellChanged = false;
				foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
				{
					((DataRowView)gridEXRow.DataRow).Row["CHON"] = ((((DataRowView)gridEXRow.DataRow).Row["CHON"].ToString() == "0") ? 1 : 0);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.m_blnAllowCellChanged = true;
				this.TongHopThuoc();
			}
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x001CA3A0 File Offset: 0x001C85A0
		private void grdPres_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x001CA3A3 File Offset: 0x001C85A3
		private void grdPres_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x001CA3A8 File Offset: 0x001C85A8
		private void frm_AddCapPhatThuocNoiTru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit_Click(this.cmdExit, new EventArgs());
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x001CA428 File Offset: 0x001C8628
		private void InitData()
		{
			try
			{
				this.cboDepartment.Enabled = (this.cboStaff.Enabled = globalVariables.IsAdmin);
				this.dtTuNgay.Value = DateTime.Now.AddDays(-2.0);
				this.dtDenNgay.Value = DateTime.Now.AddDays(2.0);
				this.cboStatus.SelectedIndex = 0;
				DataTable data = new DataTable();
				if (this.KIEUTHUOC_VT == "THUOC")
				{
					data = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_TUTRUC_NOITRU();
				}
				else
				{
					data = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
					{
						"TATCA",
						"NOITRU"
					});
				}
				DataBinding.BindDataCombobox(this.cboKhoxuat, data, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho xuất---", false);
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachnhanvien("ALL");
				DataBinding.BindDataCombox(this.cboStaff, dataTable, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboStaff.Items.Count > 0)
					{
						this.cboStaff.SelectedIndex = 0;
					}
				}
				else if (this.cboStaff.Items.Count > 0)
				{
					this.cboStaff.SelectedIndex = Utility.GetSelectedIndex(this.cboStaff, globalVariables.gv_intIDNhanvien.ToString());
				}
				this.LoadDepartments();
			}
			catch
			{
			}
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x001CA5E8 File Offset: 0x001C87E8
		private void LoadDepartments()
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDepartment, THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false);
				this.cboDepartment.SelectedIndex = Utility.GetSelectedIndex(this.cboDepartment, globalVariablesPrivate.objKhoaphong.IdKhoaphong.ToString());
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh khoi tao danh muc ,exception=" + ex.ToString());
			}
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x001CA67C File Offset: 0x001C887C
		private void frm_AddCapPhatThuocNoiTru_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitData();
				this.lblKhoxuat.Text = ((this.KIEUTHUOC_VT == "THUOC") ? "Kho thuốc" : "Kho vật tư:");
				if (this.m_Action == action.Update)
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = new Select().From(TPhieuCapphatNoitru.Schema).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(this._IDCAPPHAT).ExecuteSingle<TPhieuCapphatNoitru>();
					if (tphieuCapphatNoitru != null)
					{
						this._IDCAPPHAT = tphieuCapphatNoitru.IdCapphat;
						this.dtTuNgay.Text = tphieuCapphatNoitru.TuNgay.ToString("dd/MM/yyyy");
						this.dtDenNgay.Text = tphieuCapphatNoitru.DenNgay.ToString("dd/MM/yyyy");
						this.cboKhoxuat.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoxuat, tphieuCapphatNoitru.IdKhoXuat.ToString());
						this.cboStaff.SelectedIndex = Utility.GetSelectedIndex(this.cboStaff, tphieuCapphatNoitru.IdNhanvien.ToString());
						this.cboDepartment.SelectedIndex = Utility.GetSelectedIndex(this.cboDepartment, tphieuCapphatNoitru.IdKhoaLinh.ToString());
						if (tphieuCapphatNoitru.LoaiPhieu == 0)
						{
							this.optLinhThuong.Checked = true;
						}
						else
						{
							this.optLinhBoSung.Checked = true;
						}
						this.LaythongtinTongHopDonthuoc(this.DepartmentId, 1);
						this.SetEnabledButton(false);
						this.grbFilter.Enabled = true;
						this.cboStatus.SelectedIndex = 1;
						this.cmdPrint.Enabled = true;
						this.cmdPrintDetail.Enabled = true;
					}
				}
				else
				{
					this.grbFilter.Height = 0;
					this.dtDenNgay.Value = globalVariables.SysDate;
					this.dtTuNgay.Value = globalVariables.SysDate.AddDays((double)(-1 * PropertyLib._DuocNoitruProperties.Songayluitimdonthuoc));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.m_blnHasLoaded = true;
			}
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x001CA8F8 File Offset: 0x001C8AF8
		private void cmdOK_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1) == -1)
			{
				Utility.ShowMsg("Bạn phải chọn khoa nội trú", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboDepartment.Focus();
				this.log.Info("khoa khong duoc de trong thong tin");
			}
			else if (Utility.Int32Dbnull(this.cboStaff.SelectedValue, -1) == -1)
			{
				Utility.ShowMsg("Bạn phải chọn người lập phiếu", "Thông báo", MessageBoxIcon.Exclamation);
				this.log.Info("Thong tin cua nhan vien khong duoc bo trong");
				this.cboStaff.Focus();
			}
			else if (Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue, -1) == -1)
			{
				Utility.ShowMsg("Bạn phải chọn kho xuất thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				this.log.Info("Thong tin cua nhan vien khong duoc bo trong");
				this.cboKhoxuat.Focus();
			}
			else
			{
				this.SetStatus();
			}
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x001CAA08 File Offset: 0x001C8C08
		private void SetStatus()
		{
			string toolTipText = this.cmdOK.ToolTipText;
			if (toolTipText != null)
			{
				if (!(toolTipText == "0"))
				{
					if (toolTipText == "1")
					{
						this.SetEnabledButton(true);
						this.dtPres.Clear();
						this.dtPresDetail.Clear();
						this.dtDmucthuoc.Clear();
					}
				}
				else
				{
					this.SetEnabledButton(false);
					this.UpdateNgaykedon = true;
					this.LaythongtinTongHopDonthuoc(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1), Utility.Int32Dbnull(this.cboStatus.SelectedValue, -1));
				}
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x001CAAB8 File Offset: 0x001C8CB8
		private void SetEnabledButton(bool visible)
		{
			this.dtpInputDate.Enabled = visible;
			this.dtDenNgay.Enabled = visible;
			this.dtTuNgay.Enabled = visible;
			this.cboStaff.Enabled = visible;
			this.cboDepartment.Enabled = visible;
			this.cboKhoxuat.Enabled = visible;
			this.pnlLoaiphieu.Enabled = visible;
			this.cmdOK.ToolTipText = (visible ? "0" : "1");
			this.cmdOK.Text = (visible ? "Chấp nhận" : "Chọn lại");
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x001CAB5C File Offset: 0x001C8D5C
		private void LaythongtinTongHopDonthuoc(int DepartmentID, int Status)
		{
			try
			{
				int value = Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue, -1);
				int value2 = Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1);
				short value3 = this.optLinhThuong.Checked ? 0 : 1;
				if (this.m_Action == action.Insert)
				{
					Status = 0;
				}
				else
				{
					Status = 1;
				}
				this.dsData = SPs.ThuocNoitruLaydanhsachdonthuocTonghoplinhthuocnoitru(new int?(value2), new int?(value), new int?((int)value3), this.KIEUTHUOC_VT, new int?((int)((short)Status)), new int?(this._IDCAPPHAT), this.chkCheck.Checked ? this.dtTuNgay.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkCheck.Checked ? this.dtDenNgay.Value.ToString("dd/MM/yyyy") : "01/01/1900").GetDataSet();
				this.dtDmucthuoc = this.dsData.Tables[2];
				this.dtPhieucapphatchitiet = this.dsData.Tables[3];
				this.dtPresDetail = this.dsData.Tables[1];
				this.grdPresDetail.DataSource = this.dtPresDetail.DefaultView;
				this.dtPres = this.dsData.Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdPres, this.dtPres, true, false, "1=1", "");
				this.grdPres.MoveFirst();
				this.Tudongchondonthuocdatonghop();
				this.TongHopThuoc();
				this.grdPres_SelectionChanged(this.grdPres, new EventArgs());
			}
			catch (Exception exception)
			{
				this.log.ErrorException("Loi trong qua trinh khoi tao thong tin ", exception);
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x001CAD54 File Offset: 0x001C8F54
		private void Tudongchondonthuocdatonghop()
		{
			try
			{
				this.m_blnAllowCellChanged = false;
				if (this.dtPres != null && this.dtPhieucapphatchitiet != null)
				{
					foreach (object obj in this.dtPres.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataRow[] array = this.dtPhieucapphatchitiet.Select(TPhieuCapphatChitiet.Columns.IdDonthuoc + "=" + dataRow[TPhieuCapphatChitiet.Columns.IdDonthuoc]);
						if (array.Length > 0)
						{
							dataRow["CHON"] = 1;
						}
						else
						{
							dataRow["CHON"] = 0;
						}
					}
					this.dtPres.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.m_blnAllowCellChanged = true;
			}
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x001CAE80 File Offset: 0x001C9080
		private void grdPres_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				this.RowFillerPresDetail = "1=2";
				int num = -1;
				if (this.grdPres.RowCount > 0 && this.grdPres.CurrentRow != null)
				{
					num = Utility.Int32Dbnull(this.grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
					this.RowFillerPresDetail = KcbDonthuoc.Columns.IdDonthuoc + " = " + num;
				}
				this.dtPresDetail.DefaultView.RowFilter = this.RowFillerPresDetail;
				this.dtPresDetail.AcceptChanges();
				this.grdPresDetail.MoveFirst();
				this.log.Info("Loc thong tin chi tiet voi id_donthuoc=" + num);
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh di chuyen tren luoi loc thong tin thuoc=" + ex.ToString());
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x001CAF88 File Offset: 0x001C9188
		private void TongHopThuoc()
		{
			this.dtDmucthuoc.Clear();
			this.grdPres.UpdateData();
			this.dtPhieucapphatchitiet.Clear();
			foreach (DataRow dataRow in this.dtPres.Select("CHON=1"))
			{
				foreach (DataRow dataRow2 in this.dtPresDetail.Select("id_donthuoc = " + dataRow["id_donthuoc"]))
				{
					DataRow dataRow3 = this.dtDmucthuoc.NewRow();
					dataRow3[DmucThuoc.Columns.IdThuoc] = dataRow2[DmucThuoc.Columns.IdThuoc];
					dataRow3[DmucThuoc.Columns.TenThuoc] = dataRow2[DmucThuoc.Columns.TenThuoc];
					dataRow3["tenthuoc_bietduoc"] = dataRow2["tenthuoc_bietduoc"];
					dataRow3[DmucThuoc.Columns.SoDangky] = dataRow2[DmucThuoc.Columns.SoDangky];
					dataRow3[DmucThuoc.Columns.HangSanxuat] = dataRow2[DmucThuoc.Columns.HangSanxuat];
					dataRow3[DmucThuoc.Columns.QD31] = dataRow2[DmucThuoc.Columns.QD31];
					dataRow3[DmucThuoc.Columns.NuocSanxuat] = dataRow2[DmucThuoc.Columns.NuocSanxuat];
					dataRow3[DmucThuoc.Columns.HamLuong] = dataRow2[DmucThuoc.Columns.HamLuong];
					dataRow3["ten_donvitinh"] = dataRow2["ten_donvitinh"];
					dataRow3[DmucLoaithuoc.Columns.TenLoaithuoc] = dataRow2[DmucLoaithuoc.Columns.TenLoaithuoc];
					dataRow3[KcbDonthuocChitiet.Columns.SoLuong] = dataRow2[KcbDonthuocChitiet.Columns.SoLuong];
					this.dtDmucthuoc.Rows.Add(dataRow3);
					DataRow dataRow4 = this.dtPhieucapphatchitiet.NewRow();
					dataRow4[TPhieuCapphatChitiet.Columns.IdCapphat] = 0;
					dataRow4[TPhieuCapphatChitiet.Columns.DaLinh] = 0;
					dataRow4[TPhieuCapphatChitiet.Columns.IdBenhnhan] = dataRow[TPhieuCapphatChitiet.Columns.IdBenhnhan];
					dataRow4[TPhieuCapphatChitiet.Columns.MaLuotkham] = dataRow[TPhieuCapphatChitiet.Columns.MaLuotkham];
					dataRow4[TPhieuCapphatChitiet.Columns.NgayKedon] = dataRow[TPhieuCapphatChitiet.Columns.NgayKedon];
					dataRow4[TPhieuCapphatChitiet.Columns.IdKho] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdKho], -1);
					dataRow4[TPhieuCapphatChitiet.Columns.IdThuockho] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuockho], -1);
					dataRow4[TPhieuCapphatChitiet.Columns.IdDonthuoc] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdDonthuoc], -1);
					dataRow4[TPhieuCapphatChitiet.Columns.IdChitietdonthuoc] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1);
					dataRow4[TPhieuCapphatChitiet.Columns.IdThuoc] = dataRow2[DmucThuoc.Columns.IdThuoc];
					dataRow4[TPhieuCapphatChitiet.Columns.SoLuong] = dataRow2["Quantity"];
					this.dtPhieucapphatchitiet.Rows.Add(dataRow4);
				}
			}
			this.dtPhieucapphatchitiet.AcceptChanges();
			this.dtDmucthuoc.AcceptChanges();
			this.RefeshDataAfrerUpdate();
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x001CB2CC File Offset: 0x001C94CC
		private void RefeshDataAfrerUpdate()
		{
			DataTable dataTable = this.dtDmucthuoc.Clone();
			foreach (object obj in this.dtDmucthuoc.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = dataTable.Select(DmucThuoc.Columns.IdThuoc + "=" + Utility.sDbnull(dataRow[DmucThuoc.Columns.IdThuoc], "-1"));
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow);
				}
				else
				{
					array[0][TThuockho.Columns.SoLuong] = Utility.Int32Dbnull(array[0][TThuockho.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[TThuockho.Columns.SoLuong], 0);
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdTongHop, dataTable, true, true, "", "ten_thuoc");
			this.log.Info("Gan thong tin du lieu cua phan thong tin chi tiet vao luoi tong hop");
			this.grdTongHop.MoveFirst();
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x001CB408 File Offset: 0x001C9608
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x001CB414 File Offset: 0x001C9614
		private bool IsValidData()
		{
			bool result;
			try
			{
				if (Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1) == -1)
				{
					Utility.ShowMsg("Khoa không được phép để trống", "Thông báo", MessageBoxIcon.Exclamation);
					this.cboDepartment.Focus();
					this.log.Info("khoa khong duoc de trong thong tin");
					result = false;
				}
				else if (Utility.Int32Dbnull(this.cboStaff.SelectedValue, -1) == -1)
				{
					Utility.ShowMsg("Người kê đơn không được phép để trống", "Thông báo", MessageBoxIcon.Exclamation);
					this.log.Info("Thong tin cua nhan vien khong duoc bo trong");
					this.cboStaff.Focus();
					result = false;
				}
				else if (this.dtPres.Select("CHON=1").Length <= 0)
				{
					Utility.ShowMsg("Bạn phải chọn đơn thuốc cần cấp phát", "Thông báo", MessageBoxIcon.Exclamation);
					Utility.focusCell(this.grdPres, "CHON");
					result = false;
				}
				else if (this.grdTongHop.GetDataRows().Length <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu tổng hợp thuốc-->Bạn nên chọn chức năng xóa phiếu nếu muốn xóa bỏ phiếu lĩnh thuốc này", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdTongHop.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Có lỗi trong khi kiểm tra dữ liệu /n " + ex);
				this.log.Error("Loi duoc ban ra vói message=" + ex.ToString());
				result = false;
			}
			return result;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x001CB5A0 File Offset: 0x001C97A0
		private void PerformAction()
		{
			if (this.IsValidData())
			{
				switch (this.m_Action)
				{
				case action.Insert:
					this.InsertData();
					break;
				case action.Update:
					this.UpdataData();
					break;
				}
				base.Close();
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x001CB5EC File Offset: 0x001C97EC
		private void UpdataData()
		{
			try
			{
				List<TThuocCapphatChitiet> list = this.Taodulieuchitietcapphat();
				TPhieuCapphatNoitru phieucapphat = this.TaoPhieuCapphatNoitru();
				if (list != null && list.Count<TThuocCapphatChitiet>() > 0)
				{
					ActionResult actionResult = new CapphatThuocKhoa().CappnhatPhieucapphatNoitru(phieucapphat, this.TaoPhieuCapphatChitiet(), list);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.cmdPrint.Enabled = true;
							this.cmdPrintDetail.Enabled = true;
						}
					}
					else
					{
						Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin");
					}
				}
			}
			catch (Exception ex)
			{
				this.log.ErrorException("ban ra Exception=", ex);
				Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin /n" + ex.ToString());
			}
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x001CB6B0 File Offset: 0x001C98B0
		private void ProcessDataInsert(int DeliveryId)
		{
			DataRow dataRow = this.dtList.NewRow();
			dataRow[TPhieuCapphatNoitru.Columns.NgayNhap] = globalVariables.SysDate;
			dataRow[TPhieuCapphatNoitru.Columns.IdCapphat] = DeliveryId;
			dataRow[TPhieuCapphatNoitru.Columns.IdKhoXuat] = this.StockID;
			dataRow["ten_khoaphong"] = this.cboDepartment.Text;
			dataRow["ten_kho"] = this.cboKhoxuat.Text;
			dataRow[TPhieuCapphatNoitru.Columns.IdKhoaLinh] = Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1);
			dataRow[TPhieuCapphatNoitru.Columns.IdNhanvien] = Utility.Int16Dbnull(this.cboStaff.SelectedValue);
			dataRow["ten_nhanvien"] = this.cboStaff.Text;
			dataRow["ten_nhanvien_phatthuoc"] = "";
			dataRow["DA_LINH"] = 0;
			dataRow["CHUA_LINH"] = this.dtDmucthuoc.Rows.Count;
			dataRow["TOTAL"] = this.dtDmucthuoc.Rows.Count;
			dataRow[TPhieuCapphatNoitru.Columns.TrangThai] = 0;
			dataRow["ten_trangthai"] = "Chưa duyệt";
			dataRow["mota_them"] = "Chưa được kho dược phát thuốc";
			this.dtList.Rows.InsertAt(dataRow, 0);
			this.dtList.AcceptChanges();
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x001CB850 File Offset: 0x001C9A50
		private void PrintPhieuDenghiCapPhat()
		{
			try
			{
				int idcapphat = this._IDCAPPHAT;
				DataTable dataTable = SPs.ThuocNoitruLaydulieuinphieulinhthuocnoitru(new int?(idcapphat)).GetDataSet().Tables[0];
				TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(idcapphat);
				if (tphieuCapphatNoitru != null)
				{
					thuoc_baocao.Inphieutonghoplinhthuocnoitru(tphieuCapphatNoitru, dataTable);
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy dữ liệu");
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x001CB8C0 File Offset: 0x001C9AC0
		private void InsertData()
		{
			try
			{
				List<TThuocCapphatChitiet> list = this.Taodulieuchitietcapphat();
				TPhieuCapphatNoitru tphieuCapphatNoitru = this.TaoPhieuCapphatNoitru();
				if (list != null && list.Count<TThuocCapphatChitiet>() > 0)
				{
					ActionResult actionResult = new CapphatThuocKhoa().ThemPhieuCapPhatNoiTru(tphieuCapphatNoitru, this.TaoPhieuCapphatChitiet(), list);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.m_Action = action.Update;
							this._IDCAPPHAT = tphieuCapphatNoitru.IdCapphat;
							this.cmdPrint.Enabled = true;
							this.cmdPrintDetail.Enabled = true;
							this.ProcessDataInsert(this._IDCAPPHAT);
							if (this._OnInsertCompleted != null)
							{
								this._OnInsertCompleted((long)this._IDCAPPHAT);
							}
							this.cmdPrint.Focus();
						}
					}
					else
					{
						Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin /n" + ex.ToString());
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x001CB9C4 File Offset: 0x001C9BC4
		private TPhieuCapphatNoitru TaoPhieuCapphatNoitru()
		{
			TPhieuCapphatNoitru result;
			try
			{
				TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
				if (this.m_Action == action.Update)
				{
					TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new Select().From(TPhieuCapphatNoitru.Schema).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(this._IDCAPPHAT).ExecuteAsCollection<TPhieuCapphatNoitruCollection>();
					if (tphieuCapphatNoitruCollection.Count > 0)
					{
						tphieuCapphatNoitru = tphieuCapphatNoitruCollection[0];
					}
				}
				if (this.m_Action == action.Update)
				{
					tphieuCapphatNoitru.IdCapphat = this._IDCAPPHAT;
					if (this.UpdateNgaykedon)
					{
						tphieuCapphatNoitru.TuNgay = this.dtTuNgay.Value.Date;
						tphieuCapphatNoitru.DenNgay = this.dtDenNgay.Value.Date;
					}
					tphieuCapphatNoitru.NgaySua = new DateTime?(globalVariables.SysDate);
					tphieuCapphatNoitru.NguoiSua = globalVariables.UserName;
				}
				else
				{
					tphieuCapphatNoitru.TuNgay = this.dtTuNgay.Value.Date;
					tphieuCapphatNoitru.DenNgay = this.dtDenNgay.Value.Date;
					tphieuCapphatNoitru.NgayTao = globalVariables.SysDate;
					tphieuCapphatNoitru.NguoiTao = globalVariables.UserName;
					tphieuCapphatNoitru.IdKhoaLinh = Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1);
					tphieuCapphatNoitru.IdNhanvien = Utility.Int32Dbnull(this.cboStaff.SelectedValue, -1);
					tphieuCapphatNoitru.TrangThai = 0;
				}
				tphieuCapphatNoitru.LoaiPhieu = new byte?(Utility.Bool2byte(this.optLinhBoSung.Checked));
				tphieuCapphatNoitru.IdKhoXuat = (int)this.StockID;
				tphieuCapphatNoitru.KieuThuocVt = this.KIEUTHUOC_VT;
				tphieuCapphatNoitru.NgayNhap = this.dtpInputDate.Value.Date;
				tphieuCapphatNoitru.MotaThem = (this.optLinhBoSung.Checked ? "Phiếu tổng hợp lĩnh thuốc(VT) bổ sung" : "Phiếu tổng hợp lĩnh thuốc(VT) thường");
				result = tphieuCapphatNoitru;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x001CBBE4 File Offset: 0x001C9DE4
		private List<TThuocCapphatChitiet> Taodulieuchitietcapphat()
		{
			List<TThuocCapphatChitiet> result;
			try
			{
				DataTable table = ((DataView)this.grdTongHop.DataSource).Table;
				this.StockID = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1);
				List<TThuocCapphatChitiet> list = new List<TThuocCapphatChitiet>();
				if (this.StockID == -1)
				{
					Utility.ShowMsg("Bạn cần chọn kho dược nội trú để cấp phát");
					result = null;
				}
				else
				{
					foreach (object obj in table.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new TThuocCapphatChitiet
						{
							IdCapphat = -1L,
							IdThuoc = Utility.Int32Dbnull(dataRow[DmucThuoc.Columns.IdThuoc], 0),
							SoLuong = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0)
						});
					}
					if (list == null || list.Count<TThuocCapphatChitiet>() <= 0)
					{
						Utility.ShowMsg("Chưa có thuốc nào được chọn cấp phát");
						result = null;
					}
					else
					{
						result = list;
					}
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x001CBD60 File Offset: 0x001C9F60
		private List<TPhieuCapphatChitiet> TaoPhieuCapphatChitiet()
		{
			List<TPhieuCapphatChitiet> result;
			try
			{
				List<TPhieuCapphatChitiet> list = new List<TPhieuCapphatChitiet>();
				foreach (object obj in this.dtPhieucapphatchitiet.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(new TPhieuCapphatChitiet
					{
						IdCapphat = -1,
						DaLinh = new short?(0),
						IdBenhnhan = new long?((long)Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdBenhnhan], -1)),
						MaLuotkham = Utility.sDbnull(dataRow[TPhieuCapphatChitiet.Columns.MaLuotkham], ""),
						NgayKedon = new DateTime?(Convert.ToDateTime(dataRow[TPhieuCapphatChitiet.Columns.NgayKedon])),
						ThucLinh = new decimal?(0m),
						SoLuongtralai = new decimal?(0m),
						IdKho = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdKho], -1),
						IdThuockho = new long?((long)Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdThuockho], -1)),
						IdThuoc = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdThuoc], -1),
						SoLuong = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.SoLuong], -1),
						IdChitietdonthuoc = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdChitietdonthuoc], -1),
						IdDonthuoc = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdDonthuoc], -1)
					});
				}
				result = list;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x001CBF6C File Offset: 0x001CA16C
		private void grdPres_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			if (this.m_blnAllowCellChanged)
			{
				this.TongHopThuoc();
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x001CBF8E File Offset: 0x001CA18E
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PerformAction();
			this.PrintPhieuDenghiCapPhat();
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x001CBFA0 File Offset: 0x001CA1A0
		private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnHasLoaded)
				{
					string text = this.cboStatus.SelectedIndex.ToString();
					if (text == "-1" || text == "2")
					{
						this.dtPres.DefaultView.RowFilter = "1=1";
					}
					else
					{
						this.dtPres.DefaultView.RowFilter = "TTHAI_CAPPHAT=" + text;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x001CC040 File Offset: 0x001CA240
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x040018B7 RID: 6327
		private DataTable dtPres;

		// Token: 0x040018B8 RID: 6328
		private DataTable dtPresDetail;

		// Token: 0x040018B9 RID: 6329
		private DataSet dsData;

		// Token: 0x040018BA RID: 6330
		private string RowFillerPresDetail = "1=2";

		// Token: 0x040018BB RID: 6331
		private DataTable dtDmucthuoc;

		// Token: 0x040018BC RID: 6332
		private DataTable dtPhieucapphatchitiet;

		// Token: 0x040018BD RID: 6333
		public action m_Action = action.Insert;

		// Token: 0x040018BE RID: 6334
		public int _IDCAPPHAT = -1;

		// Token: 0x040018BF RID: 6335
		public int DepartmentId = -1;

		// Token: 0x040018C0 RID: 6336
		private Logger log;

		// Token: 0x040018C1 RID: 6337
		private short StockID = 0;

		// Token: 0x040018C2 RID: 6338
		public int StaffId = -1;

		// Token: 0x040018C3 RID: 6339
		public DataTable dtList = new DataTable();

		// Token: 0x040018C4 RID: 6340
		public string KIEUTHUOC_VT = "THUOC";

		// Token: 0x040018C5 RID: 6341
		private int loaiphieu = 0;

		// Token: 0x040018C6 RID: 6342
		private bool m_blnHasLoaded = false;

		// Token: 0x040018C7 RID: 6343
		private bool m_blnAllowCellChanged = true;

		// Token: 0x040018C9 RID: 6345
		private bool UpdateNgaykedon = false;

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x06000EB4 RID: 3764
		public delegate void OnInsertCompleted(long idcapphat);
	}
}
