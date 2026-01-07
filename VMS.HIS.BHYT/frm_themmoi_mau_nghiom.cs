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

namespace VMS.HIS.BHYT
{
	// Token: 0x0200000B RID: 11
	public partial class frm_themmoi_mau_nghiom : Form
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00014E3C File Offset: 0x0001303C
		public frm_themmoi_mau_nghiom()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00014E5C File Offset: 0x0001305C
		private void frm_themmoi_mau_nghiom_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtpHieuLuc.Value = globalVariables.SysDate;
				this.dtpHetHieuLuc.Value = globalVariables.SysDate;
				this.txtNguoi_Tao.Text = globalVariables.UserName;
				this.cboTrang_Thai.SelectedIndex = 0;
				if (!string.IsNullOrEmpty(this.txtmau.Text))
				{
					this.LoadInvoice();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00014EEC File Offset: 0x000130EC
		private void LoadInvoice()
		{
			NghiomMau nghiomMau = new Select().From(NghiomMau.Schema).Where(NghiomMau.Columns.MauNghiom).IsEqualTo(this.txtmau.Text).And(NghiomMau.Columns.KiHieu).IsEqualTo(this.txtKi_Hieu.Text).ExecuteSingle<NghiomMau>();
			this.txtSerie_Dau.Text = nghiomMau.SerieDau;
			this.txtSerie_Cuoi.Text = nghiomMau.SerieCuoi;
			this.txtSoQuyen.Text = nghiomMau.MaQuyen;
			this.txtNguoi_Tao.Text = nghiomMau.NguoiTao;
			if (nghiomMau.NgayTao != null)
			{
				this.txtNgay_Tao.Text = nghiomMau.NgayTao.Value.ToString("dd/MM/yyyy");
			}
			this.dtpHieuLuc.Value = Convert.ToDateTime(nghiomMau.NgayBatdau);
			this.dtpHetHieuLuc.Value = Convert.ToDateTime(nghiomMau.NgayKetthuc);
			this.txtNguoi_Sua.Text = Utility.sDbnull(nghiomMau.NguoiSua);
			this.txtNgay_Sua.Text = ((nghiomMau.NgaySua == null) ? "" : nghiomMau.NgaySua.Value.ToString("dd/MM/yyyy"));
			this.cboTrang_Thai.SelectedValue = nghiomMau.TrangThai;
			this.currentDr = Utility.GetDataRow(this.dtList, new string[]
			{
				NghiomMau.Columns.MauNghiom,
				NghiomMau.Columns.KiHieu
			}, new object[]
			{
				this.txtmau.Text,
				this.txtKi_Hieu.Text
			});
			this.txtNguoi_Sua.Text = globalVariables.UserName;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000150D4 File Offset: 0x000132D4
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
						NghiomMau nghiomMau = new NghiomMau();
						nghiomMau.MauNghiom = this.txtmau.Text;
						nghiomMau.KiHieu = this.txtKi_Hieu.Text;
						nghiomMau.MaQuyen = this.txtSoQuyen.Text;
						nghiomMau.SerieDau = this.txtSerie_Dau.Text;
						nghiomMau.SerieCuoi = this.txtSerie_Cuoi.Text;
						nghiomMau.NgayBatdau = new DateTime?(this.dtpHieuLuc.Value.Date);
						nghiomMau.NgayKetthuc = new DateTime?(this.dtpHetHieuLuc.Value.Date);
						nghiomMau.TrangThai = new short?(0);
						nghiomMau.NgayTao = new DateTime?(sysDate);
						nghiomMau.NguoiTao = globalVariables.UserName;
						nghiomMau.IsNew = true;
						nghiomMau.Save();
						DataRow row = this.dtList.NewRow();
						this.ProcessData(ref row, Utility.Int32Dbnull(nghiomMau.IdMau, -1));
						this.dtList.Rows.InsertAt(row, 0);
						this.dtList.AcceptChanges();
					}
					else
					{
						DateTime sysDate = globalVariables.SysDate;
						this.txtNgay_Sua.Text = sysDate.ToString();
						this.txtNguoi_Sua.Text = globalVariables.UserName;
						new Update(NghiomMau.Schema).Set(NghiomMau.Columns.MauNghiom).EqualTo(this.txtmau.Text).Set(NghiomMau.Columns.KiHieu).EqualTo(this.txtKi_Hieu.Text).Set(NghiomMau.Columns.SerieDau).EqualTo(this.txtSerie_Dau.Text).Set(NghiomMau.Columns.MaQuyen).EqualTo(this.txtSoQuyen.Text).Set(NghiomMau.Columns.SerieCuoi).EqualTo(this.txtSerie_Cuoi.Text).Set(NghiomMau.Columns.NgayBatdau).EqualTo(this.dtpHieuLuc.Value.Date).Set(NghiomMau.Columns.NgayKetthuc).EqualTo(this.dtpHetHieuLuc.Value.Date).Set(NghiomMau.Columns.NguoiSua).EqualTo(this.txtNguoi_Sua.Text).Set(NghiomMau.Columns.NgaySua).EqualTo(sysDate).Where(NghiomMau.Columns.IdMau).IsEqualTo(Utility.sDbnull(this.currentDr[NghiomMau.Columns.IdMau])).Execute();
						this.ProcessData(ref this.currentDr, Utility.Int32Dbnull(this.currentDr[NghiomMau.Columns.IdMau]));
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

		// Token: 0x0600006A RID: 106 RVA: 0x00015420 File Offset: 0x00013620
		private void ProcessData(ref DataRow dr, int HDMau_Id)
		{
			dr[NghiomMau.Columns.IdMau] = HDMau_Id;
			dr[NghiomMau.Columns.MauNghiom] = this.txtmau.Text;
			dr[NghiomMau.Columns.KiHieu] = this.txtKi_Hieu.Text;
			dr[NghiomMau.Columns.SerieDau] = this.txtSerie_Dau.Text;
			dr[NghiomMau.Columns.SerieCuoi] = this.txtSerie_Cuoi.Text;
			dr[NghiomMau.Columns.NgayBatdau] = this.dtpHieuLuc.Value.ToString("dd/MM/yyyy");
			dr[NghiomMau.Columns.NgayKetthuc] = this.dtpHetHieuLuc.Value.ToString("dd/MM/yyyy");
			dr[NghiomMau.Columns.TrangThai] = this.cboTrang_Thai.SelectedIndex;
			dr[NghiomMau.Columns.NgayTao] = this.txtNgay_Tao.Text;
			dr[NghiomMau.Columns.NguoiTao] = this.txtNguoi_Tao.Text;
			if (!string.IsNullOrEmpty(this.txtNgay_Sua.Text))
			{
				dr[NghiomMau.Columns.NgaySua] = this.txtNgay_Sua.Text;
				dr[NghiomMau.Columns.NguoiSua] = this.txtNguoi_Sua.Text;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00015580 File Offset: 0x00013780
		private bool ValidObj()
		{
			try
			{
				if (string.IsNullOrEmpty(this.txtmau.Text) || string.IsNullOrEmpty(this.txtKi_Hieu.Text))
				{
					Utility.ShowMsg("[Mã quyển] & [Kí hiệu] & [Số quyển] nghỉ ốm không được để trống");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtSerie_Dau.Text) || string.IsNullOrEmpty(this.txtSerie_Cuoi.Text))
				{
					Utility.ShowMsg("Số serie nghỉ ốm không được để trống");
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
					if (!Utility.AcceptQuestion("Đề nghị xác nhận sử dụng mẫu nghỉ ốm dưới 30 ngày", "Thông báo", false))
					{
						return false;
					}
				}
				if (this.currentDr == null && NghiomMau.CreateQuery().WHERE(NghiomMau.Columns.MauNghiom, this.txtmau.Text).AND(NghiomMau.Columns.KiHieu, this.txtKi_Hieu.Text).AND(NghiomMau.Columns.MaQuyen, this.txtSoQuyen.Text).GetRecordCount() > 0)
				{
					Utility.ShowMsg(string.Format("Tồn tại mã nghỉ ốm {0} -  kí hiệu {1} - Số Quyển {2}", this.txtmau.Text, this.txtKi_Hieu.Text, this.txtSoQuyen.Text));
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000157AC File Offset: 0x000139AC
		private void dtpHieuLuc_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpHetHieuLuc.Value < this.dtpHieuLuc.Value)
			{
				this.dtpHetHieuLuc.Value = this.dtpHieuLuc.Value;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000157F4 File Offset: 0x000139F4
		private void dtpHetHieuLuc_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpHetHieuLuc.Value < this.dtpHieuLuc.Value)
			{
				this.dtpHieuLuc.Value = this.dtpHetHieuLuc.Value;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0001583C File Offset: 0x00013A3C
		private void frm_themmoi_mau_nghiom_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600006F RID: 111 RVA: 0x000158BC File Offset: 0x00013ABC
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000158C6 File Offset: 0x00013AC6
		private void txtSerie_Dau_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000158D0 File Offset: 0x00013AD0
		private void txtSerie_Cuoi_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x040000B1 RID: 177
		public DataTable dtList;

		// Token: 0x040000B2 RID: 178
		private DataRow currentDr;
	}
}
