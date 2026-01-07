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
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009F RID: 159
	public partial class frm_PhieuCapphatThuocKhoa : Form
	{
		// Token: 0x06000C52 RID: 3154 RVA: 0x00188DC4 File Offset: 0x00186FC4
		public frm_PhieuCapphatThuocKhoa(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieuCapphatThuocTonghop_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.CauHinh();
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00188EA4 File Offset: 0x001870A4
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

		// Token: 0x06000C54 RID: 3156 RVA: 0x00188F7E File Offset: 0x0018717E
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00188F88 File Offset: 0x00187188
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
			string maKho = "-1";
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", -1, Utility.Int32Dbnull(this.cboKhoaLinh.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhonhan.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, "ALL", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 6, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00189110 File Offset: 0x00187310
		private void ModifyCommand()
		{
			this.cmdThemPhieuNhap.Enabled = true;
			if (this.grdList.RowCount <= 0 || this.grdList.CurrentRow == null || this.grdList.CurrentRow.RowType != RowType.Record)
			{
				this.cmdUpdatePhieuNhap.Enabled = false;
				this.cmdXoaPhieuNhap.Enabled = false;
				this.cmdNhapKho.Enabled = false;
				this.cmdHuychuyenkho.Enabled = false;
				this.cmdInPhieuNhapKho.Enabled = false;
			}
			else
			{
				this.cmdInPhieuNhapKho.Enabled = true;
				int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0);
				this.cmdXoaPhieuNhap.Enabled = (num == 0);
				this.cmdUpdatePhieuNhap.Enabled = this.cmdXoaPhieuNhap.Enabled;
				this.cmdNhapKho.Enabled = (num == 0);
				this.cmdHuychuyenkho.Enabled = !this.cmdNhapKho.Enabled;
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00189222 File Offset: 0x00187422
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0018922C File Offset: 0x0018742C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00189260 File Offset: 0x00187460
		private bool IsValid4UpdateDelete()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu đang chọn đã được xác nhận cấp phát cho khoa, Bạn không thể sửa hoặc xóa thông tin", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x001892F0 File Offset: 0x001874F0
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.IsValid4UpdateDelete())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu cấp phát với mã phiếu {0} hay không?", num), "Thông báo", true))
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
							Utility.ShowMsg("Bạn xóa thông tin phiếu cấp phát thành công", "Thông báo", MessageBoxIcon.Asterisk);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x001893AB File Offset: 0x001875AB
		private void frm_PhieuCapphatThuocTonghop_Load(object sender, EventArgs e)
		{
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x001893D4 File Offset: 0x001875D4
		private void InitData()
		{
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhonhan = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhonhan = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhoxuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", true);
			DataBinding.BindDataCombobox(this.cboKhoaLinh, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa lĩnh---", true);
			this.b_Hasloaded = true;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x001894A8 File Offset: 0x001876A8
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				if (Utility.Byte2Bool(tphieuNhapxuatthuoc.DuTru.Value))
				{
					thuoc_phieuin_nhapxuat.InphieuDutru(num, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
				}
				else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO _2LIEN", "0", false) == "1")
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "PHIẾU XUẤT THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
				else
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00189558 File Offset: 0x00187758
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xác nhận phiếu cấp phát thuốc-khoa đang chọn hay không?", "Thông báo", true))
				{
					string str = "";
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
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
						switch (new CapphatThuocKhoa().XacNhanPhieuCapphatThuoc(tphieuNhapxuatthuoc, dateTime, ref str))
						{
						case ActionResult.Exceed:
							Utility.ShowMsg("Không có thuốc trong kho xuất nên không thể xác nhận phiếu xuất\n" + str);
							break;
						case ActionResult.Success:
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Đã xác nhận phiếu cấp phát thuốc-khoa thành công", false);
							this.grdList.CurrentRow.BeginEdit();
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
							this.grdList.CurrentRow.EndEdit();
							break;
						case ActionResult.NotEnoughDrugInStock:
							Utility.ShowMsg("Thuốc trong kho xuất không còn đủ số lượng nên không thể xác nhận phiếu xuất\n" + str);
							break;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.cmdNhapKho.Enabled = true;
				this.ModifyCommand();
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x001897C4 File Offset: 0x001879C4
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x001897D0 File Offset: 0x001879D0
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				int value = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(value));
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, true, true, "1=1", "");
			}
			else
			{
				this.grdPhieuNhapChiTiet.DataSource = null;
			}
			this.ModifyCommand();
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00189874 File Offset: 0x00187A74
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_phieuxuatthuoctutruc frm_themmoi_phieuxuatthuoctutruc = new frm_themmoi_phieuxuatthuoctutruc();
				frm_themmoi_phieuxuatthuoctutruc.m_enAction = action.Insert;
				frm_themmoi_phieuxuatthuoctutruc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_phieuxuatthuoctutruc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_phieuxuatthuoctutruc.grdList = this.grdList;
				frm_themmoi_phieuxuatthuoctutruc.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_phieuxuatthuoctutruc.ShowDialog();
				if (frm_themmoi_phieuxuatthuoctutruc.b_Cancel)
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

		// Token: 0x06000C62 RID: 3170 RVA: 0x0018993C File Offset: 0x00187B3C
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_phieuxuatthuoctutruc frm_themmoi_phieuxuatthuoctutruc = new frm_themmoi_phieuxuatthuoctutruc();
					frm_themmoi_phieuxuatthuoctutruc.m_enAction = action.Update;
					frm_themmoi_phieuxuatthuoctutruc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_phieuxuatthuoctutruc.grdList = this.grdList;
					frm_themmoi_phieuxuatthuoctutruc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_phieuxuatthuoctutruc.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_phieuxuatthuoctutruc.ShowDialog();
					if (frm_themmoi_phieuxuatthuoctutruc.b_Cancel)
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

		// Token: 0x06000C63 RID: 3171 RVA: 0x00189A34 File Offset: 0x00187C34
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00189A38 File Offset: 0x00187C38
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00189A68 File Offset: 0x00187C68
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy xác nhận phiếu cấp phát thuốc-khoa đang chọn hay không?", "Thông báo", true))
				{
					string text = "";
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						switch (new CapphatThuocKhoa().HuyXacNhanPhieuCapphatThuoc(tphieuNhapxuatthuoc, ref text))
						{
						case ActionResult.Exceed:
							Utility.ShowMsg("Thuốc trong kho nhập đã được sử dụng hết nên bạn không thể hủy phiếu cấp phát", "Thông báo lỗi", MessageBoxIcon.Hand);
							break;
						case ActionResult.Success:
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn thực hiện hủy xác nhận phiếu cấp phát thành công", false);
							this.grdList.CurrentRow.BeginEdit();
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
							this.grdList.CurrentRow.EndEdit();
							break;
						case ActionResult.NotEnoughDrugInStock:
							Utility.ShowMsg("Thuốc trong kho nhập đã gần hết nên bạn không thể hủy phiếu cấp phát", "Thông báo lỗi", MessageBoxIcon.Hand);
							break;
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

		// Token: 0x06000C66 RID: 3174 RVA: 0x00189C5C File Offset: 0x00187E5C
		private void cboKhoaLinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoaLinh.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhonhan.Select("ID_KHOAPHONG=" + str);
					DataTable dataTable = this.m_dtKhonhan.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhonhan, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "--Chọn tủ thuốc--", true);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhonhan.SelectedIndex = 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00189D20 File Offset: 0x00187F20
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

		// Token: 0x06000C68 RID: 3176 RVA: 0x00189D64 File Offset: 0x00187F64
		private void CauHinh()
		{
			this.cmdNhapKho.Visible = PropertyLib._DuocNoitruProperties.Xacnhan;
			this.cmdHuychuyenkho.Visible = PropertyLib._DuocNoitruProperties.Huyxacnhan;
		}

		// Token: 0x04001557 RID: 5463
		private bool b_Hasloaded = false;

		// Token: 0x04001558 RID: 5464
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x04001559 RID: 5465
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x0400155A RID: 5466
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400155B RID: 5467
		private DataTable m_dtKhoXuat;

		// Token: 0x0400155C RID: 5468
		private DataTable m_dtKhonhan;

		// Token: 0x0400155D RID: 5469
		private DataTable m_KhoaLinh = new DataTable();

		// Token: 0x0400155E RID: 5470
		private int id_PhieuNhap = -1;
	}
}
