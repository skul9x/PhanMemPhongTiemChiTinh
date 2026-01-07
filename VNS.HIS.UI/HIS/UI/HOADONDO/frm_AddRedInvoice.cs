using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000B9 RID: 185
	public partial class frm_AddRedInvoice : Form
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x001E0E4B File Offset: 0x001DF04B
		public frm_AddRedInvoice()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x001E0E6C File Offset: 0x001DF06C
		private void frm_AddRedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtTrang_Thai = new Select(new string[]
				{
					"*"
				}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("MauHD").OrderAsc(new string[]
				{
					HoadonTrangthai.Columns.MessageOrder
				}).ExecuteDataSet().Tables[0];
				DataBinding.BindData(this.cboTrang_Thai, this.dtTrang_Thai, "Message_ID", "Message_Name");
				this.cboTrang_Thai.SelectedIndex = 0;
				this.dtpHieuLuc.Value = globalVariables.SysDate;
				this.dtpHetHieuLuc.Value = globalVariables.SysDate;
				this.txtNguoi_Tao.Text = globalVariables.UserName;
				if (!string.IsNullOrEmpty(this.txtMau_HD.Text))
				{
					this.LoadInvoice();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x001E0F78 File Offset: 0x001DF178
		private void LoadInvoice()
		{
			HoadonMau hoadonMau = new Select().From(HoadonMau.Schema).Where(HoadonMau.Columns.MauHoadon).IsEqualTo(this.txtMau_HD.Text).And(HoadonMau.Columns.KiHieu).IsEqualTo(this.txtKi_Hieu.Text).ExecuteSingle<HoadonMau>();
			this.txtSerie_Dau.Text = hoadonMau.SerieDau;
			this.txtSerie_Cuoi.Text = hoadonMau.SerieCuoi;
			this.txtSoQuyen.Text = hoadonMau.MaQuyen;
			this.txtNguoi_Tao.Text = hoadonMau.NguoiTao;
			this.txtNgay_Tao.Text = hoadonMau.NgayTao.ToString("dd/MM/yyyy");
			this.dtpHieuLuc.Value = hoadonMau.NgayHieuluc;
			this.dtpHetHieuLuc.Value = hoadonMau.NgayHethieuluc;
			this.txtNguoi_Sua.Text = Utility.sDbnull(hoadonMau.NguoiSua);
			this.txtNgay_Sua.Text = ((hoadonMau.NgaySua == null) ? "" : hoadonMau.NgaySua.Value.ToString("dd/MM/yyyy"));
			this.cboTrang_Thai.SelectedValue = hoadonMau.TrangThai;
			this.currentDr = Utility.GetDataRow(this.dtList, new string[]
			{
				HoadonMau.Columns.MauHoadon,
				HoadonMau.Columns.KiHieu
			}, new object[]
			{
				this.txtMau_HD.Text,
				this.txtKi_Hieu.Text
			});
			this.txtNguoi_Sua.Text = globalVariables.UserName;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x001E112C File Offset: 0x001DF32C
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.ValidObj())
			{
				try
				{
					if (this.currentDr == null)
					{
						DateTime sysDate = globalVariables.SysDate;
						this.txtNgay_Tao.Text = sysDate.ToString();
						HoadonMau hoadonMau = new HoadonMau();
						hoadonMau.MauHoadon = this.txtMau_HD.Text;
						hoadonMau.KiHieu = this.txtKi_Hieu.Text;
						hoadonMau.MaQuyen = this.txtSoQuyen.Text;
						hoadonMau.SerieDau = this.txtSerie_Dau.Text;
						hoadonMau.SerieCuoi = this.txtSerie_Cuoi.Text;
						hoadonMau.NgayHieuluc = this.dtpHieuLuc.Value.Date;
						hoadonMau.NgayHethieuluc = this.dtpHetHieuLuc.Value.Date;
						hoadonMau.TrangThai = 0;
						hoadonMau.NgayTao = sysDate;
						hoadonMau.NguoiTao = globalVariables.UserName;
						hoadonMau.IsNew = true;
						hoadonMau.Save();
						DataRow row = this.dtList.NewRow();
						this.ProcessData(ref row, Utility.Int32Dbnull(hoadonMau.IdHoadonMau, -1));
						this.dtList.Rows.InsertAt(row, 0);
						this.dtList.AcceptChanges();
					}
					else
					{
						DateTime sysDate = globalVariables.SysDate;
						this.txtNgay_Sua.Text = sysDate.ToString();
						this.txtNguoi_Sua.Text = globalVariables.UserName;
						new Update(HoadonMau.Schema).Set(HoadonMau.Columns.MauHoadon).EqualTo(this.txtMau_HD.Text).Set(HoadonMau.Columns.KiHieu).EqualTo(this.txtKi_Hieu.Text).Set(HoadonMau.Columns.SerieDau).EqualTo(this.txtSerie_Dau.Text).Set(HoadonMau.Columns.MaQuyen).EqualTo(this.txtSoQuyen.Text).Set(HoadonMau.Columns.SerieCuoi).EqualTo(this.txtSerie_Cuoi.Text).Set(HoadonMau.Columns.NgayHieuluc).EqualTo(this.dtpHieuLuc.Value.Date).Set(HoadonMau.Columns.NgayHethieuluc).EqualTo(this.dtpHetHieuLuc.Value.Date).Set(HoadonMau.Columns.NguoiSua).EqualTo(this.txtNguoi_Sua.Text).Set(HoadonMau.Columns.NgaySua).EqualTo(sysDate).Where(HoadonMau.Columns.IdHoadonMau).IsEqualTo(Utility.sDbnull(this.currentDr[HoadonMau.Columns.IdHoadonMau])).Execute();
						this.ProcessData(ref this.currentDr, Utility.Int32Dbnull(this.currentDr[HoadonMau.Columns.IdHoadonMau]));
						this.currentDr.AcceptChanges();
					}
					this.cmdThoat.PerformClick();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.Message);
				}
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x001E1464 File Offset: 0x001DF664
		private void ProcessData(ref DataRow dr, int HDMau_Id)
		{
			dr[HoadonMau.Columns.IdHoadonMau] = HDMau_Id;
			dr[HoadonMau.Columns.MauHoadon] = this.txtMau_HD.Text;
			dr[HoadonMau.Columns.KiHieu] = this.txtKi_Hieu.Text;
			dr[HoadonMau.Columns.SerieDau] = this.txtSerie_Dau.Text;
			dr[HoadonMau.Columns.SerieCuoi] = this.txtSerie_Cuoi.Text;
			dr[HoadonMau.Columns.NgayHieuluc] = this.dtpHieuLuc.Value.ToString("dd/MM/yyyy");
			dr[HoadonMau.Columns.NgayHethieuluc] = this.dtpHetHieuLuc.Value.ToString("dd/MM/yyyy");
			dr[HoadonMau.Columns.TrangThai] = this.cboTrang_Thai.SelectedIndex;
			dr["TRANG_THAI_Message"] = this.cboTrang_Thai.Text;
			dr[HoadonMau.Columns.NgayTao] = this.txtNgay_Tao.Text;
			dr[HoadonMau.Columns.NguoiTao] = this.txtNguoi_Tao.Text;
			if (!string.IsNullOrEmpty(this.txtNgay_Sua.Text))
			{
				dr[HoadonMau.Columns.NgaySua] = this.txtNgay_Sua.Text;
				dr[HoadonMau.Columns.NguoiSua] = this.txtNguoi_Sua.Text;
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x001E15DC File Offset: 0x001DF7DC
		private bool ValidObj()
		{
			try
			{
				if (string.IsNullOrEmpty(this.txtMau_HD.Text) || string.IsNullOrEmpty(this.txtKi_Hieu.Text))
				{
					Utility.ShowMsg("[Mã hóa đơn] & [Kí hiệu] & [Số quyển] hóa đơn không được để trống");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtSerie_Dau.Text) || string.IsNullOrEmpty(this.txtSerie_Cuoi.Text))
				{
					Utility.ShowMsg("Số serie hóa đơn không được để trống");
					return false;
				}
				if (this.txtSerie_Dau.Text.Length != this.txtSerie_Cuoi.Text.Length)
				{
					Utility.ShowMsg("Số ký tự của serie đầu và serie cuối phải giống nhau");
					return false;
				}
				if (string.Compare(this.txtSerie_Dau.Text, this.txtSerie_Cuoi.Text, StringComparison.InvariantCulture) > 0)
				{
					Utility.ShowMsg("Serie đầu phải nhỏ hơn serie cuối");
					return false;
				}
				if (this.dtpHetHieuLuc.Value.Date - this.dtpHieuLuc.Value.Date < TimeSpan.FromDays(30.0))
				{
					if (!Utility.AcceptQuestion("Đề nghị xác nhận sử dụng hóa đơn dưới 30 ngày", "Thông báo", false))
					{
						return false;
					}
				}
				if (this.currentDr == null && HoadonMau.CreateQuery().WHERE(HoadonMau.Columns.MauHoadon, this.txtMau_HD.Text).AND(HoadonMau.Columns.KiHieu, this.txtKi_Hieu.Text).AND(HoadonMau.Columns.MaQuyen, this.txtSoQuyen.Text).GetRecordCount() > 0)
				{
					Utility.ShowMsg(string.Format("Tồn tại mã hóa đơn {0} -  kí hiệu {1} - Số Quyển {2}", this.txtMau_HD.Text, this.txtKi_Hieu.Text, this.txtSoQuyen.Text));
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x001E1808 File Offset: 0x001DFA08
		private void dtpHieuLuc_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpHetHieuLuc.Value < this.dtpHieuLuc.Value)
			{
				this.dtpHetHieuLuc.Value = this.dtpHieuLuc.Value;
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x001E1850 File Offset: 0x001DFA50
		private void dtpHetHieuLuc_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpHetHieuLuc.Value < this.dtpHieuLuc.Value)
			{
				this.dtpHieuLuc.Value = this.dtpHetHieuLuc.Value;
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x001E1898 File Offset: 0x001DFA98
		private void frm_AddRedInvoice_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.Control)
				{
					Keys keyCode = e.KeyCode;
					if (keyCode == Keys.S)
					{
						this.cmdGhi.PerformClick();
					}
				}
				else
				{
					Keys keyCode = e.KeyCode;
					if (keyCode == Keys.Escape)
					{
						this.cmdThoat.PerformClick();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x001E1918 File Offset: 0x001DFB18
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x001E1922 File Offset: 0x001DFB22
		private void txtSerie_Dau_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x001E192C File Offset: 0x001DFB2C
		private void txtSerie_Cuoi_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x040019F9 RID: 6649
		public DataTable dtList;

		// Token: 0x040019FA RID: 6650
		private DataTable dtTrang_Thai;

		// Token: 0x040019FB RID: 6651
		private DataRow currentDr;
	}
}
