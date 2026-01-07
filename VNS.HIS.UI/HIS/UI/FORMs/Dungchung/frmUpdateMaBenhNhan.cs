using System;
using System.ComponentModel;
using System.Drawing;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000072 RID: 114
	public partial class frmUpdateMaBenhNhan : Form
	{
		// Token: 0x060007BA RID: 1978 RVA: 0x00109983 File Offset: 0x00107B83
		public frmUpdateMaBenhNhan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x001099A4 File Offset: 0x00107BA4
		private bool Kiemtra()
		{
			bool result;
			if (Utility.sDbnull(this.txttenbenhnhancu.Text.Trim()) != Utility.sDbnull(this.txttenbenhnhanmoi.Text.Trim()))
			{
				Utility.ShowMsg("Tên bệnh nhân không giống nhau! Bạn không thể update mã bệnh nhân được");
				result = false;
			}
			else if (Utility.Int32Dbnull(this.txtnamsinhcu.Text.Trim()) != Utility.Int32Dbnull(this.txtnamsinhmoi.Text.Trim()))
			{
				Utility.ShowMsg("Năm sinh không giống nhau! Bạn không thể update mã bệnh nhân được");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00109A40 File Offset: 0x00107C40
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Kiemtra())
				{
					ActionResult actionResult = this.UpdateMabenhnhan();
					if (actionResult == ActionResult.Error)
					{
						Utility.ShowMsg("Lỗi không thực hiện ghép mã bệnh nhân ");
					}
					else
					{
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện update mã bệnh nhân thành công! Từ mã {0} sang mã {1}", this.txtmabenhnhancu.Text, this.txtmabenhnhanmoi.Text), action.Update, "");
						Utility.ShowMsg("Bạn đã update mã bệnh nhân thành công!");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00109AF4 File Offset: 0x00107CF4
		private ActionResult UpdateMabenhnhan()
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.SpUpdateMaBenhNhan(Utility.sDbnull(this.txtmabenhnhanmoi.Text), Utility.sDbnull(this.txtmabenhnhancu.Text));
						storedProcedure.Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00109BA4 File Offset: 0x00107DA4
		private void txtmalankhammoi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtmabenhnhanmoi.Text) != "")
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtmabenhnhanmoi.Text)).ExecuteSingle<KcbDanhsachBenhnhan>();
				if (kcbDanhsachBenhnhan != null)
				{
					this.txttenbenhnhanmoi.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
					this.txtnamsinhmoi.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
				}
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00109C59 File Offset: 0x00107E59
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
			base.Dispose();
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00109C6C File Offset: 0x00107E6C
		private void frmUpdateMaBenhNhan_Load(object sender, EventArgs e)
		{
			if (Utility.Int64Dbnull(this.txtmabenhnhancu.Text) > 0L)
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtmabenhnhancu.Text)).ExecuteSingle<KcbDanhsachBenhnhan>();
				if (kcbDanhsachBenhnhan != null)
				{
					this.txttenbenhnhancu.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
					this.txtnamsinhcu.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
				}
			}
		}
	}
}
