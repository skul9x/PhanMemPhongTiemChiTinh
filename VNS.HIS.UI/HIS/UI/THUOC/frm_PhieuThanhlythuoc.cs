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
	// Token: 0x02000099 RID: 153
	public partial class frm_PhieuThanhlythuoc : Form
	{
		// Token: 0x06000B74 RID: 2932 RVA: 0x00172CF8 File Offset: 0x00170EF8
		public frm_PhieuThanhlythuoc(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			this.CauHinh();
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00172D94 File Offset: 0x00170F94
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
			base.Load += this.frm_PhieuThanhlythuoc_Load;
			base.KeyDown += this.frm_PhieuThanhlythuoc_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00172F30 File Offset: 0x00171130
		private void frm_PhieuThanhlythuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000B77 RID: 2935 RVA: 0x0017300A File Offset: 0x0017120A
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00173014 File Offset: 0x00171214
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
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int32Dbnull(this.txtthuoc.MyID, -1), -1, -1, Utility.Int32Dbnull(this.cboKhohuy.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, "-1", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 10, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.NgayHoadon, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0017319C File Offset: 0x0017139C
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

		// Token: 0x06000B7A RID: 2938 RVA: 0x0017328F File Offset: 0x0017148F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0017329C File Offset: 0x0017149C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x001732D0 File Offset: 0x001714D0
		private bool IsValid4UpdateDelete()
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Phiếu thanh lý thuốc đã xác nhận, Bạn không thể sửa hoặc xóa thông tin", false);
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

		// Token: 0x06000B7D RID: 2941 RVA: 0x00173400 File Offset: 0x00171600
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.IsValid4UpdateDelete())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa thông tin phiếu thanh lý thuốc với mã phiếu {0}\n hay không?", num), "Thông báo", true))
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
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn xóa thông tin phiếu nhập kho thành công", false);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x001734EB File Offset: 0x001716EB
		private void frm_PhieuThanhlythuoc_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.AutocompleteThuoc();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0017351C File Offset: 0x0017171C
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

		// Token: 0x06000B80 RID: 2944 RVA: 0x001735C4 File Offset: 0x001717C4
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
			DataBinding.BindDataCombobox(this.cboKhohuy, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho thanh lý---", true);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00173628 File Offset: 0x00171828
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			this.id_PhieuNhap = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(this.id_PhieuNhap);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuThanhly(this.id_PhieuNhap, "BIÊN BẢN THANH LÝ", globalVariables.SysDate);
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00173684 File Offset: 0x00171884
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
							Utility.ShowMsg("Không có thuốc trong kho thanh lý nên không thể xác nhận phiếu thanh lý\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
							break;
						case ActionResult.Success:
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Xác nhận phiếu thanh lý thuốc thành công", false);
							this.grdList.CurrentRow.BeginEdit();
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
							this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
							this.grdList.CurrentRow.EndEdit();
							break;
						case ActionResult.NotEnoughDrugInStock:
							Utility.ShowMsg("Thuốc trong kho thanh lý không còn đủ số lượng nên không thể xác nhận phiếu thanh lý\n" + str, "Thông báo lỗi", MessageBoxIcon.Exclamation);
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

		// Token: 0x06000B83 RID: 2947 RVA: 0x0017391C File Offset: 0x00171B1C
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00173920 File Offset: 0x00171B20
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

		// Token: 0x06000B85 RID: 2949 RVA: 0x001739C4 File Offset: 0x00171BC4
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_phieuthanhlythuoc frm_themmoi_phieuthanhlythuoc = new frm_themmoi_phieuthanhlythuoc();
				frm_themmoi_phieuthanhlythuoc.m_enAction = action.Insert;
				frm_themmoi_phieuthanhlythuoc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_phieuthanhlythuoc.grdList = this.grdList;
				frm_themmoi_phieuthanhlythuoc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_phieuthanhlythuoc.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_phieuthanhlythuoc.ShowDialog();
				if (frm_themmoi_phieuthanhlythuoc.b_Cancel)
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

		// Token: 0x06000B86 RID: 2950 RVA: 0x00173A8C File Offset: 0x00171C8C
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_phieuthanhlythuoc frm_themmoi_phieuthanhlythuoc = new frm_themmoi_phieuthanhlythuoc();
					frm_themmoi_phieuthanhlythuoc.m_enAction = action.Update;
					frm_themmoi_phieuthanhlythuoc.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_phieuthanhlythuoc.grdList = this.grdList;
					frm_themmoi_phieuthanhlythuoc.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_phieuthanhlythuoc.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_phieuthanhlythuoc.ShowDialog();
					if (frm_themmoi_phieuthanhlythuoc.b_Cancel)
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

		// Token: 0x06000B87 RID: 2951 RVA: 0x00173B84 File Offset: 0x00171D84
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00173B88 File Offset: 0x00171D88
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00173BB8 File Offset: 0x00171DB8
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

		// Token: 0x06000B8A RID: 2954 RVA: 0x00173BFC File Offset: 0x00171DFC
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenXoaPhieu;
			this.cmdNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._ChuyenkhoProperties.QuyenHuyXacNhanPhieu;
			this.cmdInPhieuNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenInphieu;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00173C90 File Offset: 0x00171E90
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu thanh lý thuốc đang chọn này không?", "Thông báo", true))
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 0)
						{
							string text = "";
							ActionResult actionResult = new XuatThuoc().HuyXacNhanPhieuHuy_thanhly_Thuoc(tphieuNhapxuatthuoc, ref text);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 == ActionResult.Success)
								{
									Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn thực hiện hủy xác nhận phiếu thanh lý thuốc thành công", false);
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
			catch (Exception)
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00173E70 File Offset: 0x00172070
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

		// Token: 0x04001430 RID: 5168
		private bool b_Hasloaded = false;

		// Token: 0x04001431 RID: 5169
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x04001432 RID: 5170
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001433 RID: 5171
		private int id_PhieuNhap;

		// Token: 0x04001434 RID: 5172
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04001435 RID: 5173
		private DataTable m_dtKhoXuat = new DataTable();
	}
}
