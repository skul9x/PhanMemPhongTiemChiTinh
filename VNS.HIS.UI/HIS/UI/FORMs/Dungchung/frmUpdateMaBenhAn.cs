using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000073 RID: 115
	public partial class frmUpdateMaBenhAn : Form
	{
		// Token: 0x060007C3 RID: 1987 RVA: 0x0010A5AB File Offset: 0x001087AB
		public frmUpdateMaBenhAn()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0010A5CC File Offset: 0x001087CC
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cboloaibenhan.SelectedIndex <= 0)
				{
					Utility.ShowMsg("Bạn phải chọn loại bệnh án");
					this.cboloaibenhan.Focus();
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(this.txtmabenhanmoi.Text).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(this.cboloaibenhan.SelectedValue);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Mã lần khám này đang được sử dụng cho bệnh nhân khác! Bạn cần check lại mã lượt khám khác");
						this.txtmabenhanmoi.Focus();
					}
					else
					{
						StoredProcedure storedProcedure = SPs.SpUpdateMaBenhAn(Utility.sDbnull(this.txtmalankham.Text), Utility.sDbnull(this.txtmabenhanmoi.Text));
						storedProcedure.Execute();
						Utility.ShowMsg("Bạn update số bệnh án thành công!");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0010A6E0 File Offset: 0x001088E0
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
			base.Dispose();
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0010A6F4 File Offset: 0x001088F4
		private void frmUpdateMaBenhAn_Load(object sender, EventArgs e)
		{
			this.cboloaibenhan.SelectedIndex = 0;
			if (Utility.Int64Dbnull(this.txtidbenhnhancu.Text) > 0L)
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhancu.Text)).ExecuteSingle<KcbDanhsachBenhnhan>();
				if (kcbDanhsachBenhnhan != null)
				{
					this.txttenbenhnhancu.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
					this.txtnamsinhcu.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
				}
			}
		}
	}
}
