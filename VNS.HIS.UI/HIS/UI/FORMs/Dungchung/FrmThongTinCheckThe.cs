using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using VMS.API.Binding.CheckCard;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000071 RID: 113
	public partial class FrmThongTinCheckThe : Form
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00107DD0 File Offset: 0x00105FD0
		public FrmThongTinCheckThe()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			Utility.SetVisualStyle(this);
			this.lblMessega.Text = "";
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00107E28 File Offset: 0x00106028
		private void FrmThongTinCheckThe_Load(object sender, EventArgs e)
		{
			try
			{
				if (this.Kcbnhanlichsu != null)
				{
					if (this.Kcbnhanlichsu != null)
					{
						if (this.Kcbnhanlichsu.maloi == "000")
						{
							this.lblMessega.ForeColor = Color.Blue;
						}
						else
						{
							this.lblMessega.ForeColor = Color.Red;
						}
						this.lblMessega.Text = string.Format("{0} - {1}", this.Kcbnhanlichsu.maloi, this.Kcbnhanlichsu.ghiChu);
						this.txthovaten.Text = this.Kcbnhanlichsu.hoTen;
						this.txtnamsinh.Text = this.Kcbnhanlichsu.ngaySinh;
						if (Utility.Int32Dbnull(this.Kcbnhanlichsu.gioiTinh) == 1 || Utility.sDbnull(this.Kcbnhanlichsu.gioiTinh).ToUpper() == "NAM")
						{
							this.txtgioitinh.Text = "Nam";
						}
						else
						{
							this.txtgioitinh.Text = "Nữ";
						}
						this.txtdiachi.Text = this.Kcbnhanlichsu.diaChi;
						this.txtsobhxh.Text = this.Kcbnhanlichsu.maSoBHXH;
						this.txtmathe.Text = this.Kcbnhanlichsu.maThe;
						this.txtnoikcbbd.Text = this.Kcbnhanlichsu.maDKBD;
						this.txtcoquanbh.Text = this.Kcbnhanlichsu.cqBHXH;
						this.txtmakhuvuc.Text = this.Kcbnhanlichsu.maKV;
						if (Utility.sDbnull(this.Kcbnhanlichsu.gtTheTu, "") != "")
						{
							this.dtptungay.Value = Convert.ToDateTime(this.Kcbnhanlichsu.gtTheTu);
						}
						else
						{
							this.dtptungay.IsNullDate = true;
						}
						if (Utility.sDbnull(this.Kcbnhanlichsu.gtTheDen, "") != "")
						{
							this.dtpdenngay.Value = Convert.ToDateTime(this.Kcbnhanlichsu.gtTheDen);
						}
						else
						{
							this.dtpdenngay.IsNullDate = true;
						}
						if (Utility.sDbnull(this.Kcbnhanlichsu.ngayDu5Nam, "") != "")
						{
							this.dtpngaydu5nam.Value = Convert.ToDateTime(this.Kcbnhanlichsu.ngayDu5Nam);
						}
						else
						{
							this.dtpngaydu5nam.IsNullDate = true;
						}
						this.txtmathemoi.Text = this.Kcbnhanlichsu.maTheMoi;
						if (Utility.sDbnull(this.Kcbnhanlichsu.gtTheTuMoi, "") != "")
						{
							this.dtptungaymoi.Value = Convert.ToDateTime(this.Kcbnhanlichsu.gtTheTuMoi);
						}
						else
						{
							this.dtptungaymoi.IsNullDate = true;
						}
						if (Utility.sDbnull(this.Kcbnhanlichsu.gtTheDenMoi, "") != "")
						{
							this.dtpdenngaymoi.Value = Convert.ToDateTime(this.Kcbnhanlichsu.gtTheDenMoi);
						}
						else
						{
							this.dtpdenngaymoi.IsNullDate = true;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x001081D0 File Offset: 0x001063D0
		private void cmdChapNhan_Click(object sender, EventArgs e)
		{
			this.Chapnhan = true;
			base.Dispose();
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x001081E1 File Offset: 0x001063E1
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x04000E7A RID: 3706
		public KQNhanLichSuKCBBS Kcbnhanlichsu = new KQNhanLichSuKCBBS();

		// Token: 0x04000E7B RID: 3707
		public bool Chapnhan = false;
	}
}
