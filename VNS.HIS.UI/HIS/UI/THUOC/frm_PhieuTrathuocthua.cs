using System;
using System.Collections.Generic;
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
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AF RID: 175
	public partial class frm_PhieuTrathuocthua : Form
	{
		// Token: 0x06000E4D RID: 3661 RVA: 0x001C366C File Offset: 0x001C186C
		public frm_PhieuTrathuocthua(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieuCapphatThuocTonghop_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.mnuViewDetail.Click += this.mnuViewDetail_Click;
			this.optAll.CheckedChanged += this._CheckedChanged;
			this.optChuaxacnhan.CheckedChanged += this._CheckedChanged;
			this.optDaxacnhan.CheckedChanged += this._CheckedChanged;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.cmdInphieu.Click += this.cmdInphieu_Click;
			this.CauHinh();
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x001C37EC File Offset: 0x001C19EC
		private void cmdInphieu_Click(object sender, EventArgs e)
		{
			int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
			TPhieutrathuocthua tphieutrathuocthua = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(keyValue);
			if (tphieutrathuocthua != null)
			{
				thuoc_baocao.InPhieutrathuocthua(tphieutrathuocthua, "PHIẾU TRẢ THUỐC THỪA", globalVariables.SysDate);
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x001C3838 File Offset: 0x001C1A38
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.grdList_SelectionChanged(sender, e);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x001C3844 File Offset: 0x001C1A44
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x001C3848 File Offset: 0x001C1A48
		private void mnuViewDetail_Click(object sender, EventArgs e)
		{
			if (this.mnuViewDetail.Checked)
			{
				this.grdChitiet.BringToFront();
			}
			else
			{
				this.grdChitiet.SendToBack();
			}
			Application.DoEvents();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x001C3888 File Offset: 0x001C1A88
		private void frm_PhieuCapphatThuocTonghop_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdUpdatePhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInphieu.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x001C3962 File Offset: 0x001C1B62
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x001C396C File Offset: 0x001C1B6C
		private void TIMKIEM_THONGTIN()
		{
			byte value = 2;
			if (this.optDaxacnhan.Checked)
			{
				value = 1;
			}
			if (this.optChuaxacnhan.Checked)
			{
				value = 0;
			}
			this.m_dtPhieutrathuocthua = DuocNoitru.ThuocNoitruTimkiemPhieutrathuocthua(new int?(Utility.Int32Dbnull(this.txtId.Text, -1)), this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new byte?(Utility.Bool2byte(this.chkTheongaytra.Checked)), new int?(Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1)), new int?(Utility.Int32Dbnull(this.txtKhothuoc.MyID, -1)), new int?(Utility.Int32Dbnull(this.txtNguoitra.MyID, -1)), new int?(Utility.Int32Dbnull(this.txtNguoinhan.MyID, -1)), new byte?(value), this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtPhieutrathuocthua, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDetail != null)
			{
				this.m_dtDetail.Clear();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x001C3B04 File Offset: 0x001C1D04
		private void ModifyCommand()
		{
			this.cmdThemPhieuNhap.Enabled = true;
			if (this.grdList.RowCount <= 0 || this.grdList.CurrentRow == null || this.grdList.CurrentRow.RowType != RowType.Record)
			{
				this.cmdUpdatePhieuNhap.Enabled = false;
				this.cmdXoaPhieuNhap.Enabled = false;
				this.cmdNhapKho.Enabled = false;
				this.cmdHuychuyenkho.Enabled = false;
				this.cmdInphieu.Enabled = false;
			}
			else
			{
				this.cmdInphieu.Enabled = true;
				int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.TrangThai), 0);
				this.cmdXoaPhieuNhap.Enabled = (num == 0);
				this.cmdUpdatePhieuNhap.Enabled = this.cmdXoaPhieuNhap.Enabled;
				this.cmdNhapKho.Enabled = (num == 0);
				this.cmdHuychuyenkho.Enabled = !this.cmdNhapKho.Enabled;
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x001C3C16 File Offset: 0x001C1E16
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x001C3C20 File Offset: 0x001C1E20
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x001C3C54 File Offset: 0x001C1E54
		private bool InValiUpdateXoa()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
			SqlQuery sqlQuery = new Select().From(TPhieutrathuocthua.Schema).Where(TPhieutrathuocthua.Columns.TrangThai).IsEqualTo(1).And(TPhieutrathuocthua.Columns.Id).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu trả thuốc thừa đã được xác nhận nên bạn không thể sửa hoặc xóa thông tin", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x001C3CE4 File Offset: 0x001C1EE4
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
			if (this.InValiUpdateXoa())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa phiếu trả thuốc thừa với mã phiếu {0}\n hay không?", num), "Thông báo", true))
				{
					ActionResult actionResult = new Trathuocthua().XoaPhieuTrathuocthua(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdList.CurrentRow.Delete();
							this.grdList.UpdateData();
							this.m_dtPhieutrathuocthua.AcceptChanges();
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn xóa thông tin phiếu trả thuốc thừa thành công", false);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x001C3DCF File Offset: 0x001C1FCF
		private void frm_PhieuCapphatThuocTonghop_Load(object sender, EventArgs e)
		{
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x001C3DF8 File Offset: 0x001C1FF8
		private void InitData()
		{
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			this.txtKhoanoitru.Init(dataTable, new List<string>
			{
				DmucKhoaphong.Columns.IdKhoaphong,
				DmucKhoaphong.Columns.MaKhoaphong,
				DmucKhoaphong.Columns.TenKhoaphong
			});
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
			}
			else
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
			}
			this.txtKhothuoc.Init(this.m_dtKhoNhan, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			DataTable dataTable2 = THU_VIEN_CHUNG.Laydanhsachnhanvien("ALL");
			this.txtNguoinhan.Init(dataTable2, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.txtNguoitra.Init(dataTable2, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.b_Hasloaded = true;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x001C3F48 File Offset: 0x001C2148
		private void AutocompleteKhoanoitru()
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x001C3F4C File Offset: 0x001C214C
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn đã chắc chắn muốn xác nhận trả thuốc thừa từ phiếu đang chọn hay không?\nSau khi xác nhận, dữ liệu thuốc sẽ được cộng vào kho nhận", "Thông báo", true))
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
					TPhieutrathuocthua tphieutrathuocthua = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(keyValue);
					if (tphieutrathuocthua != null)
					{
						DateTime dateTime = globalVariables.SysDate;
						frm_ChonngayXacnhan frm_ChonngayXacnhan = new frm_ChonngayXacnhan();
						frm_ChonngayXacnhan.pdt_InputDate = tphieutrathuocthua.NgayLapphieu;
						frm_ChonngayXacnhan.ShowDialog();
						if (!frm_ChonngayXacnhan.b_Cancel)
						{
							dateTime = frm_ChonngayXacnhan.pdt_InputDate;
							string text = frm_ChonngayXacnhan.txtNhanvien.Text;
							tphieutrathuocthua.NgayTra = new DateTime?(dateTime);
							tphieutrathuocthua.NguoiTra = new short?(Utility.Int16Dbnull(frm_ChonngayXacnhan.txtNhanvien.MyID, -1));
							ActionResult actionResult = new Trathuocthua().Xacnhanphieutrathuocthua(tphieutrathuocthua);
							ActionResult actionResult2 = actionResult;
							switch (actionResult2)
							{
							case ActionResult.Error:
								break;
							case ActionResult.Exceed:
								Utility.ShowMsg("Một số chi tiết thuốc không tồn tại nên hệ thống không thể xác nhận. Đề nghị bạn kiểm tra lại");
								break;
							case ActionResult.Exception:
							case ActionResult.ExistedRecord:
								break;
							case ActionResult.Success:
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Trả thuốc thừa từ khoa nội trú về kho thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NgayTra].Value = dateTime;
								this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NguoiTra].Value = tphieutrathuocthua.NguoiTra;
								this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NguoiNhan].Value = globalVariables.gv_intIDNhanvien;
								this.grdList.CurrentRow.Cells["sngay_tra"].Value = dateTime.ToString("dd/MM/yyyy");
								this.grdList.CurrentRow.Cells["ten_nguoitra"].Value = text;
								this.grdList.CurrentRow.Cells["ten_nguoinhan"].Value = Utility.getTenNhanvien();
								this.grdList.CurrentRow.EndEdit();
								this.grdList.UpdateData();
								break;
							default:
								if (actionResult2 == (ActionResult)16)
								{
									Utility.ShowMsg("Dữ liệu cấp phát đã bị thay đổi nên bạn không thể xác nhận. Đề nghị nhấn nút tìm kiếm để lấy lại dữ liệu mới nhất");
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x001C426C File Offset: 0x001C246C
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x001C4278 File Offset: 0x001C2478
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdList))
			{
				int id = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
				this.m_dtDetail = DuocNoitru.ThuocNoitruLayChitietPhieutrathuocthua(id, 0);
				Utility.SetDataSourceForDataGridEx(this.grdDetail, this.m_dtDetail.Tables[0], false, true, "1=1", "");
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this.m_dtDetail.Tables[1], false, true, "1=1", "");
			}
			else
			{
				this.grdChitiet.DataSource = null;
				this.grdDetail.DataSource = null;
			}
			this.ModifyCommand();
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x001C433C File Offset: 0x001C253C
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_phieutrathuocthua frm_themmoi_phieutrathuocthua = new frm_themmoi_phieutrathuocthua(this.KIEU_THUOC_VT);
				frm_themmoi_phieutrathuocthua.m_enAction = action.Insert;
				frm_themmoi_phieutrathuocthua._OnInsertCompleted += this.frm__OnInsertCompleted;
				frm_themmoi_phieutrathuocthua.m_dtData = this.m_dtPhieutrathuocthua;
				frm_themmoi_phieutrathuocthua.idPhieutra = -1L;
				frm_themmoi_phieutrathuocthua.ShowDialog();
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x001C43D8 File Offset: 0x001C25D8
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiUpdateXoa())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
					frm_themmoi_phieutrathuocthua frm_themmoi_phieutrathuocthua = new frm_themmoi_phieutrathuocthua(this.KIEU_THUOC_VT);
					frm_themmoi_phieutrathuocthua.m_enAction = action.Update;
					frm_themmoi_phieutrathuocthua.m_dtData = this.m_dtPhieutrathuocthua;
					frm_themmoi_phieutrathuocthua._OnInsertCompleted += this.frm__OnInsertCompleted;
					frm_themmoi_phieutrathuocthua.idPhieutra = (long)num;
					frm_themmoi_phieutrathuocthua.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x001C44A0 File Offset: 0x001C26A0
		private void frm__OnInsertCompleted(long idcapphat)
		{
			Utility.GotoNewRowJanus(this.grdList, TPhieutrathuocthua.Columns.Id, idcapphat.ToString());
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x001C44BB File Offset: 0x001C26BB
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x001C44C0 File Offset: 0x001C26C0
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x001C44F0 File Offset: 0x001C26F0
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu trả thuốc từ khoa nội trú về kho hay không?", "Thông báo", true))
				{
					string text = "";
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieutrathuocthua.Columns.Id), -1);
					TPhieutrathuocthua tphieutrathuocthua = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(keyValue);
					if (tphieutrathuocthua != null)
					{
						switch (new Trathuocthua().HuyXacnhanphieuphieutrathuocthua(tphieutrathuocthua, ref text))
						{
						case ActionResult.Exceed:
							Utility.ShowMsg("Thuốc trong kho nhận đã được sử dụng hết nên bạn không thể hủy phiếu trả thuốc thừa");
							break;
						case ActionResult.Success:
							Utility.ShowMsg("Bạn thực hiện hủy xác nhận phiếu trả thuốc thừa từ khoa nội trú về kho thành công", "Thông báo");
							this.grdList.CurrentRow.BeginEdit();
							this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.TrangThai].Value = 0;
							this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NgayTra].Value = DBNull.Value;
							this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NguoiTra].Value = DBNull.Value;
							this.grdList.CurrentRow.Cells[TPhieutrathuocthua.Columns.NguoiNhan].Value = DBNull.Value;
							this.grdList.CurrentRow.Cells["sngay_tra"].Value = "";
							this.grdList.CurrentRow.Cells["ten_nguoitra"].Value = "";
							this.grdList.CurrentRow.Cells["ten_nguoinhan"].Value = "";
							this.grdList.CurrentRow.EndEdit();
							break;
						case ActionResult.NotEnoughDrugInStock:
							Utility.ShowMsg("Thuốc trong kho nhận đã sử dụng gần hết nên không còn đủ số lượng để hoàn trả lại khoa");
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x001C4734 File Offset: 0x001C2934
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._TrathuocthuaProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x001C4778 File Offset: 0x001C2978
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._TrathuocthuaProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._TrathuocthuaProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._TrathuocthuaProperties.QuyenXoaPhieu;
			this.cmdInphieu.Visible = PropertyLib._TrathuocthuaProperties.QuyenInphieu;
			this.cmdNhapKho.Visible = PropertyLib._TrathuocthuaProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._TrathuocthuaProperties.QuyenHuyXacNhanPhieu;
			this.chkTheongaytra.Checked = PropertyLib._TrathuocthuaProperties.Timtheongaytra;
		}

		// Token: 0x04001862 RID: 6242
		private bool b_Hasloaded = false;

		// Token: 0x04001863 RID: 6243
		private DataTable m_dtPhieutrathuocthua = new DataTable();

		// Token: 0x04001864 RID: 6244
		private DataSet m_dtDetail = new DataSet();

		// Token: 0x04001865 RID: 6245
		private int id_PhieuNhap = -1;

		// Token: 0x04001866 RID: 6246
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04001867 RID: 6247
		private DataTable m_dtKhoNhan = new DataTable();
	}
}
