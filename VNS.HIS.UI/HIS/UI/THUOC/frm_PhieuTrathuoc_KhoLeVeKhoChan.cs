using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008F RID: 143
	public partial class frm_PhieuTrathuoc_KhoLeVeKhoChan : Form
	{
		// Token: 0x060009E7 RID: 2535 RVA: 0x001403C4 File Offset: 0x0013E5C4
		public frm_PhieuTrathuoc_KhoLeVeKhoChan(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieuTrathuoc_KhoLeVeKhoChan_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.CauHinh();
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x001404A8 File Offset: 0x0013E6A8
		private void frm_PhieuTrathuoc_KhoLeVeKhoChan_KeyDown(object sender, KeyEventArgs e)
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
			if ((e.Control && e.KeyCode == Keys.P) || e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuNhapKho.PerformClick();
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

		// Token: 0x060009E9 RID: 2537 RVA: 0x00140598 File Offset: 0x0013E798
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x001405A4 File Offset: 0x0013E7A4
		private void TIMKIEM_THONGTIN()
		{
			int trangthai = -1;
			if (this.radDaNhap.Checked)
			{
				trangthai = 1;
			}
			if (this.radChuaNhapKho.Checked)
			{
				trangthai = 0;
			}
			if (this.radTatCa.Checked)
			{
				trangthai = -1;
			}
			string maKho = "-1";
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", -1, -1, Utility.Int32Dbnull(this.cboKhoNhap.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, "-1", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 4, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00140728 File Offset: 0x0013E928
		private void ModifyCommand()
		{
			bool flag = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0) == 0;
			this.cmdUpdatePhieuNhap.Enabled = (this.cmdXoaPhieuNhap.Enabled = (flag && Utility.isValidGrid(this.grdList)));
			this.cmdNhapKho.Enabled = (flag && Utility.isValidGrid(this.grdList));
			this.cmdHuychuyenkho.Enabled = (Utility.isValidGrid(this.grdList) && !this.cmdNhapKho.Enabled);
			this.cmdInPhieuNhapKho.Enabled = Utility.isValidGrid(this.grdList);
			if (!Utility.isValidGrid(this.grdList))
			{
				if (Utility.isValidDatatable(this.m_dtDataPhieuChiTiet, false))
				{
					this.m_dtDataPhieuChiTiet.Rows.Clear();
				}
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00140817 File Offset: 0x0013EA17
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00140824 File Offset: 0x0013EA24
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00140858 File Offset: 0x0013EA58
		private bool IsValid4UpdateDelete()
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Phiếu chuyển kho đã xác nhận, Bạn không thể sửa hoặc xóa thông tin", false);
				result = false;
			}
			else
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
				if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
				{
					Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00140988 File Offset: 0x0013EB88
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.IsValid4UpdateDelete())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu chuyển kho với mã phiếu {0} hay không?", num), "Thông báo", true))
				{
					ActionResult actionResult = new THUOC_NHAPKHO().XoaPhieuNhapKho(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdList.CurrentRow.Delete();
							this.grdList.UpdateData();
							this.m_dtDataNhapKho.AcceptChanges();
							Utility.ShowMsg("Bạn xóa thông tin phiếu chuyển kho thành công", "Thông báo", MessageBoxIcon.Asterisk);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00140A44 File Offset: 0x0013EC44
		private void frm_PhieuTrathuoc_KhoLeVeKhoChan_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00140AA0 File Offset: 0x0013ECA0
		private void InitData()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				});
			}
			if (this.m_dtKhoXuat.Rows.Count > 1)
			{
				DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", false);
			}
			else
			{
				DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn---", true);
			}
			DataBinding.BindDataCombobox(this.cboKhoNhap, this.m_dtKhoNhap, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho nhập---", false);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00140BA4 File Offset: 0x0013EDA4
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuTraKholeVeKhochan(num, "PHIẾU NHẬP TRẢ", globalVariables.SysDate);
			}
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00140BF0 File Offset: 0x0013EDF0
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
				if (tphieuNhapxuatthuoc != null)
				{
					if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 1)
					{
						if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
						{
							Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
						}
						else
						{
							string text = "";
							DateTime dateTime = globalVariables.SysDate;
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "1")
							{
								frm_ChonngayXacnhan frm_ChonngayXacnhan = new frm_ChonngayXacnhan();
								frm_ChonngayXacnhan.pdt_InputDate = tphieuNhapxuatthuoc.NgayHoadon;
								frm_ChonngayXacnhan.ShowDialog();
								if (frm_ChonngayXacnhan.b_Cancel)
								{
									return;
								}
								dateTime = frm_ChonngayXacnhan.pdt_InputDate;
							}
							switch (new PhieuTraLai().XacNhanTraLaiKhoLeVeKhoChan(tphieuNhapxuatthuoc, dateTime, ref text))
							{
							case ActionResult.Exceed:
								Utility.ShowMsg("Không có " + this.ten_kieuthuoc_vt + " trong kho xuất nên không thể xác nhận phiếu xuất\n" + text, "Thông báo lỗi", MessageBoxIcon.Exclamation);
								break;
							case ActionResult.Success:
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Trả thuốc từ kho lẻ về kho chẵn thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.EndEdit();
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg(this.ten_kieuthuoc_vt + " trong kho xuất không còn đủ số lượng nên không thể xác nhận phiếu xuất\n" + text, "Thông báo lỗi", MessageBoxIcon.Exclamation);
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

		// Token: 0x060009F4 RID: 2548 RVA: 0x00140F08 File Offset: 0x0013F108
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00140F0C File Offset: 0x0013F10C
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				int value = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(value));
				Utility.SetDataSourceForDataGridEx(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
			}
			else
			{
				this.grdPhieuNhapChiTiet.DataSource = null;
			}
			this.ModifyCommand();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00140FB0 File Offset: 0x0013F1B0
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_PhieutrathuocKholeVeKhoChan frm_themmoi_PhieutrathuocKholeVeKhoChan = new frm_themmoi_PhieutrathuocKholeVeKhoChan();
				frm_themmoi_PhieutrathuocKholeVeKhoChan.m_enAction = action.Insert;
				frm_themmoi_PhieutrathuocKholeVeKhoChan.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_PhieutrathuocKholeVeKhoChan.grdList = this.grdList;
				frm_themmoi_PhieutrathuocKholeVeKhoChan.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_PhieutrathuocKholeVeKhoChan.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_PhieutrathuocKholeVeKhoChan.ShowDialog();
				if (frm_themmoi_PhieutrathuocKholeVeKhoChan.b_Cancel)
				{
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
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

		// Token: 0x060009F7 RID: 2551 RVA: 0x00141078 File Offset: 0x0013F278
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_PhieutrathuocKholeVeKhoChan frm_themmoi_PhieutrathuocKholeVeKhoChan = new frm_themmoi_PhieutrathuocKholeVeKhoChan();
					frm_themmoi_PhieutrathuocKholeVeKhoChan.m_enAction = action.Update;
					frm_themmoi_PhieutrathuocKholeVeKhoChan.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_PhieutrathuocKholeVeKhoChan.grdList = this.grdList;
					frm_themmoi_PhieutrathuocKholeVeKhoChan.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_PhieutrathuocKholeVeKhoChan.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_PhieutrathuocKholeVeKhoChan.ShowDialog();
					if (frm_themmoi_PhieutrathuocKholeVeKhoChan.b_Cancel)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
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

		// Token: 0x060009F8 RID: 2552 RVA: 0x00141170 File Offset: 0x0013F370
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00141174 File Offset: 0x0013F374
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x001411A4 File Offset: 0x0013F3A4
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._ChuyenkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x001411E8 File Offset: 0x0013F3E8
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenXoaPhieu;
			this.cmdNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._ChuyenkhoProperties.QuyenHuyXacNhanPhieu;
			this.cmdInPhieuNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenInphieu;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0014127C File Offset: 0x0013F47C
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy xác nhận phiếu trả thuốc đang chọn hay không?", "Thông báo", true))
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 0)
						{
							if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiXacnhan) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
							{
								Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
							}
							else
							{
								string text = "";
								switch (new PhieuTraLai().HuyXacNhanPhieuTralaiKho(tphieuNhapxuatthuoc, ref text))
								{
								case ActionResult.Exceed:
									Utility.ShowMsg("Thuốc trong kho nhận đã được sử dụng hết nên bạn không thể hủy phiếu trả", "Thông báo lỗi", MessageBoxIcon.Hand);
									break;
								case ActionResult.Success:
									Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Hủy trả thuốc từ kho lẻ về kho chẵn thành công", false);
									this.grdList.CurrentRow.BeginEdit();
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
									this.grdList.CurrentRow.EndEdit();
									break;
								case ActionResult.NotEnoughDrugInStock:
									Utility.ShowMsg("Thuốc trong kho nhận(chẵn) đã được sử dụng nên không đủ số lượng để hoàn trả lại kho xuất(lẻ)", "Thông báo lỗi", MessageBoxIcon.Hand);
									break;
								}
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

		// Token: 0x060009FD RID: 2557 RVA: 0x00141508 File Offset: 0x0013F708
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._ChuyenkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04001206 RID: 4614
		private bool b_Hasloaded = false;

		// Token: 0x04001207 RID: 4615
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x04001208 RID: 4616
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001209 RID: 4617
		private int id_PhieuNhap;

		// Token: 0x0400120A RID: 4618
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400120B RID: 4619
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x0400120C RID: 4620
		private DataTable m_dtKhoNhap;

		// Token: 0x0400120D RID: 4621
		private DataTable m_dtKhoXuat = new DataTable();
	}
}
