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
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AC RID: 172
	public partial class frm_PhieuNhapKho : Form
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x001BBA94 File Offset: 0x001B9C94
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x001BBAAC File Offset: 0x001B9CAC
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

		// Token: 0x06000E0C RID: 3596 RVA: 0x001BBAB8 File Offset: 0x001B9CB8
		public frm_PhieuNhapKho(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			this.CauHinh();
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x001BBB87 File Offset: 0x001B9D87
		private void txtTieuDe_LostFocus(object sender, EventArgs eventArgs)
		{
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x001BBB8A File Offset: 0x001B9D8A
		private void CauHinh()
		{
			this.cmdConfig.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x001BBB9E File Offset: 0x001B9D9E
		private void frm_PhieuNhapKho_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.b_Hasloaded = true;
			this.ModifyCommand();
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x001BBBC0 File Offset: 0x001B9DC0
		private void InitData()
		{
			this.txtNhacungcap.Init();
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
			}
			else
			{
				this.m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
			}
			if (this.m_dtKhoThuoc.Rows.Count > 1)
			{
				this.txtkhonhap.Init(this.m_dtKhoThuoc, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
			}
			else
			{
				this.txtkhonhap.Init(this.m_dtKhoThuoc, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
			}
			this.txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN());
			this.txtTenthuoc.Init(CommonLoadDuoc.LayThongTinThuoc(this.KIEU_THUOC_VT), new List<string>
			{
				DmucThuoc.Columns.IdThuoc,
				DmucThuoc.Columns.MaThuoc,
				DmucThuoc.Columns.TenThuoc
			});
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x001BBCF6 File Offset: 0x001B9EF6
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x001BBD00 File Offset: 0x001B9F00
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x001BBD34 File Offset: 0x001B9F34
		private void frm_PhieuNhapKho_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.E && e.Control)
			{
				this.cmdUpdatePhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.P && e.Control)
			{
				this.cmdInPhieuNhapKho.PerformClick();
			}
			if (e.KeyCode == Keys.X && e.Control)
			{
				this.cmdNhapKho.PerformClick();
			}
			if (e.KeyCode == Keys.Z && e.Control)
			{
				this.cmdHuyXacnhan.PerformClick();
			}
			if (e.KeyCode == Keys.F3 || (e.KeyCode == Keys.F && e.Control))
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x001BBE7E File Offset: 0x001BA07E
		private void LoadAuCompleteThuoc()
		{
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x001BBE81 File Offset: 0x001BA081
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x001BBE8C File Offset: 0x001BA08C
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
			string ma_nhacungcap = "ALL";
			if (Utility.DoTrim(this.txtNhacungcap.myCode) != "")
			{
				ma_nhacungcap = Utility.DoTrim(this.txtNhacungcap.myCode);
			}
			string maKho = "-1";
			this.m_dtDataNhapKho = this._NHAPKHO.Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int32Dbnull(this.txtTenthuoc.MyID, -1), -1, Utility.Int32Dbnull(this.txtkhonhap.MyID, -1), -1, new int?(Utility.Int32Dbnull(this.txtNhanvien.MyID, -1)), -1, ma_nhacungcap, Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 1, maKho, 2, this.KIEU_THUOC_VT);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x001BC024 File Offset: 0x001BA224
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				using (frm_Themmoi_Phieunhapkho frm_Themmoi_Phieunhapkho = new frm_Themmoi_Phieunhapkho())
				{
					frm_Themmoi_Phieunhapkho.em_Action = action.Insert;
					frm_Themmoi_Phieunhapkho._OnActionSuccess += this.frm__OnActionSuccess;
					frm_Themmoi_Phieunhapkho.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_Themmoi_Phieunhapkho.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_Themmoi_Phieunhapkho.grdList = this.grdList;
					frm_Themmoi_Phieunhapkho.txtIDPhieuNhapKho.Text = "-1";
					frm_Themmoi_Phieunhapkho.ShowDialog();
					if (!frm_Themmoi_Phieunhapkho.b_Cancel)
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

		// Token: 0x06000E18 RID: 3608 RVA: 0x001BC11C File Offset: 0x001BA31C
		private void frm__OnActionSuccess()
		{
			this.grdList_SelectionChanged(this.grdList, new EventArgs());
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x001BC134 File Offset: 0x001BA334
		private bool InValiUpdateXoa()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu nhập kho đang chọn đã được xác nhận. Bạn không thể sửa hoặc xóa thông tin", "Thông báo", MessageBoxIcon.Exclamation);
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

		// Token: 0x06000E1A RID: 3610 RVA: 0x001BC234 File Offset: 0x001BA434
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiUpdateXoa())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					using (frm_Themmoi_Phieunhapkho frm_Themmoi_Phieunhapkho = new frm_Themmoi_Phieunhapkho())
					{
						frm_Themmoi_Phieunhapkho._OnActionSuccess += this.frm__OnActionSuccess;
						frm_Themmoi_Phieunhapkho.em_Action = action.Update;
						frm_Themmoi_Phieunhapkho.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
						frm_Themmoi_Phieunhapkho.grdList = this.grdList;
						frm_Themmoi_Phieunhapkho.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
						frm_Themmoi_Phieunhapkho.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
						frm_Themmoi_Phieunhapkho.ShowDialog();
						if (!frm_Themmoi_Phieunhapkho.b_Cancel)
						{
							this.grdList_SelectionChanged(this.grdList, new EventArgs());
						}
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

		// Token: 0x06000E1B RID: 3611 RVA: 0x001BC35C File Offset: 0x001BA55C
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khoxuat"].Value, "");
			string text = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
			if (this.InValiUpdateXoa())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu nhập kho với mã phiếu {0} hay không?", num), "Thông báo", true))
				{
					ActionResult actionResult = this._NHAPKHO.XoaPhieuNhapKho(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdList.CurrentRow.Delete();
							this.grdList.UpdateData();
							this.m_dtDataNhapKho.AcceptChanges();
							this.m_dtDataNhapKho.AcceptChanges();
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa phiếu nhập kho với số phiếu là :{0} -Tại kho {1}}", num, arg), action.Delete, "UI");
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn xóa thông tin phiếu nhập kho thành công", false);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình xóa thông tin của phiếu nhập kho", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x001BC4F4 File Offset: 0x001BA6F4
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				int value = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				this.m_dtDataPhieuChiTiet = this._NHAPKHO.LaythongtinChitietPhieunhapKho(new int?(value));
				Utility.SetDataSourceForDataGridEx(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
			}
			else
			{
				this.grdPhieuNhapChiTiet.DataSource = null;
			}
			this.ModifyCommand();
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x001BC598 File Offset: 0x001BA798
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
				if (tphieuNhapxuatthuoc != null)
				{
					thuoc_phieuin_nhapxuat.InphieuNhapkho(num, "PHIẾU NHẬP", globalVariables.SysDate);
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_INBIENBAN_KIEMNHAP", "1", false) == "1")
					{
						thuoc_phieuin_nhapxuat.InphieuNhapkhoKiemNhap(num, "BIÊN BẢN KIỂM NHẬP", globalVariables.SysDate);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in phiếu nhập kho:\n" + ex.Message);
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x001BC648 File Offset: 0x001BA848
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "0") || Utility.AcceptQuestion("Bạn có chắc chắn muốn xác nhận phiếu nhập kho đang chọn hay không?\nSau khi xác nhận, thuốc sẽ được cộng vào trong kho nhập", "Thông báo", true))
				{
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
								ActionResult actionResult = this._NHAPKHO.XacNhanPhieuNhapKho(tphieuNhapxuatthuoc, dateTime);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 != ActionResult.Error)
								{
									if (actionResult2 == ActionResult.Success)
									{
										Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Xác nhận phiếu nhập kho thành công", false);
										this.grdList.CurrentRow.BeginEdit();
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
										this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
										this.grdList.CurrentRow.EndEdit();
									}
								}
								else
								{
									Utility.ShowMsg("Lỗi khi xác nhận phiếu nhập kho thuốc", "Thông báo lỗi", MessageBoxIcon.Hand);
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

		// Token: 0x06000E1F RID: 3615 RVA: 0x001BC928 File Offset: 0x001BAB28
		private void ModifyCommand()
		{
			this.cmdThemPhieuNhap.Enabled = true;
			bool flag = Utility.isValidGrid(this.grdList);
			this.cmdInPhieuNhapKho.Enabled = flag;
			int num = 0;
			if (flag)
			{
				num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0);
			}
			this.cmdXoaPhieuNhap.Enabled = (flag && num == 0);
			this.cmdUpdatePhieuNhap.Enabled = this.cmdXoaPhieuNhap.Enabled;
			this.cmdNhapKho.Enabled = (flag && num == 0);
			this.cmdHuyXacnhan.Enabled = (flag && !this.cmdNhapKho.Enabled);
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x001BC9E8 File Offset: 0x001BABE8
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x001BC9F4 File Offset: 0x001BABF4
		private void cmdHuyXacnhan_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuyXacnhan.Enabled = false;
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu nhập kho đang chọn hay không?\nSau khi hủy, thuốc sẽ được trừ ra khỏi kho nhập", "Thông báo", true))
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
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
								switch (this._NHAPKHO.HuyXacNhanPhieuNhapKho(tphieuNhapxuatthuoc, ref text))
								{
								case ActionResult.Exceed:
									Utility.ShowMsg("Thuốc nhập đã được sử dụng hết nên bạn không thể hủy phiếu nhập", "Thông báo lỗi", MessageBoxIcon.Hand);
									break;
								case ActionResult.Success:
									Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thực hiện hủy nhập kho thành công", false);
									this.grdList.CurrentRow.BeginEdit();
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
									this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
									this.grdList.CurrentRow.EndEdit();
									THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy phiếu nhập kho với số phiếu là :{0} - Tại kho {1}", num, arg), action.Update, "UI");
									break;
								case ActionResult.NotEnoughDrugInStock:
									Utility.ShowMsg("Thuốc nhập đã được sử dụng nên bạn không thể hủy phiếu nhập", "Thông báo lỗi", MessageBoxIcon.Hand);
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

		// Token: 0x06000E22 RID: 3618 RVA: 0x001BCCD4 File Offset: 0x001BAED4
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._NhapkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x001BCD18 File Offset: 0x001BAF18
		private void cmdthanhphankiemnhap_Click(object sender, EventArgs e)
		{
			new frmDanhSachKiemKe("KIEMNHAP")
			{
				IdKho = Convert.ToInt32(-1)
			}.ShowDialog();
		}

		// Token: 0x040017F8 RID: 6136
		private THUOC_NHAPKHO _NHAPKHO = new THUOC_NHAPKHO();

		// Token: 0x040017F9 RID: 6137
		private int Distance = 488;

		// Token: 0x040017FA RID: 6138
		private bool b_Hasloaded = false;

		// Token: 0x040017FB RID: 6139
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuNhapKho.txt", new object[0]));

		// Token: 0x040017FC RID: 6140
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x040017FD RID: 6141
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040017FE RID: 6142
		private DataTable m_dtKhoThuoc = new DataTable();

		// Token: 0x040017FF RID: 6143
		private DataTable m_dtDataPhieuChiTiet = new DataTable();
	}
}
