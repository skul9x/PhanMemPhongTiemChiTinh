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
	// Token: 0x02000074 RID: 116
	public partial class frmUpdateMaLanKham : Form
	{
		// Token: 0x060007C9 RID: 1993 RVA: 0x0010B1C4 File Offset: 0x001093C4
		public frmUpdateMaLanKham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0010B1E4 File Offset: 0x001093E4
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.sDbnull(this.txtmabenhnhanmoi.Text).Length != 8)
				{
					Utility.ShowMsg("Mã lần khám không đúng định dạng! Bạn cần check lại mã lượt khám khác");
					this.txtmabenhnhanmoi.SelectAll();
					this.txtmabenhnhanmoi.Focus();
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtmabenhnhanmoi.Text);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Mã lần khám này đang được sử dụng cho bệnh nhân khác! Bạn cần check lại mã lượt khám khác");
						this.txtmabenhnhanmoi.Focus();
					}
					else
					{
						ActionResult actionResult = this.UpdateMaLanKham();
						if (actionResult == ActionResult.Error)
						{
							Utility.ShowMsg("Bạn không update lần khám thành công!");
						}
						else
						{
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện update mã lần khám thành công! Từ mã lần khám  {0} sang mã lần khám {1}", Utility.sDbnull(this.txtmabenhnhanmoi.Text), Utility.sDbnull(this.txtmabenhnhancu.Text)), action.Update, "");
							Utility.ShowMsg("Bạn đã update lần khám thành công!");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0010B33C File Offset: 0x0010953C
		private ActionResult UpdateMaLanKham()
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.SpUpdateMaLuotKham(Utility.sDbnull(this.txtmabenhnhanmoi.Text), Utility.sDbnull(this.txtmabenhnhancu.Text));
						storedProcedure.Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0010B3EC File Offset: 0x001095EC
		private void txtmalankhammoi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtmabenhnhanmoi.Text) != "")
			{
				string text = Utility.AutoFullPatientCode(this.txtmabenhnhanmoi.Text);
				this.txtmabenhnhanmoi.Text = text;
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0010B449 File Offset: 0x00109649
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
			base.Dispose();
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0010B45C File Offset: 0x0010965C
		private void frmUpdateMaLanKham_Load(object sender, EventArgs e)
		{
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

		// Token: 0x060007CF RID: 1999 RVA: 0x0010B500 File Offset: 0x00109700
		private void txtmabenhnhanmoi_Leave(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtmabenhnhanmoi.Text) != "")
			{
				string text = Utility.AutoFullPatientCode(this.txtmabenhnhanmoi.Text);
				this.txtmabenhnhanmoi.Text = text;
			}
		}
	}
}
