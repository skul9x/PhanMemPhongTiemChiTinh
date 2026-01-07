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
	// Token: 0x0200009A RID: 154
	public partial class frm_PhieuHuythuoc : Form
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x00175A10 File Offset: 0x00173C10
		public frm_PhieuHuythuoc(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddDays(-7.0);
			this.dtToDate.Value = globalVariables.SysDate;
			this.CauHinh();
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00175AB4 File Offset: 0x00173CB4
		private void InitEvents()
		{
			this.cmdThemPhieuNhap.Click += this.cmdThemPhieuNhap_Click;
			this.cmdUpdatePhieuNhap.Click += this.cmdUpdatePhieuNhap_Click;
			this.cmdXoaPhieuNhap.Click += this.cmdXoaPhieuNhap_Click;
			this.cmdNhapKho.Click += this.cmdNhapKho_Click;
			this.cmdHuychuyenkho.Click += this.cmdHuychuyenkho_Click;
			this.cmdInPhieuNhapKho.Click += this.cmdInPhieuNhapKho_Click;
			this.cmdCauhinh.Click += this.cmdCauhinh_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.txtSoPhieu.TextChanged += this.txtSoPhieu_TextChanged;
			this.txtSoPhieu.KeyDown += this.txtSoPhieu_KeyDown;
			this.cmdConfig.Click += this.cmdConfig_Click;
			base.Load += this.frm_PhieuHuythuoc_Load;
			base.KeyDown += this.frm_PhieuHuythuoc_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00175C50 File Offset: 0x00173E50
		private void frm_PhieuHuythuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000B92 RID: 2962 RVA: 0x00175D2A File Offset: 0x00173F2A
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00175D34 File Offset: 0x00173F34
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
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int32Dbnull(this.txtthuoc.MyID, -1), -1, -1, Utility.Int32Dbnull(this.cboKhohuy.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, "-1", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 7, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.NgayHoadon, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00175EB8 File Offset: 0x001740B8
		private void ModifyCommand()
		{
			bool flag = this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record;
			bool flag2 = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0) == 0;
			this.cmdUpdatePhieuNhap.Enabled = (this.cmdXoaPhieuNhap.Enabled = (flag2 && flag));
			this.cmdNhapKho.Enabled = (flag2 && flag);
			this.cmdHuychuyenkho.Enabled = !this.cmdNhapKho.Enabled;
			this.cmdInPhieuNhapKho.Enabled = flag;
			if (!Utility.isValidGrid(this.grdList))
			{
				if (Utility.isValidDatatable(this.m_dtDataPhieuChiTiet, false))
				{
					this.m_dtDataPhieuChiTiet.Rows.Clear();
				}
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00175FAB File Offset: 0x001741AB
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00175FB8 File Offset: 0x001741B8
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00175FEC File Offset: 0x001741EC
		private bool IsValid4UpdateDelete()
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Phiếu hủy thuốc đang chọn đã xác nhận, Bạn không thể sửa hoặc xóa thông tin", false);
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

		// Token: 0x06000B98 RID: 2968 RVA: 0x0017611C File Offset: 0x0017431C
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.IsValid4UpdateDelete())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa thông tin phiếu hủy thuốc với mã phiếu {0}\n hay không?", num), "Thông báo", true))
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
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn xóa thông tin phiếu hủy thuốc thành công", false);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00176207 File Offset: 0x00174407
		private void frm_PhieuHuythuoc_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.AutocompleteThuoc();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00176238 File Offset: 0x00174438
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.KieuThuocvattuColumn).IsEqualTo(this.KIEU_THUOC_VT).And(DmucThuoc.TrangThaiColumn).IsEqualTo(1).ExecuteDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x001762E0 File Offset: 0x001744E0
		private void InitData()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA();
			}
			DataBinding.BindDataCombobox(this.cboKhohuy, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", true);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00176344 File Offset: 0x00174544
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			this.id_PhieuNhap = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(this.id_PhieuNhap);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuHuythuoc(this.id_PhieuNhap, "BIÊN BẢN HỦY THUỐC", globalVariables.SysDate);
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x001763A0 File Offset: 0x001745A0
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
							string str = "";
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
							switch (new XuatThuoc().XacNhanPhieuHuy_thanhly_thuoc(tphieuNhapxuatthuoc, dateTime, ref str))
							{
							case ActionResult.Exceed:
								Utility.ShowMsg("Không có thuốc trong kho xuất nên không thể xác nhận phiếu hủy\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
								break;
							case ActionResult.Success:
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Xác nhận phiếu hủy thuốc thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.EndEdit();
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg("Thuốc trong kho xuất không còn đủ số lượng nên không thể xác nhận phiếu hủy\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
								break;
							}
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

		// Token: 0x06000B9E RID: 2974 RVA: 0x001766A0 File Offset: 0x001748A0
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x001766A4 File Offset: 0x001748A4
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

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00176748 File Offset: 0x00174948
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_phieuhuythuoc frm_themmoi_phieuhuythuoc = new frm_themmoi_phieuhuythuoc();
				frm_themmoi_phieuhuythuoc.m_enAction = action.Insert;
				frm_themmoi_phieuhuythuoc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_phieuhuythuoc.grdList = this.grdList;
				frm_themmoi_phieuhuythuoc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_phieuhuythuoc.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_phieuhuythuoc.ShowDialog();
				if (frm_themmoi_phieuhuythuoc.b_Cancel)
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

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00176810 File Offset: 0x00174A10
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_phieuhuythuoc frm_themmoi_phieuhuythuoc = new frm_themmoi_phieuhuythuoc();
					frm_themmoi_phieuhuythuoc.m_enAction = action.Update;
					frm_themmoi_phieuhuythuoc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_phieuhuythuoc.grdList = this.grdList;
					frm_themmoi_phieuhuythuoc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_phieuhuythuoc.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_phieuhuythuoc.ShowDialog();
					if (frm_themmoi_phieuhuythuoc.b_Cancel)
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

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00176908 File Offset: 0x00174B08
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0017690C File Offset: 0x00174B0C
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0017693C File Offset: 0x00174B3C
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

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00176980 File Offset: 0x00174B80
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenXoaPhieu;
			this.cmdNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._ChuyenkhoProperties.QuyenHuyXacNhanPhieu;
			this.cmdInPhieuNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenInphieu;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00176A14 File Offset: 0x00174C14
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu Hủy thuốc đang chọn này không?", "Thông báo", true))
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
								ActionResult actionResult = new XuatThuoc().HuyXacNhanPhieuHuy_thanhly_Thuoc(tphieuNhapxuatthuoc, ref text);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 != ActionResult.Error)
								{
									if (actionResult2 == ActionResult.Success)
									{
										Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn thực hiện hủy xác nhận phiếu hủy thuốc thành công", false);
										this.grdList.CurrentRow.BeginEdit();
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
										this.grdList.CurrentRow.EndEdit();
									}
								}
							}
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

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00176C5C File Offset: 0x00174E5C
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

		// Token: 0x04001458 RID: 5208
		private bool b_Hasloaded = false;

		// Token: 0x04001459 RID: 5209
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x0400145A RID: 5210
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x0400145B RID: 5211
		private int id_PhieuNhap;

		// Token: 0x0400145C RID: 5212
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400145D RID: 5213
		private DataTable m_dtKhoXuat = new DataTable();
	}
}
