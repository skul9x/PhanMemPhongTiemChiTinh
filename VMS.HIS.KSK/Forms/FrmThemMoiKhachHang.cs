using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000009 RID: 9
	public partial class FrmThemMoiKhachHang : Form
	{
		// Token: 0x06000056 RID: 86 RVA: 0x0000BAFD File Offset: 0x00009CFD
		public FrmThemMoiKhachHang()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000BB30 File Offset: 0x00009D30
		private void GetData()
		{
			KskDmucKhachhang objDmucKhachhang = new KskDmucKhachhang();
			objDmucKhachhang = new Select().From(KskDmucKhachhang.Schema).Where(KskDmucKhachhang.Columns.IdKhachHang).IsEqualTo(Utility.Int32Dbnull(this.txtIdKhachHang.Text)).ExecuteSingle<KskDmucKhachhang>();
			if (objDmucKhachhang != null)
			{
				this.txtMaKhachHang.Text = Utility.sDbnull(objDmucKhachhang.MaKhachHang);
				this.txtTenKhachHang.Text = Utility.sDbnull(objDmucKhachhang.TenKhachHang);
				this.txtDiaChi.Text = Utility.sDbnull(objDmucKhachhang.DiaChi);
				this.txtSoDienThoai.Text = Utility.sDbnull(objDmucKhachhang.SoDienThoai);
				this.txtNguoiDaiDien.Text = Utility.sDbnull(objDmucKhachhang.NguoiDaiDien);
				this.txtMaSoThue.Text = Utility.sDbnull(objDmucKhachhang.MaSoThue);
				this.txtSohopDong.Text = Utility.sDbnull(objDmucKhachhang.SoHopDong);
				this.chkTrangThai.Checked = Utility.Byte2Bool(objDmucKhachhang.TrangThai);
				this.txtStthienThi.Text = Utility.sDbnull(objDmucKhachhang.SttHienThi);
				this.dtpNgayHopDong.Value = Convert.ToDateTime(objDmucKhachhang.NgayHopDong);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000BC7C File Offset: 0x00009E7C
		private void ModifyCommand()
		{
			if (this.MEnAction != action.Insert)
			{
				this.txtMaKhachHang.Enabled = false;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000BCB0 File Offset: 0x00009EB0
		private void FrmThemMoiKhachHang_Load(object sender, EventArgs e)
		{
			this.txtMaKhachHang.Focus();
			this.dtpNgayHopDong.Value = DateTime.Now;
			if (this.MEnAction == action.Update)
			{
				this.GetData();
			}
			if (string.IsNullOrEmpty(this.txtIdKhachHang.Text))
			{
				this.txtStthienThi.Text = Utility.sDbnull(new Select(new Aggregate[]
				{
					Aggregate.Max(KskDmucKhachhang.Columns.SttHienThi)
				}).From(KskDmucKhachhang.Schema).ExecuteScalar<int>() + 1);
			}
			this.ModifyCommand();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000BD54 File Offset: 0x00009F54
		private void FrmThemMoiKhachHang_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000BDF0 File Offset: 0x00009FF0
		private bool Isvalidata()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMaKhachHang.Text))
			{
				Utility.ShowMsg("Mã khách hàng không được bỏ trống");
				this.txtMaKhachHang.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtTenKhachHang.Text))
			{
				Utility.ShowMsg("Tên khách hàng không được bỏ trống");
				this.txtTenKhachHang.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlktmakhachhang = new Select().From(KskDmucKhachhang.Schema).Where(KskDmucKhachhang.Columns.MaKhachHang).IsEqualTo(Utility.sDbnull(this.txtMaKhachHang.Text));
				if (sqlktmakhachhang.GetRecordCount() > 0 && this.MEnAction == action.Insert)
				{
					Utility.ShowMsg("Đã tồn tại mã khách hàng trong hệ thống");
					this.txtMaKhachHang.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlkttenkhachhang = new Select().From(KskDmucKhachhang.Schema).Where(KskDmucKhachhang.Columns.TenKhachHang).IsEqualTo(Utility.sDbnull(this.txtTenKhachHang.Text));
					if (sqlkttenkhachhang.GetRecordCount() > 0 && this.MEnAction == action.Insert)
					{
						Utility.ShowMsg("Đã tồn tại tên khách hàng trong hệ thống");
						this.txtTenKhachHang.Focus();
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

		// Token: 0x0600005C RID: 92 RVA: 0x0000BF40 File Offset: 0x0000A140
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.Isvalidata())
			{
				KskDmucKhachhang objDmucKhachhang = new KskDmucKhachhang();
				if (this.MEnAction == action.Insert)
				{
					objDmucKhachhang.IsNew = true;
					objDmucKhachhang.NgayTao = new DateTime?(globalVariables.SysDate);
					objDmucKhachhang.NguoiTao = globalVariables.UserName;
				}
				else
				{
					objDmucKhachhang.MarkOld();
					objDmucKhachhang.IsLoaded = true;
					objDmucKhachhang.NgaySua = new DateTime?(globalVariables.SysDate);
					objDmucKhachhang.NguoiSua = globalVariables.UserName;
				}
				objDmucKhachhang.MaKhachHang = Utility.sDbnull(this.txtMaKhachHang.Text, "");
				objDmucKhachhang.TenKhachHang = Utility.sDbnull(this.txtTenKhachHang.Text);
				objDmucKhachhang.DiaChi = Utility.sDbnull(this.txtDiaChi.Text, "");
				objDmucKhachhang.MaSoThue = Utility.sDbnull(this.txtMaSoThue.Text, "");
				objDmucKhachhang.NguoiDaiDien = Utility.sDbnull(this.txtNguoiDaiDien.Text, "");
				objDmucKhachhang.SoDienThoai = Utility.sDbnull(this.txtSoDienThoai.Text, "");
				objDmucKhachhang.SoHopDong = Utility.sDbnull(this.txtSohopDong.Text, "");
				objDmucKhachhang.NgayHopDong = new DateTime?(this.dtpNgayHopDong.Value);
				objDmucKhachhang.TrangThai = new byte?(Utility.ByteDbnull(this.chkTrangThai.Checked));
				objDmucKhachhang.SttHienThi = new int?((int)Utility.Int16Dbnull(this.txtStthienThi.Text, 100));
				objDmucKhachhang.Save();
				this.txtIdKhachHang.Text = Utility.sDbnull(objDmucKhachhang.IdKhachHang);
				if (this.MEnAction == action.Insert)
				{
					this.ThemMoiLenLuoi();
				}
				else
				{
					this.UpdateLenLuoi();
				}
				if (this.chkThemMoiLienTuc.Checked)
				{
					this.ClearControl();
					this.MEnAction = action.Insert;
					this.lblMessage.Text = ((this.MEnAction == action.Insert) ? "Thêm mới thành công" : "Cập nhật thành công");
				}
				else
				{
					this.MEnAction = action.Update;
					this.lblMessage.Text = ((this.MEnAction == action.Insert) ? "Thêm mới thành công" : "Cập nhật thành công");
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		private void UpdateLenLuoi()
		{
			DataRow[] dr = this.dt.Select(KskDmucKhachhang.Columns.IdKhachHang + "=" + Utility.Int32Dbnull(this.txtIdKhachHang.Text));
			if (dr.GetLength(0) > 0)
			{
				dr[0][KskDmucKhachhang.Columns.IdKhachHang] = Utility.Int64Dbnull(this.txtIdKhachHang.Text);
				dr[0][KskDmucKhachhang.Columns.MaKhachHang] = this.txtMaKhachHang.Text;
				dr[0][KskDmucKhachhang.Columns.TenKhachHang] = this.txtTenKhachHang.Text;
				dr[0][KskDmucKhachhang.Columns.DiaChi] = this.txtDiaChi.Text;
				dr[0][KskDmucKhachhang.Columns.MaSoThue] = this.txtMaSoThue.Text;
				dr[0][KskDmucKhachhang.Columns.SoHopDong] = this.txtSohopDong.Text;
				dr[0][KskDmucKhachhang.Columns.SoDienThoai] = this.txtSoDienThoai.Text;
				dr[0][KskDmucKhachhang.Columns.NgayHopDong] = Convert.ToDateTime(this.dtpNgayHopDong.Value);
				dr[0][KskDmucKhachhang.Columns.TrangThai] = (this.chkTrangThai.Checked ? 1 : 0);
				dr[0][KskDmucKhachhang.Columns.SttHienThi] = Utility.Int32Dbnull(this.txtStthienThi.Text);
			}
			this.dt.AcceptChanges();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000C328 File Offset: 0x0000A528
		private void ThemMoiLenLuoi()
		{
			DataRow dr = this.dt.NewRow();
			dr[KskDmucKhachhang.Columns.IdKhachHang] = Utility.Int64Dbnull(this.txtIdKhachHang.Text);
			dr[KskDmucKhachhang.Columns.MaKhachHang] = this.txtMaKhachHang.Text;
			dr[KskDmucKhachhang.Columns.TenKhachHang] = this.txtTenKhachHang.Text;
			dr[KskDmucKhachhang.Columns.DiaChi] = this.txtDiaChi.Text;
			dr[KskDmucKhachhang.Columns.MaSoThue] = this.txtMaSoThue.Text;
			dr[KskDmucKhachhang.Columns.SoHopDong] = this.txtSohopDong.Text;
			dr[KskDmucKhachhang.Columns.SoDienThoai] = this.txtSoDienThoai.Text;
			dr[KskDmucKhachhang.Columns.NgayHopDong] = Convert.ToDateTime(this.dtpNgayHopDong.Value);
			dr[KskDmucKhachhang.Columns.TrangThai] = (this.chkTrangThai.Checked ? 1 : 0);
			dr[KskDmucKhachhang.Columns.SttHienThi] = Utility.Int32Dbnull(this.txtStthienThi.Text);
			this.dt.Rows.Add(dr);
			this.dt.AcceptChanges();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000C470 File Offset: 0x0000A670
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000C47C File Offset: 0x0000A67C
		private void ClearControl()
		{
			this.txtIdKhachHang.Clear();
			this.txtMaKhachHang.Clear();
			this.txtTenKhachHang.Clear();
			this.txtDiaChi.Clear();
			this.txtSoDienThoai.Clear();
			this.txtNguoiDaiDien.Clear();
			this.txtSohopDong.Clear();
			this.txtMaSoThue.Clear();
			this.dtpNgayHopDong.Value = DateTime.Now;
			this.txtMaKhachHang.Focus();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000C507 File Offset: 0x0000A707
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.ClearControl();
			this.lblMessage.Text = "";
			this.MEnAction = action.Insert;
		}

		// Token: 0x0400007E RID: 126
		public action MEnAction = action.Insert;

		// Token: 0x0400007F RID: 127
		public DataTable dt = new DataTable();
	}
}
