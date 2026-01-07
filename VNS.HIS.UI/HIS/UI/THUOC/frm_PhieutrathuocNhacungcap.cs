using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
	// Token: 0x020000A3 RID: 163
	public partial class frm_PhieutrathuocNhacungcap : Form
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0019A0D0 File Offset: 0x001982D0
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0019A0E8 File Offset: 0x001982E8
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0019A0F4 File Offset: 0x001982F4
		public frm_PhieutrathuocNhacungcap(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieutrathuocNhacungcap_KeyDown;
			this.splitContainer1.SplitterMoved += this.splitContainer1_SplitterMoved;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.ReadSliper();
			this.CauHinh();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0019A228 File Offset: 0x00198428
		private void frm_PhieutrathuocNhacungcap_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000CCF RID: 3279 RVA: 0x0019A304 File Offset: 0x00198504
		private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
		{
			if (this.b_Hasloaded)
			{
				this.SplitterDistance = this.splitContainer1.SplitterDistance;
				if (File.Exists(this.FileName))
				{
					this.WriteSlipterContaiter();
				}
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0019A34C File Offset: 0x0019854C
		private void WriteSlipterContaiter()
		{
			this.SplitterDistance = this.splitContainer1.SplitterDistance;
			File.WriteAllText(this.FileName, this.SplitterDistance.ToString());
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0019A388 File Offset: 0x00198588
		private void ReadSliper()
		{
			if (File.Exists(this.FileName))
			{
				this.SplitterDistance = Utility.Int32Dbnull(File.ReadAllLines(this.FileName)[0]);
			}
			else
			{
				this.WriteSlipterContaiter();
			}
			this.splitContainer1.SplitterDistance = this.SplitterDistance;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0019A3E0 File Offset: 0x001985E0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0019A3EC File Offset: 0x001985EC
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
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", -1, -1, -1, Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNhanVien.SelectedValue, -1)), -1, this.txtNhacungcap.myCode, Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 8, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0019A53C File Offset: 0x0019873C
		private void ModifyCommand()
		{
			bool flag = this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record;
			bool flag2 = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0) == 0;
			this.cmdUpdatePhieuNhap.Enabled = (this.cmdXoaPhieuNhap.Enabled = (flag2 && flag));
			this.cmdNhapKho.Enabled = (flag2 && flag);
			this.cmdHuychuyenkho.Enabled = (!this.cmdNhapKho.Enabled && flag);
			this.cmdInPhieuNhapKho.Enabled = flag;
			if (!Utility.isValidGrid(this.grdList))
			{
				if (Utility.isValidDatatable(this.m_dtDataPhieuChiTiet, false))
				{
					this.m_dtDataPhieuChiTiet.Rows.Clear();
				}
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0019A633 File Offset: 0x00198833
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0019A640 File Offset: 0x00198840
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0019A674 File Offset: 0x00198874
		private bool InValiUpdateXoa()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Phiếu đã xác nhận. Bạn không thể sửa hoặc xóa thông tin", true);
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

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0019A780 File Offset: 0x00198980
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			if (this.InValiUpdateXoa())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa thông tin phiếu trả nhà cung cấp với Id: {0}?", num), "Thông báo", true))
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", true);
					ActionResult actionResult = new THUOC_NHAPKHO().XoaPhieuNhapKho(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdList.CurrentRow.Delete();
							this.grdList.UpdateData();
							this.m_dtDataNhapKho.AcceptChanges();
							Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn xóa phiếu trả thành công", false);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình xóa thông tin của phiếu trả nhà cung cấp", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0019A880 File Offset: 0x00198A80
		private void frm_PhieutrathuocNhacungcap_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauHinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0019A8AC File Offset: 0x00198AAC
		private void InitData()
		{
			this.txtNhacungcap.Init();
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
			}
			if (this.m_dtKhoXuat.Rows.Count > 1)
			{
				DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho trả---", false);
			}
			else
			{
				DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn---", true);
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0019A95C File Offset: 0x00198B5C
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			this.id_PhieuNhap = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(this.id_PhieuNhap);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuTranhacungcap(this.id_PhieuNhap, "Phiếu trả nhà cung cấp", globalVariables.SysDate);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0019A9B8 File Offset: 0x00198BB8
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
				if (tphieuNhapxuatthuoc != null)
				{
					if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 1)
					{
						string text = "";
						DateTime ngayxacnhan = globalVariables.SysDate;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "1")
						{
							frm_ChonngayXacnhan frm_ChonngayXacnhan = new frm_ChonngayXacnhan();
							frm_ChonngayXacnhan.pdt_InputDate = tphieuNhapxuatthuoc.NgayHoadon;
							frm_ChonngayXacnhan.ShowDialog();
							if (frm_ChonngayXacnhan.b_Cancel)
							{
								return;
							}
							ngayxacnhan = frm_ChonngayXacnhan.pdt_InputDate;
						}
						ActionResult actionResult = new XuatThuoc().XacNhanPhieuHuy_thanhly_thuoc(tphieuNhapxuatthuoc, ngayxacnhan, ref text);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Xác nhận phiếu trả nhà cung cấp thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = globalVariables.SysDate;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
								this.grdList.CurrentRow.EndEdit();
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi khi xác nhận phiếu trả nhà cung cấp", "Thông báo lỗi", MessageBoxIcon.Hand);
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

		// Token: 0x06000CDD RID: 3293 RVA: 0x0019AC00 File Offset: 0x00198E00
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0019AC04 File Offset: 0x00198E04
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

		// Token: 0x06000CDF RID: 3295 RVA: 0x0019ACA8 File Offset: 0x00198EA8
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_PhieutrathuocNhacungcap frm_themmoi_PhieutrathuocNhacungcap = new frm_themmoi_PhieutrathuocNhacungcap(this.KIEU_THUOC_VT);
				frm_themmoi_PhieutrathuocNhacungcap.m_enAction = action.Insert;
				frm_themmoi_PhieutrathuocNhacungcap.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_PhieutrathuocNhacungcap.grdList = this.grdList;
				frm_themmoi_PhieutrathuocNhacungcap.PerForm = this.PerForm;
				frm_themmoi_PhieutrathuocNhacungcap.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_PhieutrathuocNhacungcap.ShowDialog();
				if (frm_themmoi_PhieutrathuocNhacungcap.b_Cancel)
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

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0019AD74 File Offset: 0x00198F74
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiUpdateXoa())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_PhieutrathuocNhacungcap frm_themmoi_PhieutrathuocNhacungcap = new frm_themmoi_PhieutrathuocNhacungcap(this.KIEU_THUOC_VT);
					frm_themmoi_PhieutrathuocNhacungcap.m_enAction = action.Update;
					frm_themmoi_PhieutrathuocNhacungcap.PerForm = this.PerForm;
					frm_themmoi_PhieutrathuocNhacungcap.grdList = this.grdList;
					frm_themmoi_PhieutrathuocNhacungcap.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_PhieutrathuocNhacungcap.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_PhieutrathuocNhacungcap.ShowDialog();
					if (frm_themmoi_PhieutrathuocNhacungcap.b_Cancel)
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

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0019AE74 File Offset: 0x00199074
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0019AE78 File Offset: 0x00199078
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0019AEA8 File Offset: 0x001990A8
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._HisDuocProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0019AEEC File Offset: 0x001990EC
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._HisDuocProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._HisDuocProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._HisDuocProperties.QuyenXoaPhieu;
			this.cmdNhapKho.Visible = PropertyLib._HisDuocProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._HisDuocProperties.QuyenHuyXacNhanPhieu;
			this.cmdInPhieuNhapKho.Visible = PropertyLib._HisDuocProperties.QuyenInphieu;
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0019AF80 File Offset: 0x00199180
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu trả nhà cung cấp đang chọn hay không?", "Thông báo", true))
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 0)
						{
							string text = "";
							switch (new XuatThuoc().HuyXacNhanPhieuHuy_thanhly_Thuoc(tphieuNhapxuatthuoc, ref text))
							{
							case ActionResult.Error:
								Utility.ShowMsg("Lỗi trong quá trình hủy phiếu trả nhà cung cấp", "Thông báo lỗi", MessageBoxIcon.Hand);
								break;
							case ActionResult.Exceed:
								Utility.ShowMsg("Thuốc nhập từ phiếu này đã được sử dụng hết nên bạn không thể hủy phiếu trả", "Thông báo lỗi", MessageBoxIcon.Hand);
								break;
							case ActionResult.Success:
								Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Hủy xác nhận phiếu trả thuốc thành công", false);
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
								this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
								this.grdList.CurrentRow.EndEdit();
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.ShowMsg("Thuốc nhập từ phiếu này đã gần hết nên bạn không thể hủy phiếu trả", "Thông báo lỗi", MessageBoxIcon.Hand);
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

		// Token: 0x04001647 RID: 5703
		private int Distance = 488;

		// Token: 0x04001648 RID: 5704
		private bool b_Hasloaded = false;

		// Token: 0x04001649 RID: 5705
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x0400164A RID: 5706
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x0400164B RID: 5707
		private int id_PhieuNhap;

		// Token: 0x0400164C RID: 5708
		private string PerForm = "TATCA";

		// Token: 0x0400164D RID: 5709
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400164E RID: 5710
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieutrathuocNhacungcap.txt", new object[0]));

		// Token: 0x0400164F RID: 5711
		private DataTable m_dtKhoNhap;

		// Token: 0x04001650 RID: 5712
		private DataTable m_dtKhoXuat = new DataTable();
	}
}
