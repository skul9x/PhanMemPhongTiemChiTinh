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
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Noitru;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E5 RID: 229
	public partial class frm_Quanlyphanbuonggiuong : BaseForm
	{
		// Token: 0x060015E5 RID: 5605 RVA: 0x002B7964 File Offset: 0x002B5B64
		public frm_Quanlyphanbuonggiuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtToDate.Value = (this.dtFromDate.Value = globalVariables.SysDate);
			Utility.VisiableGridEx(this.grdList, "ID", globalVariables.IsAdmin);
			this.InitEvents();
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x002B79E0 File Offset: 0x002B5BE0
		private void InitEvents()
		{
			this.cmdPhanGiuong.Click += this.cmdPhanGiuong_Click;
			this.cmdHuyphangiuong.Click += this.cmdHuyphangiuong_Click;
			this.cmdChuyenKhoa.Click += this.cmdChuyenKhoa_Click;
			this.cmdHuychuyenkhoa.Click += this.cmdHuychuyenkhoa_Click;
			this.cmdChuyenGiuong.Click += this.cmdChuyenGiuong_Click;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.txtPatientCode.KeyDown += this.txtPatientCode_KeyDown;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_Quanlyphanbuonggiuong_Load;
			base.KeyDown += this.frm_Quanlyphanbuonggiuong_KeyDown;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.cmdThemMoiBN.Click += this.cmdThemMoiBN_Click;
			this.cmdSuaThongTinBN.Click += this.cmdSuaThongTinBN_Click;
			this.cmdXoaBN.Click += this.cmdXoaBN_Click;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x002B7B64 File Offset: 0x002B5D64
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x002B7B6E File Offset: 0x002B5D6E
		private void frm_Quanlyphanbuonggiuong_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.TimKiemThongTin();
			this.ModifyCommand();
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x002B7B88 File Offset: 0x002B5D88
		private void InitData()
		{
			this._mDtKhoanoitru = THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1);
			DataBinding.BindDataCombobox(this.cboKhoaChuyenDen, this._mDtKhoanoitru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false, false);
			this.dtpNgayin.Value = globalVariables.SysDate;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x002B7BE5 File Offset: 0x002B5DE5
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x002B7BF0 File Offset: 0x002B5DF0
		private void ModifyCommand()
		{
			bool flag = Utility.isValidGrid(this.grdList);
			this.cmdSuaThongTinBN.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.TrangthaiCapcuu)) > 0);
			this.cmdXoaBN.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.TrangthaiCapcuu)) > 0);
			this.cmdNhapvien.Enabled = (this.cmdNhapvien.Visible = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruDmucGiuongbenh.Columns.IdKhoanoitru)) <= 0));
			this.cmdHuyphangiuong.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)) > 0);
			this.cmdHuyphangiuong.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)) > 0);
			this.cmdChuyenKhoa.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru)) > 0);
			this.cmdHuychuyenkhoa.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdChuyen)) > 0 && Utility.Int32Dbnull(this.grdList.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)) <= 0);
			this.cmdChuyenGiuong.Enabled = (flag && Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru)) > 0 && Utility.Int32Dbnull(this.grdList.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)) > 0);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x002B7DA8 File Offset: 0x002B5FA8
		private void TimKiemThongTin()
		{
			if (this.cboKhoaChuyenDen.Items.Count <= 0)
			{
				Utility.ShowMsg("Người dùng đang sử dụng chưa được gắn với khoa nội trú nào nên không thể tìm kiếm. Đề nghị kiểm tra lại");
			}
			else
			{
				this._mDtTimKiembenhNhan = SPs.NoitruTimkiembenhnhan(new int?(Utility.Int32Dbnull(this.cboKhoaChuyenDen.SelectedValue, -1)), this.txtPatientCode.Text, new int?(1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", string.Empty, new short?(this.chkCapcuu.Checked ? 1 : -1), new int?(-1), new int?(0)).GetDataSet().Tables[0];
				if (this._mDtBuongGiuong != null)
				{
					this._mDtBuongGiuong.Clear();
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this._mDtTimKiembenhNhan, true, true, "1=1", "");
				this.ModifyCommand();
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x002B7EE8 File Offset: 0x002B60E8
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x002B7F1C File Offset: 0x002B611C
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			frm_Taobenhnhancapcuu frm_Taobenhnhancapcuu = new frm_Taobenhnhancapcuu
			{
				m_enAction = action.Insert,
				m_dtPatient = this._mDtTimKiembenhNhan,
				grdList = this.grdList
			};
			frm_Taobenhnhancapcuu._OnActionSuccess += this._Taobenhnhancapcuu__OnActionSuccess;
			frm_Taobenhnhancapcuu.ShowDialog();
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x002B7F6B File Offset: 0x002B616B
		private void _Taobenhnhancapcuu__OnActionSuccess()
		{
			this.ModifyCommand();
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x002B7F78 File Offset: 0x002B6178
		private void cmdSuaThongTinBN_Click(object sender, EventArgs e)
		{
			frm_Taobenhnhancapcuu frm_Taobenhnhancapcuu = new frm_Taobenhnhancapcuu
			{
				txtMaBN = 
				{
					Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan))
				},
				txtMaLankham = 
				{
					Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham))
				},
				m_enAction = action.Update,
				m_dtPatient = this._mDtTimKiembenhNhan,
				grdList = this.grdList
			};
			frm_Taobenhnhancapcuu._OnActionSuccess += this._Taobenhnhancapcuu__OnActionSuccess;
			frm_Taobenhnhancapcuu.ShowDialog();
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x002B800C File Offset: 0x002B620C
		private bool isValidData_ChuyenKhoa()
		{
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) <= 0)
			{
				Utility.ShowMsg("Bệnh nhân chưa vào viện, Bạn không thể thực hiện chức năng chuyển khoa", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x002B8158 File Offset: 0x002B6358
		private bool isValidData_ChuyenGiuong()
		{
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) <= 0)
			{
				Utility.ShowMsg("Bệnh nhân chưa vào viện nên không thể chuyển giường", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else
			{
				int num2 = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
				NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From<NoitruPhanbuonggiuong>().Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num2).ExecuteSingle<NoitruPhanbuonggiuong>();
				if (noitruPhanbuonggiuong != null && Utility.Int32Dbnull(noitruPhanbuonggiuong.IdBuong, -1) < 0)
				{
					Utility.ShowMsg("Bệnh nhân chưa phân buồng giường nên bạn không thể chuyển giường", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdList.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x002B8340 File Offset: 0x002B6540
		private bool isValidData_Phanbuonggiuong()
		{
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			int num2 = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) <= 0)
			{
				Utility.ShowMsg("Bệnh nhân chưa vào viện nên không thể phân buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (this._mDtKhoanoitru == null || this._mDtKhoanoitru.Rows.Count <= 0 || this._mDtKhoanoitru.Select(DmucKhoaphong.Columns.IdKhoaphong + "=" + num2).Length <= 0)
			{
				Utility.ShowMsg("Bạn không được phân buồng giường cho Bệnh nhân của khoa khác. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else
			{
				int num3 = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
				this._noitruPhanbuonggiuong = new Select().From<NoitruPhanbuonggiuong>().Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num3).ExecuteSingle<NoitruPhanbuonggiuong>();
				if (this._noitruPhanbuonggiuong != null && Utility.Int32Dbnull(this._noitruPhanbuonggiuong.TrangThai, -1) == 1)
				{
					Utility.ShowMsg("Bạn không được phép phân buồng giường cho trạng thái đã chuyển khoa hoặc chuyển buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdList.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x002B85B8 File Offset: 0x002B67B8
		private void cmdChuyenKhoa_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_ChuyenKhoa())
				{
					frm_ChuyenKhoa frm_ChuyenKhoa = new frm_ChuyenKhoa();
					frm_ChuyenKhoa.IDBuonggiuong = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
					frm_ChuyenKhoa.p_DanhSachPhanBuongGiuong = this._mDtTimKiembenhNhan;
					frm_ChuyenKhoa.b_CallParent = true;
					frm_ChuyenKhoa.txtMaLanKham.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
					frm_ChuyenKhoa.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
					frm_ChuyenKhoa.grdList = this.grdList;
					frm_ChuyenKhoa.ShowDialog();
					if (!frm_ChuyenKhoa.b_Cancel)
					{
						int num = Utility.Int32Dbnull(frm_ChuyenKhoa.txtPatientDept_ID.Text);
						if (num > 0)
						{
							DataTable dataTable = SPs.NoitruTimkiembenhnhanTheoid(new int?(num)).GetDataSet().Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								DataRow row = ((DataRowView)this.grdList.CurrentRow.DataRow).Row;
								Utility.CopyData(dataTable.Rows[0], ref row);
								this._mDtTimKiembenhNhan.AcceptChanges();
							}
						}
						else
						{
							DataRow row = ((DataRowView)this.grdList.CurrentRow.DataRow).Row;
							this._mDtTimKiembenhNhan.Rows.Remove(row);
							this._mDtTimKiembenhNhan.AcceptChanges();
						}
					}
					this.ModifyCommand();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x002B878C File Offset: 0x002B698C
		private void cmdChuyenGiuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_ChuyenGiuong())
				{
					frm_Chuyengiuong frm_Chuyengiuong = new frm_Chuyengiuong();
					frm_Chuyengiuong.p_DanhSachPhanBuongGiuong = this._mDtTimKiembenhNhan;
					frm_Chuyengiuong.b_CallParent = true;
					frm_Chuyengiuong.IDBuonggiuong = Utility.Int32Dbnull(this.grdBuongGiuong.GetValue(NoitruPhanbuonggiuong.Columns.Id));
					frm_Chuyengiuong.txtMaLanKham.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
					frm_Chuyengiuong.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
					frm_Chuyengiuong.grdList = this.grdList;
					frm_Chuyengiuong.ShowDialog();
					if (!frm_Chuyengiuong.b_Cancel)
					{
						this.grdList_SelectionChanged(this.grdList, e);
						this.ModifyCommand();
					}
					this.ModifyCommand();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x002B8890 File Offset: 0x002B6A90
		private void cmdPhanGiuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_Phanbuonggiuong())
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(keyValue);
					if (noitruPhanbuonggiuong != null)
					{
						frm_phanbuonggiuong frm_phanbuonggiuong = new frm_phanbuonggiuong
						{
							PDanhSachPhanBuongGiuong = this._mDtTimKiembenhNhan,
							txtPatientDept_ID = 
							{
								Text = Utility.sDbnull(noitruPhanbuonggiuong.Id)
							},
							ObjPhanbuonggiuong = noitruPhanbuonggiuong
						};
						frm_phanbuonggiuong.ShowDialog();
						if (!frm_phanbuonggiuong.BCancel)
						{
							this.grdList_SelectionChanged(this.grdList, e);
							this.ModifyCommand();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x002B897C File Offset: 0x002B6B7C
		private bool isValidData_Huygiuong()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
			int num2 = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru));
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num3 = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num3, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (this._mDtKhoanoitru == null || this._mDtKhoanoitru.Rows.Count <= 0 || this._mDtKhoanoitru.Select(DmucKhoaphong.Columns.IdKhoaphong + "=" + num2).Length <= 0)
			{
				Utility.ShowMsg("Bạn không được quyền hủy giường của khoa này. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else
			{
				NoitruPhieudieutri noitruPhieudieutri = new Select().From<NoitruPhieudieutri>().Where(NoitruPhieudieutri.Columns.IdBuongGiuong).IsEqualTo(num).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(text).And(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(num3).ExecuteSingle<NoitruPhieudieutri>();
				if (noitruPhieudieutri != null)
				{
					Utility.ShowMsg("Đã có phiếu điều trị nội trú gắn với bệnh nhân tại buồng-giường đang chọn nên bạn không thể hủy. Đề nghị xem lại", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdList.Focus();
					result = false;
				}
				else
				{
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From<NoitruPhanbuonggiuong>().Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num).ExecuteSingle<NoitruPhanbuonggiuong>();
					if (noitruPhanbuonggiuong != null && Utility.Int32Dbnull(noitruPhanbuonggiuong.TrangThai, -1) == 1)
					{
						Utility.ShowMsg("Bạn không được phép hủy giường cho trạng thái đã chuyển khoa hoặc chuyển buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
						this.grdList.Focus();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x002B8C20 File Offset: 0x002B6E20
		private void cmdHuyphangiuong_Click(object sender, EventArgs e)
		{
			if (this.isValidData_Huygiuong())
			{
				if (Utility.AcceptQuestion("Bạn có muốn hủy phần buồng giường cho bệnh nhân đang chọn không?", "Thông báo", true))
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(num);
					if (noitruPhanbuonggiuong != null)
					{
						noitruPhanbuonggiuong.IdBuong = new short?(-1);
						int num2 = -1;
						noitruPhanbuonggiuong.IdGiuong = new short?(-1);
						ActionResult actionResult = new noitru_nhapvien().HuyBenhNhanVaoBuongGuong(noitruPhanbuonggiuong, ref num2);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								if (num2 > 0)
								{
									DataTable dataTable = SPs.NoitruTimkiembenhnhanTheoid(new int?(num2)).GetDataSet().Tables[0];
									if (dataTable.Rows.Count > 0)
									{
										DataRow row = ((DataRowView)this.grdList.CurrentRow.DataRow).Row;
										Utility.CopyData(dataTable.Rows[0], ref row);
										this._mDtTimKiembenhNhan.AcceptChanges();
									}
								}
								else
								{
									this.ProcessChuyenKhoa(num);
								}
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình chuyển khoa", "Thông báo", MessageBoxIcon.Hand);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x002B8DBC File Offset: 0x002B6FBC
		private void ProcessChuyenKhoa(int id)
		{
			DataRow dataRow = (from khoa in this._mDtTimKiembenhNhan.AsEnumerable()
			where Utility.Int32Dbnull(khoa[NoitruPhanbuonggiuong.Columns.Id]) == Utility.Int32Dbnull(Utility.Int32Dbnull(id))
			select khoa).FirstOrDefault<DataRow>();
			if (dataRow != null)
			{
				dataRow["id_buong"] = -1;
				dataRow["ten_buong"] = string.Empty;
				dataRow[NoitruDmucGiuongbenh.Columns.IdGiuong] = -1;
				dataRow["ten_giuong"] = string.Empty;
				dataRow.AcceptChanges();
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x002B8E51 File Offset: 0x002B7051
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			this.LayLichsuBuongGiuong();
			this.ModifyCommand();
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x002B8E64 File Offset: 0x002B7064
		private void LayLichsuBuongGiuong()
		{
			try
			{
				this._mDtBuongGiuong = new KCB_THAMKHAM().NoitruTimkiemlichsuBuonggiuong(Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)), Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)), "-1");
				Utility.SetDataSourceForDataGridEx_Basic(this.grdBuongGiuong, this._mDtBuongGiuong, false, true, "1=1", NoitruPhanbuonggiuong.Columns.NgayVaokhoa + " desc");
				this.grdBuongGiuong.MoveFirst();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi :" + ex.Message);
			}
			finally
			{
				this.ShowLSuBuongGiuong();
			}
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x002B8F30 File Offset: 0x002B7130
		private void ShowLSuBuongGiuong()
		{
			if (!Utility.isValidGrid(this.grdList) || this.grdBuongGiuong.GetDataRows().Length <= 1)
			{
				this.grdBuongGiuong.Width = 0;
			}
			else
			{
				this.grdBuongGiuong.Width = 425;
			}
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x002B8F88 File Offset: 0x002B7188
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.LoadMaLanKham();
				this.chkByDate.Checked = false;
				this.cmdTimKiem.PerformClick();
			}
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x002B8FCC File Offset: 0x002B71CC
		private void LoadMaLanKham()
		{
			this.MaLuotkham = Utility.sDbnull(this.txtPatientCode.Text.Trim());
			if (!string.IsNullOrEmpty(this.MaLuotkham) && this.txtPatientCode.Text.Length < 8)
			{
				this.MaLuotkham = Utility.AutoFullPatientCode(this.txtPatientCode.Text);
				this.txtPatientCode.Text = this.MaLuotkham;
				this.txtPatientCode.Select(this.txtPatientCode.Text.Length, this.txtPatientCode.Text.Length);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x002B9078 File Offset: 0x002B7278
		// (set) Token: 0x06001600 RID: 5632 RVA: 0x002B908F File Offset: 0x002B728F
		private string MaLuotkham { get; set; }

		// Token: 0x06001601 RID: 5633 RVA: 0x002B9098 File Offset: 0x002B7298
		private void frm_Quanlyphanbuonggiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtPatientCode.Focus();
				this.txtPatientCode.SelectAll();
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemMoiBN.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdSuaThongTinBN.PerformClick();
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x002B915C File Offset: 0x002B735C
		private bool isValidData_HuyKhoa()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num2 = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num2, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else
			{
				NoitruPhieudieutri noitruPhieudieutri = new Select().From<NoitruPhieudieutri>().Where(NoitruPhieudieutri.Columns.IdBuongGiuong).IsEqualTo(num).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(text).And(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(num2).ExecuteSingle<NoitruPhieudieutri>();
				if (noitruPhieudieutri != null)
				{
					Utility.ShowMsg("Đã có phiếu điều trị nội trú gắn với bệnh nhân tại khoa nội trú đang chọn nên bạn không thể hủy. Đề nghị xem lại", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdList.Focus();
					result = false;
				}
				else
				{
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From<NoitruPhanbuonggiuong>().Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num).ExecuteSingle<NoitruPhanbuonggiuong>();
					if (noitruPhanbuonggiuong != null && Utility.Int32Dbnull(noitruPhanbuonggiuong.TrangThai, -1) == 1)
					{
						Utility.ShowMsg("Bạn không được phép hủy chuyển khoa cho trạng thái đã chuyển khoa hoặc chuyển buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
						this.grdList.Focus();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x002B9378 File Offset: 0x002B7578
		private void cmdHuychuyenkhoa_Click(object sender, EventArgs e)
		{
			if (this.isValidData_HuyKhoa())
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy chuyển khoa nội trú. Sau khi hủy, Bệnh nhân sẽ quay về trạng thái khoa-buồng-giường trước đó", "Thông báo", true))
				{
					int num = -1;
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.Id));
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(keyValue);
					if (noitruPhanbuonggiuong != null)
					{
						noitruPhanbuonggiuong.IdBuong = new short?(-1);
						noitruPhanbuonggiuong.IdGiuong = new short?(-1);
						ActionResult actionResult = new noitru_nhapvien().HuyKhoanoitru(noitruPhanbuonggiuong, ref num);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								if (num > 0)
								{
									DataTable dataTable = SPs.NoitruTimkiembenhnhanTheoid(new int?(num)).GetDataSet().Tables[0];
									if (dataTable.Rows.Count > 0)
									{
										DataRow row = ((DataRowView)this.grdList.CurrentRow.DataRow).Row;
										Utility.CopyData(dataTable.Rows[0], ref row);
										this._mDtTimKiembenhNhan.AcceptChanges();
									}
								}
								else
								{
									DataRow row = ((DataRowView)this.grdList.CurrentRow.DataRow).Row;
									this._mDtTimKiembenhNhan.Rows.Remove(row);
									this._mDtTimKiembenhNhan.AcceptChanges();
								}
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình chuyển khoa", "Thông báo", MessageBoxIcon.Hand);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x002B9500 File Offset: 0x002B7700
		private bool IsValidDeleteData()
		{
			bool result;
			try
			{
				string val = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
				int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(num).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(val).And(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
				if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count > 1)
				{
					Utility.ShowMsg("Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể xóa thông tin");
					result = false;
				}
				else
				{
					NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(num).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(val).ExecuteSingle<NoitruTamung>();
					if (noitruTamung != null)
					{
						Utility.ShowMsg("Bệnh nhân đã nộp tiền tạm ứng nên bạn không thể xóa thông tin");
						result = false;
					}
					else
					{
						NoitruPhieudieutri noitruPhieudieutri = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(num).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(val).ExecuteSingle<NoitruPhieudieutri>();
						if (noitruPhieudieutri != null)
						{
							Utility.ShowMsg("Bệnh nhân đã Lập phiếu điều trị nên bạn không thể xóa thông tin");
							result = false;
						}
						else
						{
							KcbDonthuoc kcbDonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdBenhnhan).IsEqualTo(num).And(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(val).ExecuteSingle<KcbDonthuoc>();
							if (kcbDonthuoc != null)
							{
								Utility.ShowMsg("Bệnh nhân đã được kê đơn thuốc nên bạn không thể xóa thông tin");
								result = false;
							}
							else
							{
								KcbChidinhcl kcbChidinhcl = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(num).And(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(val).ExecuteSingle<KcbChidinhcl>();
								if (kcbChidinhcl != null)
								{
									Utility.ShowMsg("Bệnh nhân đã được lập phiếu chỉ định nên bạn không thể xóa thông tin");
									result = false;
								}
								else
								{
									result = true;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi kiểm tra hợp lệ dữ liệu trước khi cập nhật Bệnh nhân", ex);
				result = false;
			}
			return result;
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x002B975C File Offset: 0x002B795C
		private void cmdXoaBN_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân cấp cứu để xóa");
				}
				else
				{
					string text = "";
					string vMaLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
					int vPatientId = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					if (this.IsValidDeleteData())
					{
						if (Utility.AcceptQuestion("Bạn có muốn xóa Bệnh nhân cấp cứu này không", "Thông báo", true))
						{
							this.myTrace.FunctionID = globalVariables.FunctionID;
							this.myTrace.FunctionName = globalVariables.FunctionName;
							switch (new KCB_DANGKY().PerformActionDeletePatientExam(this.myTrace, vMaLuotkham, vPatientId, ref text))
							{
							case ActionResult.Error:
								Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin", "Thông báo");
								break;
							case ActionResult.Exception:
								if (text != "")
								{
									Utility.ShowMsg(text);
								}
								else
								{
									Utility.ShowMsg("Bệnh nhân đã có thông tin chỉ định dịch vụ hoặc đơn thuốc... /n bạn không thể xóa lần khám này", "Thông báo");
								}
								break;
							case ActionResult.Success:
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Delete();
								this.grdList.CurrentRow.EndEdit();
								this.grdList.UpdateData();
								this.grdList_SelectionChanged(this.grdList, e);
								this._mDtTimKiembenhNhan.AcceptChanges();
								Utility.ShowMsg("Xóa Bệnh nhân cấp cứu thành công", "Thành công");
								break;
							}
						}
						this.ModifyCommand();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin" + ex.Message, "Thông báo");
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x002B994C File Offset: 0x002B7B4C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x002B996C File Offset: 0x002B7B6C
		private void cmdsuagiuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_Phanbuonggiuong())
				{
					if (this._noitruPhanbuonggiuong != null)
					{
						frm_phanbuonggiuong frm_phanbuonggiuong = new frm_phanbuonggiuong
						{
							txtPatientDept_ID = 
							{
								Text = Utility.sDbnull(this._noitruPhanbuonggiuong.Id)
							},
							ObjPhanbuonggiuong = this._noitruPhanbuonggiuong
						};
						frm_phanbuonggiuong.ShowDialog();
						if (!frm_phanbuonggiuong.BCancel)
						{
							this.LayLichsuBuongGiuong();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x002B9A18 File Offset: 0x002B7C18
		private bool isValidData_Xoagiuong()
		{
			int num = Utility.Int32Dbnull(this.grdBuongGiuong.GetValue(NoitruPhanbuonggiuong.Columns.Id));
			int num2 = Utility.Int32Dbnull(this.grdList.GetValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru));
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num3 = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num3, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				this.grdList.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (this._mDtKhoanoitru == null || this._mDtKhoanoitru.Rows.Count <= 0 || this._mDtKhoanoitru.Select(DmucKhoaphong.Columns.IdKhoaphong + "=" + num2).Length <= 0)
			{
				Utility.ShowMsg("Bạn không được quyền hủy giường của khoa này. Đề nghị bạn kiểm tra lại");
				this.grdList.Focus();
				result = false;
			}
			else
			{
				NoitruPhieudieutri noitruPhieudieutri = new Select().From<NoitruPhieudieutri>().Where(NoitruPhieudieutri.Columns.IdBuongGiuong).IsEqualTo(num).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(text).And(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(num3).ExecuteSingle<NoitruPhieudieutri>();
				if (noitruPhieudieutri != null)
				{
					Utility.ShowMsg("Đã có phiếu điều trị nội trú gắn với bệnh nhân tại buồng-giường đang chọn nên bạn không thể hủy. Đề nghị xem lại", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdList.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x002B9C44 File Offset: 0x002B7E44
		private void cmdxoagiuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_Xoagiuong())
				{
					int num = Utility.Int32Dbnull(this.grdBuongGiuong.CurrentRow.Cells[NoitruPhanbuonggiuong.Columns.Id].Value);
					if (num > 0)
					{
						new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num).Execute();
						Utility.ShowMsg("Xóa giường của bệnh nhân thành công!", "Thông báo", MessageBoxIcon.Asterisk);
						this.LayLichsuBuongGiuong();
					}
					else
					{
						Utility.ShowMsg("Không tồn tại mã phân buồng giường!", "Thông báo", MessageBoxIcon.Exclamation);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi : " + ex.Message);
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x002B9D20 File Offset: 0x002B7F20
		private void cmdsuabuonggiuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData_Phanbuonggiuong())
				{
					if (this._noitruPhanbuonggiuong != null)
					{
						frm_phanbuonggiuong frm_phanbuonggiuong = new frm_phanbuonggiuong
						{
							txtPatientDept_ID = 
							{
								Text = Utility.sDbnull(this._noitruPhanbuonggiuong.Id)
							},
							ObjPhanbuonggiuong = this._noitruPhanbuonggiuong
						};
						frm_phanbuonggiuong.ShowDialog();
						if (!frm_phanbuonggiuong.BCancel)
						{
							this.LayLichsuBuongGiuong();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x002B9DCC File Offset: 0x002B7FCC
		private void cmdconfig2_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x002B9DEC File Offset: 0x002B7FEC
		private void cmdInCamKet_Click(object sender, EventArgs e)
		{
			try
			{
				string maluotkham = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
				int value = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
				DataTable mDtReport = SPs.NoitruLaythongtinbenhnhan(maluotkham, new int?(value)).GetDataSet().Tables[0];
				noitru_baocao.InBanCamKetPhauThuat(mDtReport, "GIẤY CAM ĐOAN PHẪU THUẬT", this.dtpNgayin.Value);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x002B9EA8 File Offset: 0x002B80A8
		private void cmdBienBanHoiChan_Click(object sender, EventArgs e)
		{
			try
			{
				string malankham = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
				int idbenhnhan = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
				new FrmTrichBienBanHoiChan
				{
					idbenhnhan = idbenhnhan,
					malankham = malankham
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x002BA118 File Offset: 0x002B8318
		private void cmdInPhieuVaoVien_Click(object sender, EventArgs e)
		{
			try
			{
				string text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
				int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
				DataTable dataTable = new noitru_nhapvien().NoitruLaythongtinInphieunhapvien(text, new int?(Utility.Int32Dbnull(num)));
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi nào\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Hand);
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(text).And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(num).OrderAsc(new string[]
					{
						KcbChandoanKetluan.Columns.NgayChandoan
					});
					KcbChandoanKetluanCollection kcbChandoanKetluanCollection = sqlQuery.ExecuteAsCollection<KcbChandoanKetluanCollection>();
					string text2 = "";
					string str = "";
					foreach (KcbChandoanKetluan kcbChandoanKetluan in kcbChandoanKetluanCollection)
					{
						string text3 = "";
						string str2 = "";
						this.GetChanDoan(Utility.sDbnull(kcbChandoanKetluan.MabenhChinh, ""), Utility.sDbnull(kcbChandoanKetluan.MabenhPhu, ""), ref text3, ref str2);
						text2 += (string.IsNullOrEmpty(kcbChandoanKetluan.Chandoan) ? text3 : Utility.sDbnull(kcbChandoanKetluan.Chandoan));
						str += str2;
					}
					DataSet dataSet = new noitru_nhapvien().KcbLaythongtinthuocKetquaCls(text, new int?(Utility.Int32Dbnull(num)));
					DataTable source = dataSet.Tables[0];
					DataTable source2 = dataSet.Tables[1];
					string[] value = (from thuoc in source.AsEnumerable()
					let y = Utility.sDbnull(thuoc["ten_thuoc"])
					select y).ToArray<string>();
					string value2 = string.Join(";", value);
					string[] value3 = (from kq in source2.AsEnumerable()
					let y = Utility.sDbnull(kq["ketqua"])
					select y).ToArray<string>();
					string value4 = string.Join("; ", value3);
					DataRow dataRow = dataTable.Rows[0];
					if (dataRow != null)
					{
						dataRow["thuockedon"] = value2;
						dataRow["CHANDOAN_VAOVIEN"] = text2;
						dataRow["KETQUA_CLS"] = value4;
					}
					dataTable.AcceptChanges();
					noitru_baocao.Inphieunhapvien(dataTable, "PHIẾU NHẬP VIỆN", globalVariables.SysDate);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x002BA490 File Offset: 0x002B8690
		private void GetChanDoan(string ICD_chinh, string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> paramValue = ICD_chinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
				}
				paramValue = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
				}
				if (ICD_Name.Trim() != "")
				{
					ICD_Name = ICD_Name.Substring(0, ICD_Name.Length - 1);
				}
				if (ICD_Code.Trim() != "")
				{
					ICD_Code = ICD_Code.Substring(0, ICD_Code.Length - 1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x04002530 RID: 9520
		private DataTable _mDtTimKiembenhNhan = new DataTable();

		// Token: 0x04002531 RID: 9521
		public TrangthaiNoitru TrangthaiNoitru = TrangthaiNoitru.NoiTru;

		// Token: 0x04002532 RID: 9522
		private DataTable _mDtKhoanoitru;

		// Token: 0x04002533 RID: 9523
		private DataTable _mDtBuongGiuong;

		// Token: 0x04002534 RID: 9524
		private NoitruPhanbuonggiuong _noitruPhanbuonggiuong;
	}
}
