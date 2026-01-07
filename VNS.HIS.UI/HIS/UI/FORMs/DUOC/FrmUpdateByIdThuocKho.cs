using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.DUOC
{
	// Token: 0x0200008A RID: 138
	public partial class FrmUpdateByIdThuocKho : Form
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x00139E50 File Offset: 0x00138050
		public FrmUpdateByIdThuocKho()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00139F08 File Offset: 0x00138108
		private void FrmUpdateByIdThuocKho_Load(object sender, EventArgs e)
		{
			this.lblThongtin.Text = string.Format("Bạn đang sửa thông tin của thuốc: {0} - {1}", this.IdThuoc, this.TenThuoc);
			this.dtpngayhethan_new.Focus();
			this.txtidthuockho_old.Text = Utility.sDbnull(this.IdThuockho, -1);
			this.dtpngayhethan_old.Value = Convert.ToDateTime(this.Ngayhethan);
			this.dtpngaynhap_old.Value = Convert.ToDateTime(this.Ngaynhap);
			this.txtDongia_old.Text = Utility.sDbnull(this.Gianhap, 0);
			this.txtgiadv_old.Text = Utility.sDbnull(this.Giadv, 0);
			this.txtgiabhyt_old.Text = Utility.sDbnull(this.Giabhyt, 0);
			this.txtsolo_old.Text = Utility.sDbnull(this.Solo, "");
			this.txtptdt_old.Text = Utility.sDbnull(this.phuthu_dt, 0);
			this.txtpttt_old.Text = Utility.sDbnull(this.phuthu_tt, 0);
			this.txtsodangky_old.Text = Utility.sDbnull(this.sodangky, "");
			this.txtsottthau_old.Text = Utility.sDbnull(this.stt_thau, "");
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0013A098 File Offset: 0x00138298
		private void cmdCopy_Click(object sender, EventArgs e)
		{
			this.txtidthuockho_new.Text = this.txtidthuockho_old.Text;
			this.dtpngayhethan_new.Value = this.dtpngayhethan_old.Value;
			this.dtpngaynhap_new.Value = this.dtpngaynhap_old.Value;
			this.txtDongia_new.Text = this.txtDongia_old.Text;
			this.txtgiadv_new.Text = this.txtgiadv_old.Text;
			this.txtgiabhyt_new.Text = this.txtgiabhyt_old.Text;
			this.txtptdt_new.Text = this.txtptdt_old.Text;
			this.txtpttt_new.Text = this.txtpttt_old.Text;
			this.txtsolo_new.Text = this.txtsolo_old.Text;
			this.txtsodangky_new.Text = this.txtsodangky_old.Text;
			this.txtsottthau_new.Text = this.txtsottthau_old.Text;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0013A1A3 File Offset: 0x001383A3
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0013A1B0 File Offset: 0x001383B0
		private bool Ivalidata()
		{
			bool result;
			if (this.dtpngayhethan_new.Value <= globalVariables.SysDate)
			{
				Utility.ShowMsg("Ngày hết hạn không thể nhỏ hơn ngày hiện tại được");
				this.dtpngayhethan_new.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0013A1FC File Offset: 0x001383FC
		private void cmdupdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Coquyen("quyen_suathongtin_thuoc"))
				{
					if (this.Ivalidata())
					{
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn sửa thông tin của thuốc {0} không?", this.TenThuoc), "Question", true))
						{
							StoredProcedure storedProcedure = SPs.SpThuocUpdateByIdThuockho(new long?(Utility.Int64Dbnull(this.txtidthuockho_new.Text)), new DateTime?(this.dtpngayhethan_new.Value), new DateTime?(this.dtpngaynhap_new.Value), new decimal?(Utility.DecimaltoDbnull(this.txtDongia_new.Text, 0)), new decimal?(Utility.DecimaltoDbnull(this.txtgiadv_new.Text, 0)), new decimal?(Utility.DecimaltoDbnull(this.txtgiabhyt_new.Text, 0)), Utility.sDbnull(this.txtsolo_new.Text), new decimal?(Utility.DecimaltoDbnull(this.txtptdt_new.Text, 0)), new decimal?(Utility.DecimaltoDbnull(this.txtpttt_new.Text)), Utility.sDbnull(this.txtsodangky_new.Text, ""), Utility.sDbnull(this.txtsottthau_new.Text, ""));
							storedProcedure.Execute();
							Utility.ShowMsg("Bạn thực hiện sửa thông tin thuốc thành công");
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện sửa thông tin thuốc {0} - {1} có id thuốc là {2} - {3}", new object[]
							{
								this.IdThuoc,
								this.TenThuoc,
								this.IdThuockho,
								storedProcedure
							}), action.Update, "");
						}
					}
				}
				else
				{
					Utility.ShowMsg("Bạn chưa được phân quyền sửa thông tin thuốc!");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0013A3FC File Offset: 0x001385FC
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0013A400 File Offset: 0x00138600
		private void FrmUpdateByIdThuocKho_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdupdate.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.C)
			{
				this.cmdCopy.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x04001169 RID: 4457
		public long IdThuockho = 0L;

		// Token: 0x0400116A RID: 4458
		public DateTime Ngayhethan = DateTime.Now;

		// Token: 0x0400116B RID: 4459
		public DateTime Ngaynhap = DateTime.Now;

		// Token: 0x0400116C RID: 4460
		public decimal Gianhap = 0m;

		// Token: 0x0400116D RID: 4461
		public decimal Giadv = 0m;

		// Token: 0x0400116E RID: 4462
		public decimal Giabhyt = 0m;

		// Token: 0x0400116F RID: 4463
		public decimal phuthu_dt = 0m;

		// Token: 0x04001170 RID: 4464
		public decimal phuthu_tt = 0m;

		// Token: 0x04001171 RID: 4465
		public string Solo = "";

		// Token: 0x04001172 RID: 4466
		public int IdThuoc = -1;

		// Token: 0x04001173 RID: 4467
		public string TenThuoc = "";

		// Token: 0x04001174 RID: 4468
		public string sodangky = "";

		// Token: 0x04001175 RID: 4469
		public string stt_thau = "";
	}
}
