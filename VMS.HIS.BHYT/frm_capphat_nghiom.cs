using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT
{
	// Token: 0x02000009 RID: 9
	public partial class frm_capphat_nghiom : Form
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00011DE8 File Offset: 0x0000FFE8
		public frm_capphat_nghiom()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00011E10 File Offset: 0x00010010
		private void frm_AddRedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadSerieDauCuoi();
				if (this.id_capphat > 0)
				{
					this.LoadInvoice();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00011E64 File Offset: 0x00010064
		private void LoadSerieDauCuoi()
		{
			this.objnghiom = new Select().From(NghiomMau.Schema).Where(NghiomMau.Columns.IdMau).IsEqualTo(this.HDON_MAU_ID).ExecuteSingle<NghiomMau>();
			this.txtMau_HD.Text = this.objnghiom.MauNghiom;
			this.txtKi_Hieu.Text = this.objnghiom.KiHieu;
			this.txtSoQuyen.Text = this.objnghiom.MaQuyen;
			this.lblSerieDau.Text = string.Format("({0})", this.objnghiom.SerieDau);
			this.txtSerie_Dau.MaxLength = this.lblSerieDau.Text.Length - 2;
			this.lblSerieCuoi.Text = string.Format("({0})", this.objnghiom.SerieCuoi);
			this.txtSerie_Cuoi.MaxLength = this.lblSerieCuoi.Text.Length - 2;
			this.txtSerie_HienTai.MaxLength = this.lblSerieCuoi.Text.Length - 2;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00011F88 File Offset: 0x00010188
		private void LoadInvoice()
		{
			this.objCapPhat = new Select().From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(this.id_capphat).ExecuteSingle<NghiomCapphat>();
			this.txtSerie_Dau.Text = this.objCapPhat.SerieDau;
			this.txtSerie_Cuoi.Text = this.objCapPhat.SerieCuoi;
			this.txtSoQuyen.Text = this.objnghiom.MaQuyen;
			this.txtSerie_HienTai.Text = this.objCapPhat.SerieHientai;
			this.cboTrang_Thai.SelectedIndex = Utility.Int32Dbnull(this.objCapPhat.TrangThai);
			this.currentDr = Utility.GetDataRow(this.dtCapPhat, new string[]
			{
				NghiomCapphat.Columns.IdCapphat
			}, new object[]
			{
				this.id_capphat
			});
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00012080 File Offset: 0x00010280
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.ValidObj())
			{
				try
				{
					if (this.id_capphat <= 0)
					{
						NghiomCapphat nghiomCapphat = new NghiomCapphat();
						nghiomCapphat.IdMau = (long)this.HDON_MAU_ID;
						nghiomCapphat.MauNghiom = this.txtMau_HD.Text;
						nghiomCapphat.KiHieu = this.txtKi_Hieu.Text;
						nghiomCapphat.MaQuyen = this.txtSoQuyen.Text;
						nghiomCapphat.SerieDau = this.txtSerie_Dau.Text;
						nghiomCapphat.SerieCuoi = this.txtSerie_Cuoi.Text;
						nghiomCapphat.SerieHientai = this.txtSerie_HienTai.Text;
						nghiomCapphat.NgayCapphat = globalVariables.SysDate;
						nghiomCapphat.TrangThai = Utility.Int16Dbnull(this.cboTrang_Thai.SelectedValue);
						nghiomCapphat.IsNew = true;
						nghiomCapphat.Save();
						this.id_capphat = Utility.Int32Dbnull(nghiomCapphat.IdCapphat);
						new Update(NghiomMau.Schema).Set(NghiomMau.Columns.TrangThai).EqualTo(1).Where(NghiomMau.Columns.IdMau).IsEqualTo(this.HDON_MAU_ID).Execute();
						DataRow row = this.dtCapPhat.NewRow();
						this.ProcessData(ref row);
						this.dtCapPhat.Rows.InsertAt(row, 0);
						this.dtCapPhat.AcceptChanges();
					}
					else
					{
						int num = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, this.objCapPhat.IdCapphat).GetMin(HoadonLog.Columns.Serie), 0);
						int num2 = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, this.objCapPhat.IdCapphat).GetMax(HoadonLog.Columns.Serie), 0);
						if (Utility.Int32Dbnull(this.txtSerie_Dau.Text) > num && num > 0)
						{
							Utility.ShowMsg(string.Concat(new object[]
							{
								"Đã có số seri ",
								num,
								" đc in nhỏ hơn số Seri đầu : ",
								this.txtSerie_Dau.Text
							}));
							this.txtSerie_Dau.Focus();
							return;
						}
						if (Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) < num2 && num2 > 0)
						{
							Utility.ShowMsg(string.Concat(new object[]
							{
								"Đã có số seri ",
								num2,
								" đc in lớn hơn số Seri cuối : ",
								this.txtSerie_Dau.Text
							}));
							this.txtSerie_Cuoi.Focus();
							return;
						}
						this.objCapPhat.SerieDau = this.txtSerie_Dau.Text;
						this.objCapPhat.SerieCuoi = this.txtSerie_Cuoi.Text;
						this.objCapPhat.SerieHientai = this.txtSerie_HienTai.Text;
						this.objCapPhat.TrangThai = Utility.Int16Dbnull(this.cboTrang_Thai.SelectedValue);
						this.objCapPhat.IsNew = false;
						this.objCapPhat.Save();
						this.ProcessData(ref this.currentDr);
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

		// Token: 0x06000054 RID: 84 RVA: 0x00012420 File Offset: 0x00010620
		private void ProcessData(ref DataRow dr)
		{
			dr[NghiomCapphat.Columns.IdCapphat] = this.id_capphat;
			dr[NghiomCapphat.Columns.MauNghiom] = this.txtMau_HD.Text;
			dr[NghiomCapphat.Columns.KiHieu] = this.txtKi_Hieu.Text;
			dr[NghiomCapphat.Columns.MaQuyen] = this.txtSoQuyen.Text;
			dr[NghiomCapphat.Columns.SerieDau] = this.txtSerie_Dau.Text;
			dr[NghiomCapphat.Columns.SerieCuoi] = this.txtSerie_Cuoi.Text;
			dr[NghiomCapphat.Columns.SerieHientai] = this.txtSerie_HienTai.Text;
			dr[NghiomCapphat.Columns.TrangThai] = this.cboTrang_Thai.SelectedIndex;
			dr["TRANG_THAI_Message"] = this.cboTrang_Thai.Text;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0001250C File Offset: 0x0001070C
		private bool ValidObj()
		{
			try
			{
				if (string.IsNullOrEmpty(this.txtMau_HD.Text) | string.IsNullOrEmpty(this.txtKi_Hieu.Text))
				{
					Utility.ShowMsg("Mẫu nghỉ ốm và kí hiệu nghỉ ốm không được để trống");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtSerie_Dau.Text) | string.IsNullOrEmpty(this.txtSerie_Cuoi.Text))
				{
					Utility.ShowMsg("Số serie nghỉ ốm không được để trống");
					return false;
				}
				if (this.txtSerie_Dau.Text.Length != this.txtSerie_Cuoi.Text.Length | this.txtSerie_Dau.Text.Length != this.objnghiom.SerieDau.Length)
				{
					Utility.ShowMsg("Số ký tự của serie đầu và serie cuối không đúng");
					return false;
				}
				if (string.Compare(this.txtSerie_Dau.Text, this.txtSerie_Cuoi.Text, StringComparison.InvariantCulture) > 0)
				{
					Utility.ShowMsg("Serie đầu phải nhỏ hơn serie cuối");
					return false;
				}
				if (string.Compare(this.objnghiom.SerieDau, this.txtSerie_Dau.Text, StringComparison.InvariantCulture) > 0 | string.Compare(this.txtSerie_Cuoi.Text, this.objnghiom.SerieCuoi, StringComparison.InvariantCulture) > 0)
				{
					Utility.ShowMsg(string.Format("Serie đầu hoặc cuối cần được nhập trong khoảng {0} đến {1}", this.lblSerieDau.Text, this.txtSerie_Cuoi.Text));
					return false;
				}
				foreach (DataRow dataRow in this.dtCapPhat.Select(NghiomCapphat.Columns.IdMau + " = " + this.HDON_MAU_ID))
				{
					if (this.id_capphat <= 0 || (this.id_capphat > 0 && this.id_capphat != Utility.Int32Dbnull(dataRow[NghiomCapphat.Columns.IdCapphat])))
					{
						int num = Utility.Int32Dbnull(dataRow[NghiomCapphat.Columns.SerieDau]);
						int num2 = Utility.Int32Dbnull(dataRow[NghiomCapphat.Columns.SerieCuoi]);
						if ((Utility.Int32Dbnull(this.txtSerie_Dau.Text) >= num & Utility.Int32Dbnull(this.txtSerie_Dau.Text) <= num2) || (Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) >= num & Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) <= num2) || (Utility.Int32Dbnull(this.txtSerie_Dau.Text) <= num & Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) >= num2))
						{
							Utility.ShowMsg(string.Format("Đã có serie trong khoảng ({0} - {1}) được cấp phát", this.txtSerie_Dau.Text, this.txtSerie_Cuoi.Text));
							return false;
						}
					}
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00012848 File Offset: 0x00010A48
		private void frm_AddRedInvoice_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{TAB}");
				}
				else if (e.Control && e.KeyCode == Keys.S)
				{
					this.cmdGhi_Click(this.cmdGhi, new EventArgs());
				}
				else if (e.Control && e.KeyCode == Keys.Escape)
				{
					this.cmdThoat_Click(this.cmdThoat, new EventArgs());
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00012900 File Offset: 0x00010B00
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0001290A File Offset: 0x00010B0A
		private void txtSerie_Dau_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00012914 File Offset: 0x00010B14
		private void txtSerie_Cuoi_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x04000075 RID: 117
		public DataTable dtCapPhat;

		// Token: 0x04000076 RID: 118
		public int HDON_MAU_ID;

		// Token: 0x04000077 RID: 119
		public int id_capphat = -1;

		// Token: 0x04000078 RID: 120
		private DataRow currentDr;

		// Token: 0x04000079 RID: 121
		private NghiomCapphat objCapPhat;

		// Token: 0x0400007A RID: 122
		private NghiomMau objnghiom;
	}
}
