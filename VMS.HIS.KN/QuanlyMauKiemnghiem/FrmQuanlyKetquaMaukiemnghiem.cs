using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using VMS.HIS.KN.CanLamSang;
using VMS.HIS.KN.Classess;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VMS.HIS.KN.QuanlyMauKiemnghiem
{
	// Token: 0x0200000E RID: 14
	public partial class FrmQuanlyKetquaMaukiemnghiem : Form
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00019408 File Offset: 0x00017608
		public FrmQuanlyKetquaMaukiemnghiem()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.dtmFrom.Value = globalVariables.SysDate;
			this.dtmTo.Value = globalVariables.SysDate;
			this.InitEvents();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0001947C File Offset: 0x0001767C
		private void InitEvents()
		{
			this.txtPatientCode.KeyDown += this.txtPatientCode_KeyDown;
			this.txtPatient_ID.KeyDown += this.txtPatient_ID_KeyDown;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_Quanly_Ketqua_Maukiemnghiem_Load;
			base.KeyDown += this.frm_Quanly_Ketqua_Maukiemnghiem_KeyDown;
			this.grdDetail.SelectionChanged += this.grdDetail_SelectionChanged;
			this.cmdNhanmau.Click += this.cmdNhanmau_Click;
			this.cmdNhapKQ.Click += this.cmdNhapKQ_Click;
			this.cmdXacnhanKQ.Click += this.cmdXacnhanKQ_Click;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00019588 File Offset: 0x00017788
		private void cmdXacnhanKQ_Click(object sender, EventArgs e)
		{
			this.XacnhanKq(this.cmdXacnhanKQ.Tag.ToString() == "0");
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00019800 File Offset: 0x00017A00
		private void XacnhanKq(bool xacnhan)
		{
			bool _isValid = Utility.isValidGrid(this.grdDetail);
			bool _autoChecked = false;
			try
			{
				if (this.grdDetail.GetCheckedRows().Count<GridEXRow>() <= 0)
				{
					if (!_isValid)
					{
						Utility.ShowMsg("Bạn cần chọn ít nhất một mẫu kiểm nghiệm để xác nhận/hủy xác nhận kết quả");
						return;
					}
					_autoChecked = true;
					this.grdDetail.CurrentRow.BeginEdit();
					this.grdDetail.CurrentRow.IsChecked = true;
					this.grdDetail.CurrentRow.EndEdit();
				}
				List<string> lstIdchidinhchitiet = (from chidinh in this.grdDetail.GetCheckedRows().AsEnumerable<GridEXRow>()
				let x = Utility.sDbnull(chidinh.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value)
				select x).ToList<string>();
				string _IdChitietchidinh = string.Join(",", lstIdchidinhchitiet.ToArray());
				string Question = string.Format("Bạn có muốn xác nhận kết quả các mẫu đang chọn hay không?\nChú ý: Chỉ các mẫu có kết quả và chưa xác nhận mới được xác nhận", new object[0]);
				byte trangthaicu = 3;
				byte trangthaimoi = 4;
				if (!xacnhan)
				{
					trangthaicu = 4;
					trangthaimoi = 3;
					Question = string.Format("Bạn có muốn hủy xác nhận kết quả các mẫu đang chọn hay không?\nChú ý: Chỉ các mẫu có kết quả và chưa in mới được hủy xác nhận", new object[0]);
				}
				if (Utility.AcceptQuestion(Question, "Thông báo", true))
				{
					this.cmdXacnhanKQ.Text = (xacnhan ? "Hủy xác nhận kết quả" : "Xác nhận kết quả");
					this.cmdXacnhanKQ.Tag = (xacnhan ? 1 : 0);
					this._kcbChidinhCanlamsang.MaukiemnghiemCapnhattrangthai(_IdChitietchidinh, trangthaicu, trangthaimoi);
					(from c in this._mDtDichvuKn.AsEnumerable()
					where Utility.ByteDbnull(c[KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan], 0) == 1 && Utility.sDbnull(c["trangthai_chuyencls"], "") == trangthaicu.ToString() && lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
					select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
					{
						c1["trangthai_chuyencls"] = trangthaimoi;
						c1["ten_trangthai_chuyencls"] = ((trangthaimoi == 4) ? "Đã xác nhận kết quả" : "Đã có kết quả");
					});
					this._mDtDichvuKn.AcceptChanges();
					this.ModifyCommand();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			if (_autoChecked)
			{
				this.grdDetail.CurrentRow.BeginEdit();
				this.grdDetail.CurrentRow.IsChecked = false;
				this.grdDetail.CurrentRow.EndEdit();
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00019A90 File Offset: 0x00017C90
		private void cmdNhapKQ_Click(object sender, EventArgs e)
		{
			frm_nhapketquaKN _nhapketquaKN = new frm_nhapketquaKN();
			long idchidinh = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdDetail, "id_chidinh"));
			_nhapketquaKN._OnResult += this._nhapketquaKN__OnResult;
			_nhapketquaKN.AutoSearch(idchidinh);
			_nhapketquaKN.ShowDialog();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00019B6C File Offset: 0x00017D6C
		private void _nhapketquaKN__OnResult(long id_chitiet, byte tthai_cls)
		{
			try
			{
				(from c in this._mDtDichvuKn.AsEnumerable()
				where Utility.Int64Dbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)) == id_chitiet
				select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
				{
					c1["trangthai_chuyencls"] = tthai_cls;
					c1["ten_trangthai_chuyencls"] = ((tthai_cls == 4) ? "Đã xác nhận kết quả" : ((tthai_cls == 2) ? "Đang nhập kết quả" : "Đã có kết quả"));
				});
				this._mDtDichvuKn.AcceptChanges();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00019D04 File Offset: 0x00017F04
		private void Nhanmau(bool nhanmau)
		{
			bool isValid = Utility.isValidGrid(this.grdDetail);
			bool autoChecked = false;
			try
			{
				if (!this.grdDetail.GetCheckedRows().Any<GridEXRow>())
				{
					if (!isValid)
					{
						Utility.ShowMsg("Bạn cần chọn ít nhất một mẫu kiểm nghiệm để bàn giao");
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
				string question = string.Format("Bạn có muốn nhận các mẫu đang chọn hay không?", new object[0]);
				byte trangthaicu = 1;
				byte trangthaimoi = 2;
				if (!nhanmau)
				{
					trangthaicu = 2;
					trangthaimoi = 1;
					question = string.Format("Bạn có muốn hủy nhận các mẫu đang chọn hay không?", new object[0]);
				}
				if (Utility.AcceptQuestion(question, "Thông báo", true))
				{
					this.cmdNhanmau.Text = (nhanmau ? "Hủy nhận mẫu" : "Nhận mẫu");
					this.cmdNhanmau.Tag = (nhanmau ? 1 : 0);
					this._kcbChidinhCanlamsang.MaukiemnghiemCapnhattrangthai(idChitietchidinh, trangthaicu, trangthaimoi);
					(from c in this._mDtDichvuKn.AsEnumerable()
					where Utility.ByteDbnull(c[KnChidinhChitiet.Columns.TrangthaiThanhtoan], 0) == 1 && Utility.sDbnull(c["trangthai_chuyencls"], "") == trangthaicu.ToString() && lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
					select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
					{
						c1["trangthai_chuyencls"] = trangthaimoi;
						c1["ten_trangthai_chuyencls"] = ((trangthaimoi == 1) ? "Đã bàn giao" : "Đang nhập kết quả");
					});
					this._mDtDichvuKn.AcceptChanges();
					this.ModifyCommand();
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

		// Token: 0x060000FC RID: 252 RVA: 0x00019FB0 File Offset: 0x000181B0
		private void cmdNhanmau_Click(object sender, EventArgs e)
		{
			this.Nhanmau(this.cmdNhanmau.Tag.ToString() == "0");
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00019FD4 File Offset: 0x000181D4
		private void grdDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00019FE0 File Offset: 0x000181E0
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

		// Token: 0x060000FF RID: 255 RVA: 0x0001A05C File Offset: 0x0001825C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmTo.Enabled = (this.dtmFrom.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0001A090 File Offset: 0x00018290
		private void TimKiemThongTin(bool theongay)
		{
			try
			{
				byte trangThai = 10;
				if (this.optChuacoKQ.Checked)
				{
					trangThai = 1;
				}
				if (this.optDanhapKQ.Checked)
				{
					trangThai = 2;
				}
				if (this.optDaXacnhanKQ.Checked)
				{
					trangThai = 4;
				}
				this._mDtDichvuKn = this._kcbChidinhCanlamsang.MaukiemnghiemLayChitietDangkyKiemnghiem(theongay ? (this.chkByDate.Checked ? this.dtmFrom.Value.ToString("dd/MM/yyyy") : "01/01/1900") : "01/01/1900", theongay ? (this.chkByDate.Checked ? this.dtmTo.Value.ToString("dd/MM/yyyy") : "01/01/1900") : "01/01/1900", Utility.sDbnull(this.txtPatientName.Text), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), Utility.sDbnull(this.txtPatientCode.Text), new int?(Utility.Int32Dbnull(this.txtDichvuKn.MyID, -1)), new int?(Utility.Int32Dbnull(this.txtMauKn.MyID, -1)), new byte?(trangThai));
				Utility.SetDataSourceForDataGridEx(this.grdDetail, this._mDtDichvuKn, true, true, "1=1", "");
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Loi:" + exception.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0001A254 File Offset: 0x00018454
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin(true);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0001A25F File Offset: 0x0001845F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0001A269 File Offset: 0x00018469
		private void frm_Quanly_Ketqua_Maukiemnghiem_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			this.TimKiemThongTin(true);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0001A27C File Offset: 0x0001847C
		private void ModifyCommand()
		{
			bool isValid = Utility.isValidGrid(this.grdDetail);
			int trangThai = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdDetail, "trangthai_chuyencls"), 0);
			this.cmdNhapKQ.Enabled = (isValid && (trangThai == 2 || trangThai == 3));
			this.cmdXacnhanKQ.Enabled = (isValid && (trangThai == 3 || trangThai == 4));
			this.cmdXacnhanKQ.Text = ((trangThai == 3) ? "Xác nhận kết quả" : "Hủy xác nhận kết quả");
			this.cmdXacnhanKQ.Tag = ((trangThai == 3) ? 0 : 1);
			this.cmdNhanmau.Enabled = (isValid && (trangThai == 1 || trangThai == 2));
			this.cmdNhanmau.Text = ((trangThai == 1) ? "Nhận mẫu" : "Hủy nhận mẫu");
			this.cmdNhanmau.Tag = ((trangThai == 1) ? 0 : 1);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0001A380 File Offset: 0x00018580
		private void frm_Quanly_Ketqua_Maukiemnghiem_KeyDown(object sender, KeyEventArgs e)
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
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdNhapKQ.PerformClick();
			}
			if (e.KeyCode == Keys.X && e.Control)
			{
				this.cmdXacnhanKQ.PerformClick();
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0001A454 File Offset: 0x00018654
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				this.errorProvider1.Clear();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatientCode.Text.Trim()) != "")
				{
					string _ID = this.txtPatient_ID.Text.Trim();
					string _Code = "KN" + Utility.GetYY(DateTime.Now) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtPatientCode.Text, 0), "000000");
					this.txtPatient_ID.Clear();
					this.txtPatientCode.Text = _Code;
					this.TimKiemThongTin(false);
					if (this.grdDetail.RowCount == 1)
					{
						this.grdDetail_SelectionChanged(this.grdDetail, new EventArgs());
					}
					this.txtPatient_ID.Text = _ID;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khách hàng");
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0001A568 File Offset: 0x00018768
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
					if (this.grdDetail.RowCount == 1)
					{
						this.grdDetail_SelectionChanged(this.grdDetail, new EventArgs());
					}
					this.txtPatientCode.Text = _code;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khách hàng");
			}
		}

		// Token: 0x04000137 RID: 311
		private readonly KCB_CHIDINH_CANLAMSANG _kcbChidinhCanlamsang = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04000138 RID: 312
		private DataTable _mDtDichvuKn = new DataTable();
	}
}
