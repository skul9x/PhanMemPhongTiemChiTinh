using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000070 RID: 112
	public partial class frmDanhSachKiemKe : Form
	{
		// Token: 0x060007AD RID: 1965 RVA: 0x001076AC File Offset: 0x001058AC
		public frmDanhSachKiemKe(string kiemke)
		{
			this.InitializeComponent();
			this.loai = kiemke;
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x001076FB File Offset: 0x001058FB
		private void cmdClear_Click(object sender, EventArgs e)
		{
			this.rtbkiemke.Clear();
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0010770C File Offset: 0x0010590C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.rtbkiemke.TextLength > 0)
			{
				TThanhphanKiemke tthanhphanKiemke = new Select().From(TThanhphanKiemke.Schema).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(this.loai).ExecuteSingle<TThanhphanKiemke>();
				if (tthanhphanKiemke != null)
				{
					new Update(TThanhphanKiemke.Schema).Set(TThanhphanKiemke.Columns.ThanhPhan).EqualTo(this.rtbkiemke.Rtf).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(this.loai).Execute();
				}
				else
				{
					new TThanhphanKiemke
					{
						ThanhPhan = this.rtbkiemke.Rtf,
						IdKho = new int?(this.IdKho),
						Mota = this.loai.Trim(),
						IsNew = true
					}.Save();
				}
				Utility.ShowMsg("Cập nhật thành công ban kiểm kê");
			}
			else
			{
				Utility.ShowMsg("Thành phần kiểm kê không được trống");
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00107810 File Offset: 0x00105A10
		private void frmDanhSachKiemKe_Load(object sender, EventArgs e)
		{
			this.w = base.Width;
			TThanhphanKiemke tthanhphanKiemke = new Select().From(TThanhphanKiemke.Schema).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(this.loai).ExecuteSingle<TThanhphanKiemke>();
			if (tthanhphanKiemke != null)
			{
				this.rtbkiemke.Rtf = tthanhphanKiemke.ThanhPhan;
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00107870 File Offset: 0x00105A70
		private void chkPortrait_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkPortrait.Checked)
			{
				base.Width = 842;
			}
			else
			{
				base.Width = this.w;
			}
		}

		// Token: 0x04000E71 RID: 3697
		private string loai = "";

		// Token: 0x04000E72 RID: 3698
		public int IdKho = -1;

		// Token: 0x04000E73 RID: 3699
		private int w = 720;
	}
}
