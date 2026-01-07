using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VMS.HIS.KN.Classess;
using VMS.HIS.KN.QuanlyMauKiemnghiem;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x0200000F RID: 15
	public partial class frm_Quanly_Maukiemnghiem : Form
	{
		// Token: 0x0600010E RID: 270 RVA: 0x0001C24C File Offset: 0x0001A44C
		public frm_Quanly_Maukiemnghiem()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.dtmFrom.Value = globalVariables.SysDate;
			this.dtmTo.Value = globalVariables.SysDate;
			this.InitEvents();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0001C340 File Offset: 0x0001A540
		private void InitEvents()
		{
			this.txtPatientCode.KeyDown += this.txtPatientCode_KeyDown;
			this.txtPatient_ID.KeyDown += this.txtPatient_ID_KeyDown;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.MouseDoubleClick += this.grdList_MouseDoubleClick;
			this.cmdThemMoiBN.Click += this.cmdThemMoiBN_Click;
			this.cmdSuaThongTinBN.Click += this.cmdSuaThongTinBN_Click;
			this.cmdThemLanKham.Click += this.cmdThemLanKham_Click;
			this.cmdXoaBenhNhan.Click += this.cmdXoaBenhNhan_Click;
			this.grdDetail.CellValueChanged += this.grdDetail_CellValueChanged;
			this.grdDetail.FormattingRow += this.grdDetail_FormattingRow;
			this.grdDetail.ColumnHeaderClick += this.grdDetail_ColumnHeaderClick;
			this.grdDetail.SelectionChanged += this.grdDetail_SelectionChanged;
			this.cmdXoaChiDinh.Click += this.cmdXoaChiDinh_Click;
			this.cmdSuaChiDinh.Click += this.cmdSuaChiDinh_Click;
			this.cmdThemChiDinh.Click += this.cmdThemChiDinh_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.FormClosing += this.frm_Quanly_Maukiemnghiem_FormClosing;
			base.Load += this.frm_Quanly_Maukiemnghiem_Load;
			base.KeyDown += this.frm_Quanly_Maukiemnghiem_KeyDown;
			this.cmdPrintAssign.Click += this.cmdPrintAssign_Click;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0001C584 File Offset: 0x0001A784
		private void BangiaoMau(bool bangiao)
		{
			bool isValid = Utility.isValidGrid(this.grdDetail);
			bool autoChecked = false;
			try
			{
				if (!this.grdDetail.GetCheckedRows().Any<GridEXRow>())
				{
					if (!isValid)
					{
						Utility.ShowMsg("Bạn cần chọn ít nhất một mẫu kiểm nghiệm để bàn giao/hủy bàn giao");
						return;
					}
					autoChecked = true;
					this.grdDetail.CurrentRow.BeginEdit();
					this.grdDetail.CurrentRow.IsChecked = true;
					this.grdDetail.CurrentRow.EndEdit();
				}
				List<string> lstIdchidinhchitiet = (from chidinh in this.grdDetail.GetCheckedRows().AsEnumerable<GridEXRow>()
				let x = Utility.sDbnull(chidinh.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value)
				select x).ToList<string>();
				string idChitietchidinh = string.Join(",", lstIdchidinhchitiet.ToArray());
				string question;
				if (bangiao)
				{
					question = string.Format("Bạn có muốn bàn giao các mẫu đang chọn hay không?", new object[0]);
				}
				else
				{
					question = string.Format("Bạn có muốn hủy bàn giao các mẫu đang chọn hay không?", new object[0]);
				}
				if (bangiao)
				{
					if (Utility.AcceptQuestion(question, "Thông báo", true))
					{
						long idkhachhang = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.IdKhachhang].Value, -1);
						string tenkhachhang = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDanhsachKhachhang.Columns.TenKhachhang].Value, "");
						string diachi = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDanhsachKhachhang.Columns.DiaChi].Value, "");
						string madangky = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.MaDangky].Value, "");
						int iddichvu = Utility.Int32Dbnull(this.grdDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdDichvu].Value, "");
						long idchidinh = Utility.Int64Dbnull(this.grdDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdChidinh].Value, "");
						FrmBanGiaoMauKiemNghiem frm = new FrmBanGiaoMauKiemNghiem();
						frm.txtPatientName.Text = tenkhachhang.Trim();
						frm.Iddichvu = iddichvu;
						frm.IdChidinh = idchidinh;
						frm.ShowDialog();
						this.cmdBangiao.Tag = ((frm.Trangthai == 1) ? "1" : "0");
						if (frm.Trangthai == 1)
						{
							new Update(KnChidinhChitiet.Schema).Set(KnChidinhChitiet.Columns.TrangThai).EqualTo(1).Where(KnChidinhChitiet.Columns.IdChidinh).IsEqualTo(idchidinh).Execute();
						}
						this.LoadChiDinh();
						this.ModifycommandAssignDetail();
					}
				}
				else if (Utility.AcceptQuestion(question, "Thông báo", true))
				{
					long idkhachhang = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.IdKhachhang].Value, -1);
					string tenkhachhang = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDanhsachKhachhang.Columns.TenKhachhang].Value, "");
					string diachi = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDanhsachKhachhang.Columns.DiaChi].Value, "");
					string madangky = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.MaDangky].Value, "");
					int iddichvu = Utility.Int32Dbnull(this.grdDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdDichvu].Value, "");
					long idchidinh = Utility.Int64Dbnull(this.grdDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdChidinh].Value, "");
					new Update(KnChidinhXn.Schema).Set(KnChidinhXn.Columns.TrangThai).EqualTo(0).Set(KnChidinhXn.Columns.LuongmauHoaly).EqualTo(0).Set(KnChidinhXn.Columns.LuongmauVisinh).EqualTo(0).Set(KnChidinhXn.Columns.LuongmauThauphu).EqualTo(0).Set(KnChidinhXn.Columns.NguoigiaoMau).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoigiaoVisinh).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoigiaoHoaly).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoigiaoThauphu).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoinhanHoaly).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoinhanVisinh).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NguoinhanThauphu).EqualTo(string.Empty).Set(KnChidinhXn.Columns.NgaygiaoMau).EqualTo(null).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(idchidinh).Execute();
					new Update(KnChidinhChitiet.Schema).Set(KnChidinhChitiet.Columns.TrangThai).EqualTo(0).Where(KnChidinhChitiet.Columns.IdChidinh).IsEqualTo(idchidinh).Execute();
					this.LoadChiDinh();
					this.ModifycommandAssignDetail();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (autoChecked)
				{
					this.grdDetail.CurrentRow.BeginEdit();
					this.grdDetail.CurrentRow.IsChecked = false;
					this.grdDetail.CurrentRow.EndEdit();
				}
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		private void cmdBangiao_Click(object sender, EventArgs e)
		{
			this.BangiaoMau(this.cmdBangiao.Tag.ToString() == "0");
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.cmdSuaThongTinBN.PerformClick();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0001CBE0 File Offset: 0x0001ADE0
		private void cmdPrintAssign_Click(object sender, EventArgs e)
		{
			try
			{
				int v_AssignId = Utility.Int32Dbnull(this.grdDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				string v_AssignCode = Utility.sDbnull(this.grdDetail.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
				KcbInphieu.InphieuDangkyKiemnghiem(v_AssignId);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0001CC5C File Offset: 0x0001AE5C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmTo.Enabled = (this.dtmFrom.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0001CC90 File Offset: 0x0001AE90
		private void TimKiemThongTin(bool theongay)
		{
			try
			{
				int Hos_status = -1;
				this.m_dtPatient = this._kcbDangky.KcbTiepdonLayDanhSachKhachhang(this.dtmFrom.Value, this.dtmTo.Value, Utility.sDbnull(this.txtPatientName.Text, ""), new long?(Utility.Int64Dbnull(this.txtPatient_ID.Text, -1)), Utility.sDbnull(this.txtPatientCode.Text, ""), Hos_status);
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtPatient, true, true, "1=1", KnDanhsachKhachhang.Columns.IdKhachhang + " desc");
				if (this.grdList.GetDataRows().Length <= 0)
				{
					this._mDataDataRegExam.Rows.Clear();
				}
				this.UpdateGroup();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001CF38 File Offset: 0x0001B138
		private void UpdateGroup()
		{
			try
			{
				var counts = from x in this.m_dtPatient.AsEnumerable()
				group x by x.Field("ma_doituong_kcb") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (counts.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn gridExColumn = this.grdList.RootTable.Columns["ma_doituong_kcb"];
						GridEXGroup gridExGroup = new GridEXGroup(gridExColumn);
						gridExGroup.GroupPrefix = "Nhóm đối tượng KCB: ";
						this.grdList.RootTable.Groups.Add(gridExGroup);
					}
				}
				else
				{
					GridEXColumn gridExColumn = this.grdList.RootTable.Columns["ma_doituong_kcb"];
					GridEXGroup gridExGroup = new GridEXGroup(gridExColumn);
					this.grdList.RootTable.Groups.Clear();
				}
				this.grdList.UpdateData();
				this.grdList.Refresh();
			}
			catch
			{
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0001D088 File Offset: 0x0001B288
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin(true);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0001D093 File Offset: 0x0001B293
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
		private void frm_Quanly_Maukiemnghiem_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			DataTable dtNhomin = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			this._allowTextChanged = true;
			this.LayDsach_DoituongKCB();
			this.TimKiemThongTin(true);
			this.AutoloadSaveAndPrintConfig();
			this.m_blnHasloaded = true;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0001D0E5 File Offset: 0x0001B2E5
		private void LayDsach_DoituongKCB()
		{
			DataBinding.BindDataCombobox(this.cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng KCB---", true);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0001D10C File Offset: 0x0001B30C
		private void LoadChiDinh()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.MaDangky));
			int patientId = Utility.Int32Dbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang));
			this.m_dtChiDinhCLS = SPs.KnLaydanhsachChidinhTheokhachhang(maLuotkham, new int?(patientId), new int?(200)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdDetail, this.m_dtChiDinhCLS, false, true, "1=1", "");
			this.UpdateWhanChanged();
			this.ModifycommandAssignDetail();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001D1A0 File Offset: 0x0001B3A0
		private void UpdateWhanChanged()
		{
			foreach (GridEXRow gridExRow in this.grdDetail.GetDataRows())
			{
				if (gridExRow.RowType == RowType.Record)
				{
					gridExRow.BeginEdit();
					gridExRow.Cells["TT"].Value = Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.DonGia].Value, 0) * Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.SoLuong].Value);
				}
			}
			this.grdList.UpdateData();
			this.m_dtChiDinhCLS.AcceptChanges();
			this.UpdateSumOfChiDinh();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001D270 File Offset: 0x0001B470
		private void UpdateSumOfChiDinh()
		{
			GridEXColumn gridExColumn = this.grdDetail.RootTable.Columns["TT"];
			GridEXColumn gridExColumnPhuThu = this.grdDetail.RootTable.Columns[KcbChidinhclsChitiet.Columns.PhuThu];
			decimal Thanhtien = Utility.DecimaltoDbnull(this.grdDetail.GetTotal(gridExColumn, Janus.Windows.GridEX.AggregateFunction.Sum));
			decimal phuthu = Utility.DecimaltoDbnull(this.grdDetail.GetTotal(gridExColumnPhuThu, Janus.Windows.GridEX.AggregateFunction.Sum));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001D2DC File Offset: 0x0001B4DC
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					if (this._mDataDataRegExam != null)
					{
						this._mDataDataRegExam.Clear();
					}
					this.objLuotkham = null;
				}
				else if (this.grdList.CurrentRow != null)
				{
					this.objLuotkham = this.CreatePatientExam();
					this.LoadChiDinh();
				}
			}
			catch (Exception ex)
			{
				Utility.sDbnull("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0001D390 File Offset: 0x0001B590
		private void ModifyCommand()
		{
			bool CoKhachHang = Utility.isValidGrid(this.grdList);
			this.cmdSuaThongTinBN.Enabled = CoKhachHang;
			this.cmdXoaBenhNhan.Enabled = CoKhachHang;
			this.cmdThemLanKham.Enabled = CoKhachHang;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
		private void grdDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0001D419 File Offset: 0x0001B619
		private void frm_Quanly_Maukiemnghiem_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0001D41C File Offset: 0x0001B61C
		private KnDangkyXn CreatePatientExam()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.MaDangky].Value);
			int patientId = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KnDangkyXn.Columns.IdKhachhang].Value);
			new KnDangkyXn();
			SqlQuery sqlQuery = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.MaDangky).IsEqualTo(maLuotkham).And(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(patientId);
			return sqlQuery.ExecuteSingle<KnDangkyXn>();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
		private void ModifycommandAssignDetail()
		{
			try
			{
				if (!Utility.isValidGrid(this.grdDetail))
				{
					this.cmdPrintAssign.Enabled = (this.cmdSuaChiDinh.Enabled = (this.cmdXoaChiDinh.Enabled = (this.cmdBangiao.Enabled = (this.cmdInKQ.Enabled = false))));
				}
				else
				{
					this.cmdBangiao.Enabled = true;
					int trangthaiChuyencls = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdDetail.CurrentRow, "trangthai_chuyencls"), 0);
					int trangthaiThanhtoan = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdDetail.CurrentRow, "trangthai_thanhtoan"), 0);
					this.cmdSuaChiDinh.Enabled = (trangthaiChuyencls <= 0);
					this.cmdXoaChiDinh.Enabled = (this.grdDetail.GetCheckedRows().Length > 0 && trangthaiChuyencls <= 0);
					this.cmdPrintAssign.Enabled = true;
					this.cmdBangiao.Text = ((trangthaiChuyencls == 0) ? "Bàn giao mẫu" : "Hủy giao mẫu");
					this.cmdBangiao.Tag = ((trangthaiChuyencls == 0) ? 0 : 1);
					this.cmdInKQ.Enabled = (trangthaiThanhtoan > 0 && trangthaiChuyencls >= 4);
				}
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Loi: " + exception.Message);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0001D65C File Offset: 0x0001B85C
		private void cmdThemChiDinh_Click(object sender, EventArgs e)
		{
			KnDangkyXn patientExam = this.CreatePatientExam();
			if (patientExam != null)
			{
				frm_Chidinh_Maukiemnghiem frm = new frm_Chidinh_Maukiemnghiem("MAUKIEMNGHIEM", 3);
				frm.Exam_ID = Utility.Int32Dbnull(-1, -1);
				frm.txtAssign_ID.Text = "-100";
				frm.objLuotkham = patientExam;
				frm.m_eAction = action.Insert;
				frm.HosStatus = 0;
				frm.ShowDialog();
				if (!frm.m_blnCancel)
				{
					this.LoadChiDinh();
					this.UpdateSumOfChiDinh();
				}
				this.ModifycommandAssignDetail();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		private bool InValiUpdateChiDinh()
		{
			int assignId = Utility.Int32Dbnull(this.grdDetail.GetValue(KnChidinhChitiet.Columns.IdChidinh), "-1");
			SqlQuery sqlQuery = new Select().From(KnChidinhXn.Schema).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(assignId).And(KnChidinhXn.Columns.TrangthaiThanhtoan).IsGreaterThanOrEqualTo(1);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu chỉ định này đã thanh toán, Bạn không được phép sửa(Có thể liên hệ với Quầy thanh toán để hủy thanh toán trước khi sửa lại)", "Thông báo");
				this.cmdThemChiDinh.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0001D790 File Offset: 0x0001B990
		private void cmdSuaChiDinh_Click(object sender, EventArgs e)
		{
			KnDangkyXn patientExam = this.CreatePatientExam();
			if (patientExam != null)
			{
				if (!this.InValiUpdateChiDinh())
				{
					return;
				}
				frm_Chidinh_Maukiemnghiem frm = new frm_Chidinh_Maukiemnghiem("MAUKIEMNGHIEM", 3);
				frm.HosStatus = 0;
				frm.Exam_ID = Utility.Int32Dbnull(-1, -1);
				frm.objLuotkham = this.CreatePatientExam();
				frm.m_eAction = action.Update;
				frm.txtAssign_ID.Text = Utility.sDbnull(this.grdDetail.GetValue(KnChidinhChitiet.Columns.IdChidinh), "-1");
				frm.ShowDialog();
				if (!frm.m_blnCancel)
				{
					this.LoadChiDinh();
					this.UpdateSumOfChiDinh();
				}
				this.ModifycommandAssignDetail();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001D854 File Offset: 0x0001BA54
		private bool InValiAssign()
		{
			bool result;
			if (this.grdDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chỉ định kiểm nghiệm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridExRow in this.grdDetail.GetCheckedRows())
				{
					int assignDetailId = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
					KnChidinhChitiet objchitiet = ReadOnlyRecord<KnChidinhChitiet>.FetchByID(assignDetailId);
					if (!globalVariables.IsAdmin)
					{
						if (objchitiet != null && objchitiet.NguoiTao != globalVariables.UserName)
						{
							Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi nhân viên khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
							return false;
						}
					}
					if (objchitiet != null && Utility.ByteDbnull(objchitiet.TrangThai, 0) >= 1)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm kiểm nghiệm hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001D97C File Offset: 0x0001BB7C
		private void PerforActionDeleteAssign()
		{
			long idchidinh = -1L;
			foreach (GridEXRow gridExRow in this.grdDetail.GetCheckedRows())
			{
				long assignDetail = Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
				idchidinh = Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinh].Value, -1);
				new Delete().From(KnChidinhChitiet.Schema).Where(KnChidinhChitiet.Columns.IdChidinhChitiet).IsEqualTo(assignDetail).Execute();
				gridExRow.Delete();
				this.grdDetail.UpdateData();
				this.grdDetail.Refresh();
				this.m_dtChiDinhCLS.AcceptChanges();
			}
			if (this.grdDetail.GetDataRows().Length <= 0)
			{
				new Delete().From(KnChidinhXn.Schema).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(idchidinh).Execute();
			}
			this.UpdateSumOfChiDinh();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001DAEC File Offset: 0x0001BCEC
		private void cmdXoaChiDinh_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiAssign())
				{
					string[] query = (from chidinh in this.grdDetail.GetCheckedRows().AsEnumerable<GridEXRow>()
					let x = Utility.sDbnull(chidinh.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value)
					select x).ToArray<string>();
					string serviceDetailName = string.Join("; ", query);
					string question = string.Format("Bạn có muốn xóa thông tin chỉ định {0} \n đang chọn không", serviceDetailName);
					if (Utility.AcceptQuestion(question, "Thông báo", true))
					{
						this.PerforActionDeleteAssign();
						this.ModifycommandAssignDetail();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001DBD8 File Offset: 0x0001BDD8
		private void grdDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0001DBE2 File Offset: 0x0001BDE2
		private void grdDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0001DBEC File Offset: 0x0001BDEC
		private void txtTongChiPhiKham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0001DBF0 File Offset: 0x0001BDF0
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Dangky_Kiemnghiem frm = new frm_Dangky_Kiemnghiem(this.Args);
				frm.m_enAction = action.Insert;
				frm.m_dtPatient = this.m_dtPatient;
				frm._OnActionSuccess += this.frm__OnActionSuccess;
				frm.grdList = this.grdList;
				frm.ShowDialog();
				if (!frm.m_blnCancel)
				{
					this.UpdateGroup();
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
				}
				this.ModifyCommand();
				this.ModifycommandAssignDetail();
			}
			catch (Exception exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001DCA4 File Offset: 0x0001BEA4
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
		private void cmdThemLanKham_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn khách hàng để thêm lượt đăng ký mới");
				}
				else
				{
					DataTable _temp = this._kcbDangky.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang)));
					if (_temp != null && Utility.ByteDbnull(_temp.Rows[0][KnDangkyXn.Columns.TrangThai], 0) > 0 && Utility.ByteDbnull(_temp.Rows[0][KnDangkyXn.Columns.TrangThai], 0) < 4)
					{
						Utility.ShowMsg("khách hàng đang ở trạng thái xét nghiệm và chưa hoàn thành nên không thể thêm lần đăng ký mới. Đề nghị bạn xem lại");
					}
					else
					{
						frm_Dangky_Kiemnghiem frm = new frm_Dangky_Kiemnghiem(this.Args);
						frm.txtMaBN.Text = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang));
						frm.txtMaLankham.Text = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.MaDangky));
						frm.m_enAction = action.Add;
						frm._OnActionSuccess += this.frm__OnActionSuccess;
						frm.m_dtPatient = this.m_dtPatient;
						frm.grdList = this.grdList;
						frm.ShowDialog();
						if (!frm.m_blnCancel)
						{
							this.UpdateGroup();
							this.grdList_SelectionChanged(this.grdList, new EventArgs());
						}
						this.ModifyCommand();
						this.ModifycommandAssignDetail();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0001DE60 File Offset: 0x0001C060
		private void cmdSuaThongTinBN_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 khách hàng để sửa thông tin");
				}
				else
				{
					frm_Dangky_Kiemnghiem frm = new frm_Dangky_Kiemnghiem(this.Args);
					frm.txtMaBN.Text = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang));
					frm.txtMaLankham.Text = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.MaDangky));
					frm._OnActionSuccess += this.frm__OnActionSuccess;
					frm.m_enAction = action.Update;
					frm.m_dtPatient = this.m_dtPatient;
					frm.grdList = this.grdList;
					frm.ShowDialog();
					if (!frm.m_blnCancel)
					{
						this.UpdateGroup();
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.ModifyCommand();
					this.ModifycommandAssignDetail();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0001DF78 File Offset: 0x0001C178
		private void frm_Quanly_Maukiemnghiem_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemMoiBN.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdSuaThongTinBN.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaBenhNhan.PerformClick();
			}
			if (e.KeyCode == Keys.K && e.Control)
			{
				this.cmdThemLanKham.PerformClick();
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001E098 File Offset: 0x0001C298
		private void cmdXoaBenhNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 khách hàng để xóa");
				}
				else
				{
					string ErrMgs = "";
					string vMaLuotkham = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.MaDangky), "");
					int vPatientId = Utility.Int32Dbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang), -1);
					if (this.IsValidDeleteData())
					{
						if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin lần đăng ký này không", "Thông báo", true))
						{
							switch (this._kcbDangky.PerformActionDeletePatientExam(null, vMaLuotkham, vPatientId, ref ErrMgs))
							{
							case ActionResult.Error:
								Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin", "Thông báo");
								break;
							case ActionResult.Exception:
								if (ErrMgs != "")
								{
									Utility.ShowMsg(ErrMgs);
								}
								else
								{
									Utility.ShowMsg("khách hàng đã có thông tin chỉ định dịch vụ hoặc đơn thuốc... /n bạn không thể xóa lần đăng ký này", "Thông báo");
								}
								break;
							case ActionResult.Success:
								try
								{
									this.grdList.CurrentRow.BeginEdit();
									this.grdList.CurrentRow.Delete();
									this.grdList.CurrentRow.EndEdit();
									this.grdList.UpdateData();
									this.grdList_SelectionChanged(this.grdList, e);
								}
								catch
								{
								}
								this.m_dtPatient.AcceptChanges();
								this.UpdateGroup();
								break;
							}
						}
						this.ModifyCommand();
					}
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001E27C File Offset: 0x0001C47C
		private bool IsValidDeleteData()
		{
			string vMaLuotkham = Utility.sDbnull(this.grdList.GetValue(KnDangkyXn.Columns.MaDangky), "");
			int vPatientId = Utility.Int32Dbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang), -1);
			if (this.objLuotkham != null)
			{
				if (this.objLuotkham.TrangThai > 0)
				{
					Utility.ShowMsg("khách hàng đang chọn đã được chọn để thực hiện kiểm nghiệm nên bạn không được phép xóa");
					return false;
				}
			}
			SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(vMaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(vPatientId).And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Bản ghi trong đăng ký khám đã thanh toán, Bạn không xóa được");
				result = false;
			}
			else
			{
				sqlQuery = new Select().From(KnChidinhChitiet.Schema).Where(KnChidinhChitiet.Columns.IdChidinh).In(new object[]
				{
					new Select(new string[]
					{
						KnChidinhXn.Columns.IdChidinh
					}).From(KnChidinhXn.Schema).Where(KnChidinhXn.Columns.MaDangky).IsEqualTo(vMaLuotkham).And(KnChidinhXn.Columns.IdKhachhang).IsEqualTo(vPatientId)
				}).And(KnChidinhChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Bạn không thể xóa khách hàng trên vì khách hàng đã thanh toán một số dịch vụ kiểm nghiệm", "Thông báo");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0001E434 File Offset: 0x0001C634
		private void cmdInPhieuChiDinh_Click(object sender, EventArgs e)
		{
			if (this.grdDetail.CurrentRow != null)
			{
				int v_AssignId = Utility.Int32Dbnull(this.grdDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				KcbChidinhcl objAssignInfo = ReadOnlyRecord<KcbChidinhcl>.FetchByID(v_AssignId);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0001E479 File Offset: 0x0001C679
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001E483 File Offset: 0x0001C683
		private void grdList_AddingRecord(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0001E48D File Offset: 0x0001C68D
		private void grdDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0001E498 File Offset: 0x0001C698
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				this.errorProvider1.Clear();
				DataTable dtPatient = new DataTable();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatientCode.Text.Trim()) != "")
				{
					string _ID = this.txtPatient_ID.Text.Trim();
					string _Code = "KN" + Utility.GetYY(DateTime.Now) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtPatientCode.Text, 0), "000000");
					this.txtPatient_ID.Clear();
					this.txtPatientCode.Text = _Code;
					this.TimKiemThongTin(false);
					if (this.grdList.RowCount == 1)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.txtPatient_ID.Text = _ID;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khách hàng");
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		private void txtPatient_ID_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				this.errorProvider1.Clear();
				DataTable dtPatient = new DataTable();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatient_ID.Text.Trim()) != "")
				{
					string _code = this.txtPatientCode.Text.Trim();
					this.txtPatientCode.Clear();
					this.TimKiemThongTin(false);
					if (this.grdList.RowCount == 1)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.txtPatientCode.Text = _code;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khách hàng");
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0001E688 File Offset: 0x0001C888
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strSaveandprintPath)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strSaveandprintPath));
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0001E6D8 File Offset: 0x0001C8D8
		private void AutoloadSaveAndPrintConfig()
		{
			try
			{
				this.Try2CreateFolder();
				using (StreamReader _reader = new StreamReader(this.strSaveandprintPath1))
				{
					this.m_strDefaultLazerPrinterName = _reader.ReadLine().Trim();
					_reader.BaseStream.Flush();
					_reader.Close();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0001E76C File Offset: 0x0001C96C
		private void cmdXoaBenhNhan_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0400015D RID: 349
		private readonly string Args = "ALL";

		// Token: 0x0400015E RID: 350
		private readonly KCB_CHIDINH_CANLAMSANG _kcbChidinhCanlamsang = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x0400015F RID: 351
		private readonly KCB_DANGKY _kcbDangky = new KCB_DANGKY();

		// Token: 0x04000160 RID: 352
		private readonly DataTable _mDataDataRegExam = new DataTable();

		// Token: 0x04000161 RID: 353
		private bool _allowTextChanged;

		// Token: 0x04000162 RID: 354
		private string MA_DTUONG = "DV";

		// Token: 0x04000163 RID: 355
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04000164 RID: 356
		private bool m_blnHasloaded;

		// Token: 0x04000165 RID: 357
		private DataTable m_dtChiDinhCLS = new DataTable();

		// Token: 0x04000166 RID: 358
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x04000167 RID: 359
		private DataTable m_dtPatient = new DataTable();

		// Token: 0x04000168 RID: 360
		private DataTable m_kieuKham;

		// Token: 0x04000169 RID: 361
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x0400016A RID: 362
		private readonly string strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x0400016B RID: 363
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x0400016C RID: 364
		private KnDangkyXn objLuotkham;
	}
}
