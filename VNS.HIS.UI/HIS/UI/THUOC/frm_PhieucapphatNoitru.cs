using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Baocao;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B4 RID: 180
	public partial class frm_PhieucapphatNoitru : Form
	{
		// Token: 0x06000EB7 RID: 3767 RVA: 0x001CE0CC File Offset: 0x001CC2CC
		public frm_PhieucapphatNoitru(string param)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			if (param.Split(new char[]
			{
				'-'
			}).Length > 1)
			{
				this.Noisudung = param.Split(new char[]
				{
					'-'
				})[0];
				this.KIEU_THUOC_VT = param.Split(new char[]
				{
					'-'
				})[1];
			}
			this.InitEvents();
			this.grdDrugList.CellValueChanged += this.grdDrugList_CellValueChanged;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.cboStatus.SelectedIndex = 0;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x001CE218 File Offset: 0x001CC418
		private void InitEvents()
		{
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.cmdPhatThuoc.Click += this.cmdPhatThuoc_Click;
			this.cmdHuyDonThuoc.Click += this.cmdHuyDonThuoc_Click;
			this.cmdInsotamtra.Click += this.cmdInsotamtra_Click;
			this.cmdBenhnhanLinhthuoc.Click += this.cmdBenhnhanLinhthuoc_Click;
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x001CE2A0 File Offset: 0x001CC4A0
		private void cmdBenhnhanLinhthuoc_Click(object sender, EventArgs e)
		{
			frm_PhatThuocBN_Noitru frm_PhatThuocBN_Noitru = new frm_PhatThuocBN_Noitru(this.KIEU_THUOC_VT);
			frm_PhatThuocBN_Noitru.Startup(Utility.sDbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdCapphat].Value, "-1"));
			frm_PhatThuocBN_Noitru.ShowDialog();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x001CE2F4 File Offset: 0x001CC4F4
		private void cmdInsotamtra_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu lĩnh thuốc nội trú trên lưới trước khi thực hiện lệnh in");
					this.grdList.MoveFirst();
				}
				else
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
					if (tphieuCapphatNoitru == null)
					{
						Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
					}
					else
					{
						DataTable dataTable = SPs.ThuocNoitruInsotamtra(new int?(Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdCapphat].Value, -1))).GetDataSet().Tables[0];
						if (dataTable == null || dataTable.Rows.Count <= 0)
						{
							Utility.ShowMsg("Không tìm thấy dữ liệu để in.");
						}
						else
						{
							Utility.AddColumToDataTable(ref dataTable, "STT", typeof(int));
							int num = 1;
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								dataRow["STT"] = num;
								num++;
							}
							string text = Utility.sDbnull(Utility.getValueOfGridCell(this.grdList, "ten_khoaphong"), "Unknown");
							string text2 = (Utility.sDbnull(Utility.getValueOfGridCell(this.grdList, "loai_phieu"), "0") == "0") ? "Phiếu lĩnh thường" : "Phiếu lĩnh bổ sung";
							string text3 = Utility.sDbnull(Utility.getValueOfGridCell(this.grdList, "sngay_xacnhan"), "Unknown");
							string text4 = AppDomain.CurrentDomain.BaseDirectory + "sotamtra\\sotamtra.xls";
							string text5 = AppDomain.CurrentDomain.BaseDirectory + "sotamtra\\" + string.Format("{0}_{1}", Utility.Bodau(text), Utility.GetYYMMDDHHMMSS(globalVariables.SysDate)) + ".xls";
							new ExcelUtlity().WriteDataTableToExcel_SoTamTra(dataTable, "sotamtra", text5, text2, text, text3);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x001CE558 File Offset: 0x001CC758
		private void cmdHuyDonThuoc_Click(object sender, EventArgs e)
		{
			this.cmdCancelConfirm.PerformClick();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x001CE567 File Offset: 0x001CC767
		private void cmdPhatThuoc_Click(object sender, EventArgs e)
		{
			this.cmdConfirm.PerformClick();
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x001CE576 File Offset: 0x001CC776
		private void grdDrugList_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.grdDrugList.UpdateData();
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x001CE588 File Offset: 0x001CC788
		private void InitData()
		{
			try
			{
				DataTable dataTable = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_TUTRUC_NOITRU();
				DataBinding.BindDataCombobox(this.cboKhoxuat, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho xuất thuốc---", true);
				if (globalVariables.IsAdmin || this.Noisudung == "KHO" || this.Noisudung == "ALL")
				{
					this.m_dtDataDepartment = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				}
				else
				{
					this.m_dtDataDepartment = THU_VIEN_CHUNG.Laydanhmuckhoa((int)globalVariablesPrivate.objKhoaphong.IdKhoaphong);
				}
				DataBinding.BindDataCombobox(this.cboDepartment, this.m_dtDataDepartment, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa phòng", true);
				this.LoadThongTinNhanVienTheoKhoa();
			}
			catch
			{
			}
			finally
			{
				this.bln_hasloaded = true;
			}
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x001CE678 File Offset: 0x001CC878
		private void LoadThongTinNhanVienTheoKhoa()
		{
			if (globalVariables.IsAdmin)
			{
				this.dtStaff = THU_VIEN_CHUNG.Laydanhsachnhanvien("ALL");
			}
			else
			{
				this.dtStaff = THU_VIEN_CHUNG.Laydanhsachnhanvienthuockhoa((int)globalVariablesPrivate.objKhoaphong.IdKhoaphong);
			}
			DataBinding.BindDataCombobox(this.cboStaff, this.dtStaff, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "Chọn nhân viên", true);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x001CE6DF File Offset: 0x001CC8DF
		private void frm_PhieucapphatNoitruQ_Load(object sender, EventArgs e)
		{
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitData();
			this.CauHinh();
			this.cmdTimKiem_Click(this.cmdTimKiem, e);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x001CE710 File Offset: 0x001CC910
		private void CauHinh()
		{
			this.cmdInsotamtra.Visible = (this.cmdInsert.Visible = (this.cmdUpdate.Visible = (this.cmdDelete.Visible = (this.cmdCheck.Visible = (this.Noisudung == "KHOA" || this.Noisudung == "ALL")))));
			this.cmdPhatThuoc.Visible = (this.cmdHuyDonThuoc.Visible = (this.cmdConfirm.Visible = (this.cmdCheck.Visible = (this.cmdCancelConfirm.Visible = (this.Noisudung == "KHO" || this.Noisudung == "ALL")))));
			this.dtpToDate.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate.AddDays((double)(-1 * PropertyLib._DuocNoitruProperties.Songayluitimphieu));
			this.pnlPhatthuoc.Height = ((this.Noisudung == "KHOA" || this.Noisudung == "ALL") ? 0 : 66);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x001CE864 File Offset: 0x001CCA64
		private void TimKiemDuLieu()
		{
			try
			{
				short value = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1);
				if (this.dtList != null)
				{
					this.dtList.Rows.Clear();
				}
				if (this.dtDrugList != null)
				{
					this.dtDrugList.Rows.Clear();
				}
				this.dtList = SPs.ThuocNoitruTimkiemphieutonghopthuocnoitru(new int?(Utility.Int32Dbnull(this.txtID_CAPPHAT.Text, -1)), new short?(this.optLinhThuong.Checked ? 0 : 1), this.chkByDate.Checked ? this.dtpFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtpToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(Utility.Int32Dbnull(this.cboStaff.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1)), new int?((int)value), new int?(Utility.Int32Dbnull(this.cboStatus.SelectedValue, -1))).GetDataSet().Tables[0];
				this.ProcessStatus();
				this.grdList.DataSource = this.dtList.DefaultView;
				if (this.grdList.RowCount > 0)
				{
					this.grdList.Row = 0;
				}
				this.grdList_SelectionChanged(this.grdList, new EventArgs());
			}
			catch
			{
			}
			finally
			{
				this.modifyActButtons();
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x001CEA64 File Offset: 0x001CCC64
		private void modifyActButtons()
		{
			try
			{
				int num = 0;
				if (Utility.isValidGrid(this.grdList))
				{
					num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells["DA_LINH"].Value, 0);
				}
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOITRU_XACNHANDALINH_KHIXACNHANDONTHUOC", "0", false);
				if (a == "1")
				{
					num = 0;
				}
				this.cmdInsert.Enabled = true;
				this.cmdCheck.Enabled = (Utility.isValidGrid(this.grdList) && num == 0 && this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.TrangThai].Value.ToString() == "0");
				this.cmdUpdate.Enabled = (Utility.isValidGrid(this.grdList) && num == 0 && this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.TrangThai].Value.ToString() == "0");
				this.cmdDelete.Enabled = (Utility.isValidGrid(this.grdList) && num == 0 && this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.TrangThai].Value.ToString() == "0");
				this.cmdConfirm.Enabled = this.cmdUpdate.Enabled;
				this.cmdCancelConfirm.Enabled = (Utility.isValidGrid(this.grdList) && num == 0 && !this.cmdConfirm.Enabled);
				this.cmdBenhnhanLinhthuoc.Enabled = (Utility.isValidGrid(this.grdList) && this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.TrangThai].Value.ToString() == "1");
				this.cmdPhatThuoc.Enabled = this.cmdConfirm.Enabled;
				this.cmdHuyDonThuoc.Enabled = this.cmdCancelConfirm.Enabled;
				if (this.cmdConfirm.Enabled)
				{
					this.cmdPhatThuoc.BringToFront();
				}
				else
				{
					this.cmdPhatThuoc.SendToBack();
				}
				this.cmdPrint.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdInsotamtra.Enabled = this.cmdHuyDonThuoc.Enabled;
			}
			catch
			{
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x001CED0C File Offset: 0x001CCF0C
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemDuLieu();
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x001CED18 File Offset: 0x001CCF18
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			frm_AddCapPhatThuocNoiTru frm_AddCapPhatThuocNoiTru = new frm_AddCapPhatThuocNoiTru(this.KIEU_THUOC_VT, this.loaiphieu);
			frm_AddCapPhatThuocNoiTru.m_Action = action.Insert;
			frm_AddCapPhatThuocNoiTru._OnInsertCompleted += this.frm__OnInsertCompleted;
			frm_AddCapPhatThuocNoiTru.dtList = this.dtList;
			frm_AddCapPhatThuocNoiTru.ShowDialog();
			this.grdList_SelectionChanged(this.grdList, new EventArgs());
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x001CED77 File Offset: 0x001CCF77
		private void frm__OnInsertCompleted(long idcapphat)
		{
			Utility.GonewRowJanus(this.grdList, TPhieuCapphatNoitru.Columns.IdCapphat, idcapphat.ToString());
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x001CED94 File Offset: 0x001CCF94
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu để sửa");
				}
				else
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
					if (tphieuCapphatNoitru == null)
					{
						Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
					}
					else if (this.DAPHATTHUOC_BENHNHAN())
					{
						Utility.ShowMsg("Đã phát thuốc cho Bệnh nhân nên bạn không thể sửa phiếu");
					}
					else
					{
						new frm_AddCapPhatThuocNoiTru(this.KIEU_THUOC_VT, this.loaiphieu)
						{
							m_Action = action.Update,
							dtList = this.dtList,
							StaffId = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdNhanvien].Value, -1),
							DepartmentId = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdKhoaLinh].Value, -1),
							_IDCAPPHAT = this._ID_CAPPHAT
						}.ShowDialog();
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.modifyActButtons();
			}
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x001CEF00 File Offset: 0x001CD100
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x001CEF0C File Offset: 0x001CD10C
		private bool DAPHATTHUOC_BENHNHAN()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOITRU_XACNHANDALINH_KHIXACNHANDONTHUOC", "0", false);
				if (a == "1")
				{
					result = false;
				}
				else
				{
					result = (new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.IdCapphatColumn).IsEqualTo(this._ID_CAPPHAT).And(TPhieuCapphatChitiet.DaLinhColumn).IsEqualTo(1).ExecuteSingle<TPhieuCapphatChitiet>() != null);
				}
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x001CEFA8 File Offset: 0x001CD1A8
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					this._ID_CAPPHAT = -1;
					if (this.grdList.CurrentRow != null && this.grdList.RecordCount > 0)
					{
						if (this.grdList.CurrentRow.RowType == RowType.Record)
						{
							this._ID_CAPPHAT = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdCapphat].Value, -1);
							this.dtDrugList = SPs.ThuocNoitruLaychitietPhieutonghopThuocnoitru(new int?(this._ID_CAPPHAT), new int?(Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdKhoXuat].Value, -1))).GetDataSet().Tables[0];
							this.grdDrugList.DataSource = this.dtDrugList.DefaultView;
							int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdKhoXuat].Value, -1);
							if (num > 0)
							{
								this.cboKhoxuat.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoxuat, num.ToString());
							}
						}
					}
					else if (this.dtDrugList != null)
					{
						this.dtDrugList.Rows.Clear();
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.modifyActButtons();
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x001CF178 File Offset: 0x001CD378
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu để xác nhận");
				}
				else
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
					if (tphieuCapphatNoitru == null)
					{
						Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
					}
					else if (this.DAPHATTHUOC_BENHNHAN())
					{
						Utility.ShowMsg("Đã phát thuốc cho Bệnh nhân nên bạn không thể xác nhận phiếu");
					}
					else if (this.cboKhoxuat.Items.Count <= 0 || this.cboKhoxuat.SelectedValue.ToString() == "-1" || this.cboKhoxuat.SelectedIndex <= -1)
					{
						Utility.ShowMsg("Bạn cần chọn kho xuất");
						this.cboKhoxuat.Focus();
					}
					else
					{
						short id_KHO = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1);
						if (Utility.AcceptQuestion(string.Format("Bạn có muốn lấy thuốc từ kho {0} để cấp cho phiếu đang chọn hay không?", this.cboKhoxuat.Text), "Xác nhận ", true))
						{
							ActionResult actionResult = new CapphatThuocKhoa().XacnhanphieuCapphatNoitru((long)this._ID_CAPPHAT, id_KHO, this.dtNgayPhatThuoc.Value);
							ActionResult actionResult2 = actionResult;
							switch (actionResult2)
							{
							case ActionResult.Error:
								Utility.ShowMsg("Có lỗi trong quá trình cấp phát thuốc");
								break;
							case ActionResult.Exceed:
								Utility.ShowMsg("Có lỗi trong quá trình cập nhật trạng thái đơn thuốc");
								break;
							case ActionResult.Exception:
							case ActionResult.ExistedRecord:
								break;
							case ActionResult.Success:
							{
								Utility.ShowMsg("Xác nhận cấp phát thuốc thành công");
								DataRow dataRow = Utility.FetchOnebyCondition(this.dtList, "ID_CAPPHAT=" + this._ID_CAPPHAT);
								if (dataRow != null)
								{
									dataRow[TPhieuCapphatNoitru.Columns.IdKhoXuat] = -1;
									dataRow["TRANG_THAI"] = 1;
									dataRow["ten_trangthai"] = "Đã cấp phát";
									this.dtList.AcceptChanges();
								}
								this.ProcessStatus();
								break;
							}
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg("Số thuốc trong kho không đủ để cấp phát\nVui lòng bấm vào nút Kiểm tra thuốc trong kho bên cạnh để xem chi tiết thuốc còn thiếu");
								break;
							default:
								if (actionResult2 == (ActionResult)16)
								{
									Utility.ShowMsg("Phiếu này đã bị người khác vừa thay đổi. Bạn cần nhấn lại nút tìm kiếm để kiểm tra lại tình trạng tồn tại của phiếu");
								}
								break;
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
				this.modifyActButtons();
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x001CF3F0 File Offset: 0x001CD5F0
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpToDate.Value < this.dtpFromDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x001CF43C File Offset: 0x001CD63C
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x001CF488 File Offset: 0x001CD688
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu để xóa");
				}
				else
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
					if (tphieuCapphatNoitru == null)
					{
						Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
					}
					else if (this.DAPHATTHUOC_BENHNHAN())
					{
						Utility.ShowMsg("Đã phát thuốc cho Bệnh nhân nên bạn không thể xóa phiếu");
					}
					else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa phiếu lĩnh thuốc nội trú đang chọn hay không?", "Xác nhận xóa", true))
					{
						ActionResult actionResult = new CapphatThuocKhoa().XoaPhieuCapPhatNoiTru(this._ID_CAPPHAT);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								if (this.dtDrugList != null)
								{
									this.dtDrugList.Rows.Clear();
								}
								DataRow[] array = this.dtList.Select(TPhieuCapphatNoitru.Columns.IdCapphat + " = " + this._ID_CAPPHAT);
								this.dtList.Rows.Remove(array[0]);
								this.dtList.AcceptChanges();
							}
						}
						else
						{
							Utility.ShowMsg("Có lỗi trong quá trình xóa dữ liệu");
						}
					}
				}
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xóa dữ liệu /n" + arg);
			}
			finally
			{
				this.modifyActButtons();
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x001CF610 File Offset: 0x001CD810
		private void frm_PhieucapphatNoitruQ_KeyUp(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x001CF614 File Offset: 0x001CD814
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu để in");
				}
				else
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuCapphatNoitru.Columns.IdCapphat));
					DataTable dataTable = SPs.ThuocNoitruLaydulieuinphieulinhthuocnoitru(new int?(num)).GetDataSet().Tables[0];
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(num);
					if (tphieuCapphatNoitru != null)
					{
						thuoc_baocao.Inphieutonghoplinhthuocnoitru(tphieuCapphatNoitru, dataTable);
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy dữ liệu");
			}
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x001CF6B0 File Offset: 0x001CD8B0
		private void cmdCancelConfirm_Click(object sender, EventArgs e)
		{
			this.PerformCancelConfirmAction();
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x001CF6BC File Offset: 0x001CD8BC
		private void PerformCancelConfirmAction()
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn phiếu để hủy xác nhận");
				}
				else if (this._ID_CAPPHAT != -1)
				{
					TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
					if (tphieuCapphatNoitru == null)
					{
						Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
					}
					else if (this.DAPHATTHUOC_BENHNHAN())
					{
						Utility.ShowMsg("Đã phát thuốc cho Bệnh nhân nên bạn không thể hủy xác nhận phiếu");
					}
					else if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận cấp phát thuốc cho phiếu đang chọn không?", "Xác nhận hủy cấp phát theo phiếu ", true))
					{
						short id_KHO = Utility.Int16Dbnull(this.grdList.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.IdKhoXuat].Value, -1);
						string str = "";
						ActionResult actionResult = new CapphatThuocKhoa().HuyXacnhanphieuCapphatNoitru((long)this._ID_CAPPHAT, id_KHO, ref str);
						ActionResult actionResult2 = actionResult;
						switch (actionResult2)
						{
						case ActionResult.Error:
							Utility.ShowMsg("Không tìm thấy chi tiết trong bảng đơn thuốc chi tiết. Đề nghị bug lại dữ liệu");
							break;
						case ActionResult.Exceed:
							Utility.ShowMsg("Không xóa hết dữ liệu chi tiết của lần cấp phát bệnh nhân. Bug lại code");
							break;
						case ActionResult.Exception:
							Utility.ShowMsg("Lỗi exception:\n" + str);
							break;
						case ActionResult.ExistedRecord:
							break;
						case ActionResult.Success:
						{
							DataRow dataRow = Utility.FetchOnebyCondition(this.dtList, "ID_CAPPHAT=" + this._ID_CAPPHAT);
							if (dataRow != null)
							{
								dataRow[TPhieuCapphatNoitru.Columns.IdKhoXuat] = -1;
								dataRow["TRANG_THAI"] = 0;
								dataRow["ten_trangthai"] = "Chưa cấp phát";
								this.dtList.AcceptChanges();
							}
							this.ProcessStatus();
							Utility.ShowMsg("Đã thực hiện hủy cấp phát thuốc theo phiếu thành công!");
							break;
						}
						default:
							if (actionResult2 == (ActionResult)16)
							{
								Utility.ShowMsg("Phiếu này đã bị người khác vừa thay đổi. Bạn cần nhấn lại nút tìm kiếm để kiểm tra lại tình trạng tồn tại của phiếu");
							}
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString().Trim());
			}
			finally
			{
				this.modifyActButtons();
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x001CF900 File Offset: 0x001CDB00
		private void ProcessStatus()
		{
			try
			{
				foreach (object obj in this.dtList.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Convert.ToInt32(dataRow["TRANG_THAI"]) == 0)
					{
						dataRow["ten_trangthai"] = "Chưa duyệt";
						dataRow["MOTA_THEM"] = "Chưa được kho dược phát thuốc";
					}
					else
					{
						dataRow["ten_trangthai"] = "Đã duyệt";
						if (Convert.ToInt32(dataRow["DA_LINH"]) == 0)
						{
							dataRow["MOTA_THEM"] = "Chưa phát thuốc cho Bệnh nhân";
						}
						else if (Convert.ToInt32(dataRow["DA_LINH"]) == Convert.ToInt32(dataRow["TOTAL"]))
						{
							dataRow["MOTA_THEM"] = "Đã phát thuốc cho tất cả Bệnh nhân";
						}
						else
						{
							dataRow["MOTA_THEM"] = "Đang phát thuốc cho các Bệnh nhân";
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x001CFA6C File Offset: 0x001CDC6C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtpToDate.Enabled = (this.dtpFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x001CFAA0 File Offset: 0x001CDCA0
		private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.bln_hasloaded)
			{
				this.LoadThongTinNhanVienTheoKhoa();
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x001CFAC4 File Offset: 0x001CDCC4
		private void frm_PhieucapphatNoitruQ_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			else if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdInsert.PerformClick();
			}
			else if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdUpdate.PerformClick();
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdConfirm.PerformClick();
			}
			else if (e.Control && e.KeyCode == Keys.H)
			{
				this.cmdCancelConfirm.PerformClick();
			}
			else if (e.KeyCode == Keys.Delete)
			{
				this.cmdDelete.PerformClick();
			}
			else if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x001CFC14 File Offset: 0x001CDE14
		private void grdDrugList_SelectionChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x001CFC17 File Offset: 0x001CDE17
		private void grdPres_SelectionChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x001CFC1A File Offset: 0x001CDE1A
		private void grdList_SelectionChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x001CFC1D File Offset: 0x001CDE1D
		private void cmdXacNhan_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x001CFC20 File Offset: 0x001CDE20
		private void cmdSelectStock_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x001CFC24 File Offset: 0x001CDE24
		private void cboKhoxuat_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.bln_hasloaded)
				{
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x001CFC5C File Offset: 0x001CDE5C
		private void cmdCheck_Click(object sender, EventArgs e)
		{
			if (this.cboKhoxuat.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn cần chọn kho xuất");
				this.cboKhoxuat.Focus();
			}
			else
			{
				TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(this._ID_CAPPHAT);
				if (tphieuCapphatNoitru == null)
				{
					Utility.ShowMsg("Phiếu bạn chọn đã bị người khác tác động xóa mất. Đề nghị nhấn tìm kiếm để thử kiểm tra lại");
				}
				else
				{
					switch (new CapphatThuocKhoa().Kiemtratonthuoc((long)this._ID_CAPPHAT, Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1)))
					{
					case ActionResult.Success:
						Utility.ShowMsg("Thuốc trong kho còn đủ để cấp phát");
						break;
					case ActionResult.UNKNOW:
						Utility.ShowMsg("Tồn tại thuốc trong đơn cấp phát đã bị xóa khỏi bảng danh mục thuốc. Mời bạn kiểm tra lại!");
						break;
					}
				}
			}
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x001CFD2C File Offset: 0x001CDF2C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._DuocNoitruProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x040018F5 RID: 6389
		private int _ID_CAPPHAT = -1;

		// Token: 0x040018F6 RID: 6390
		private DataTable dtDrugList = new DataTable();

		// Token: 0x040018F7 RID: 6391
		private DataTable dtList = new DataTable();

		// Token: 0x040018F8 RID: 6392
		private DataTable dtStaff = new DataTable();

		// Token: 0x040018F9 RID: 6393
		private DataTable m_dtDataDepartment = new DataTable();

		// Token: 0x040018FA RID: 6394
		private string Noisudung = "KHOA";

		// Token: 0x040018FB RID: 6395
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040018FC RID: 6396
		private int loaiphieu = 0;

		// Token: 0x040018FD RID: 6397
		private DataTable m_dtStockList = new DataTable();

		// Token: 0x040018FE RID: 6398
		private bool bln_hasloaded = false;
	}
}
