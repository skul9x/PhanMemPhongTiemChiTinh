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
	// Token: 0x020000A0 RID: 160
	public partial class frm_PhieuTrathuocKhoaveKho : Form
	{
		// Token: 0x06000C6B RID: 3179 RVA: 0x0018B82C File Offset: 0x00189A2C
		public frm_PhieuTrathuocKhoaveKho(string KIEU_THUOC_VT)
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

		// Token: 0x06000C6C RID: 3180 RVA: 0x0018B90C File Offset: 0x00189B0C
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

		// Token: 0x06000C6D RID: 3181 RVA: 0x0018B9E6 File Offset: 0x00189BE6
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0018B9F0 File Offset: 0x00189BF0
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
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", -1, Utility.Int32Dbnull(this.cboKhoaLinh.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoTra.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoNhan.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, "ALL", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 5, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0018BB78 File Offset: 0x00189D78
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

		// Token: 0x06000C70 RID: 3184 RVA: 0x0018BC8A File Offset: 0x00189E8A
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0018BC94 File Offset: 0x00189E94
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0018BCC8 File Offset: 0x00189EC8
		private bool InValiUpdateXoa()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu trả đã được xác nhận, Bạn không thể sửa hoặc xóa thông tin", "Thông báo", MessageBoxIcon.Exclamation);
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

		// Token: 0x06000C73 RID: 3187 RVA: 0x0018BDC8 File Offset: 0x00189FC8
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.InValiUpdateXoa())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa phiếu trả thuốc từ khoa nội trú về kho với mã phiếu {0}\n hay không?", num), "Thông báo", true))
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
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn xóa thông tin phiếu trả thuốc từ khoa nội trú về kho thành công", false);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0018BEB3 File Offset: 0x0018A0B3
		private void frm_PhieuCapphatThuocTonghop_Load(object sender, EventArgs e)
		{
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0018BEDC File Offset: 0x0018A0DC
		private void InitData()
		{
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhoNhan, this.m_dtKhoNhan, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---kho nhận---", true);
			DataBinding.BindDataCombobox(this.cboKhoaLinh, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa trả---", true);
			this.b_Hasloaded = true;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0018BFB0 File Offset: 0x0018A1B0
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
					thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "phiếu trả thuốc THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
				else
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "phiếu trả thuốc THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0018C060 File Offset: 0x0018A260
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có muốn thực hiện trả thuốc từ tủ trực khoa nội trú về kho lẻ hay không?", "Thông báo", true))
				{
					string str = "";
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 1)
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
							switch (new CapphatThuocKhoa().XacNhanPhieuTrathuocTutrucKhoaveKho(tphieuNhapxuatthuoc, dateTime, ref str))
							{
							case ActionResult.Exceed:
								Utility.ShowMsg("Không có thuốc trong tủ trực nên không thể xác nhận phiếu trả thuốc\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
								break;
							case ActionResult.Success:
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Trả thuốc từ tủ thuốc khoa nội trú về kho thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.EndEdit();
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg("Thuốc trong tủ trực không còn đủ số lượng nên không thể xác nhận phiếu trả thuốc\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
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

		// Token: 0x06000C78 RID: 3192 RVA: 0x0018C318 File Offset: 0x0018A518
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0018C324 File Offset: 0x0018A524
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

		// Token: 0x06000C7A RID: 3194 RVA: 0x0018C3C8 File Offset: 0x0018A5C8
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_NhaptraKhoaveKholeNoitru frm_themmoi_NhaptraKhoaveKholeNoitru = new frm_themmoi_NhaptraKhoaveKholeNoitru(this.KIEU_THUOC_VT);
				frm_themmoi_NhaptraKhoaveKholeNoitru.m_enAction = action.Insert;
				frm_themmoi_NhaptraKhoaveKholeNoitru.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_NhaptraKhoaveKholeNoitru.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_NhaptraKhoaveKholeNoitru.grdList = this.grdList;
				frm_themmoi_NhaptraKhoaveKholeNoitru.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_NhaptraKhoaveKholeNoitru.ShowDialog();
				if (frm_themmoi_NhaptraKhoaveKholeNoitru.b_Cancel)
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

		// Token: 0x06000C7B RID: 3195 RVA: 0x0018C494 File Offset: 0x0018A694
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiUpdateXoa())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_NhaptraKhoaveKholeNoitru frm_themmoi_NhaptraKhoaveKholeNoitru = new frm_themmoi_NhaptraKhoaveKholeNoitru(this.KIEU_THUOC_VT);
					frm_themmoi_NhaptraKhoaveKholeNoitru.m_enAction = action.Update;
					frm_themmoi_NhaptraKhoaveKholeNoitru.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_NhaptraKhoaveKholeNoitru.grdList = this.grdList;
					frm_themmoi_NhaptraKhoaveKholeNoitru.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_NhaptraKhoaveKholeNoitru.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_NhaptraKhoaveKholeNoitru.ShowDialog();
					if (frm_themmoi_NhaptraKhoaveKholeNoitru.b_Cancel)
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

		// Token: 0x06000C7C RID: 3196 RVA: 0x0018C594 File Offset: 0x0018A794
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0018C598 File Offset: 0x0018A798
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0018C5C8 File Offset: 0x0018A7C8
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu trả thuốc từ khoa nội trú về kho hay không?", "Thông báo", true))
				{
					string text = "";
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 0)
						{
							switch (new CapphatThuocKhoa().HuyXacNhanPhieuTrathuocTutrucKhoaVeKho(tphieuNhapxuatthuoc, ref text))
							{
							case ActionResult.Exceed:
								Utility.ShowMsg("Thuốc trong kho lẻ(nhận) đã được sử dụng hết nên bạn không thể hủy phiếu trả thuốc ", "Thông báo lỗi", MessageBoxIcon.Hand);
								break;
							case ActionResult.Success:
								Utility.ShowMsg("Bạn thực hiện hủy xác nhận phiếu trả thuốc từ khoa nội trú về kho thành công", "Thông báo");
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
								this.grdList.CurrentRow.EndEdit();
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg("Thuốc trong kho lẻ(nhận) đã sử dụng gần hết nên không còn đủ số lượng để hoàn trả lại tủ thuốc", "Thông báo lỗi", MessageBoxIcon.Hand);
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

		// Token: 0x06000C7F RID: 3199 RVA: 0x0018C7B4 File Offset: 0x0018A9B4
		private void cboKhoaLinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoaLinh.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoTra.Select("ID_KHOAPHONG=" + str);
					DataTable dataTable = this.m_dtKhoTra.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhoTra, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "--Chọn tủ thuốc--", true);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhoTra.SelectedIndex = 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0018C878 File Offset: 0x0018AA78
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

		// Token: 0x06000C81 RID: 3201 RVA: 0x0018C8BC File Offset: 0x0018AABC
		private void CauHinh()
		{
			this.cmdNhapKho.Visible = PropertyLib._DuocNoitruProperties.Xacnhan;
			this.cmdHuychuyenkho.Visible = PropertyLib._DuocNoitruProperties.Huyxacnhan;
		}

		// Token: 0x04001581 RID: 5505
		private bool b_Hasloaded = false;

		// Token: 0x04001582 RID: 5506
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x04001583 RID: 5507
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001584 RID: 5508
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04001585 RID: 5509
		private DataTable m_dtKhoNhan;

		// Token: 0x04001586 RID: 5510
		private DataTable m_dtKhoTra;

		// Token: 0x04001587 RID: 5511
		private DataTable m_KhoaLinh = new DataTable();

		// Token: 0x04001588 RID: 5512
		private int id_PhieuNhap = -1;
	}
}
