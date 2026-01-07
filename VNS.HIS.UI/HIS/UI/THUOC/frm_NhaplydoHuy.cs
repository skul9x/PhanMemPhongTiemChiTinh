using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008E RID: 142
	public partial class frm_NhaplydoHuy : Form
	{
		// Token: 0x060009DB RID: 2523 RVA: 0x0013F2AC File Offset: 0x0013D4AC
		public frm_NhaplydoHuy()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.DialogResult = DialogResult.Cancel;
			this.dtNgaythuchien.Value = DateTime.Now;
			this._name = this.lblName.Text;
			this.InitEvents();
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0013F33C File Offset: 0x0013D53C
		public frm_NhaplydoHuy(string loaidanhmuc, string title1, string title2, string _name, string ngaythuchien)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.DialogResult = DialogResult.Cancel;
			this.dtNgaythuchien.Value = DateTime.Now;
			this.Text = title1;
			this.lblDate.Text = ngaythuchien;
			this.txtDmucchung.LOAI_DANHMUC = loaidanhmuc;
			this.lblTitle1.Text = title1;
			this.lblTitle2.Text = title2;
			this.lblName.Text = _name;
			this._name = _name;
			this.InitEvents();
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0013F410 File Offset: 0x0013D610
		private void InitEvents()
		{
			base.FormClosing += this.frm_NhaplydoHuy_FormClosing;
			base.Load += this.frm_NhaplydoHuy_Load;
			base.KeyDown += this.frm_NhaplydoHuy_KeyDown;
			this.txtDmucchung._OnShowData += this.txtDmucchung__OnShowData;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdSave.Click += this.cmdSave_Click;
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0013F4A0 File Offset: 0x0013D6A0
		private void txtDmucchung__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDmucchung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDmucchung.myCode;
				this.txtDmucchung.Init();
				this.txtDmucchung.SetCode(myCode);
				this.txtDmucchung.Focus();
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0013F503 File Offset: 0x0013D703
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0013F518 File Offset: 0x0013D718
		private void frm_NhaplydoHuy_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose_Click(this.cmdClose, new EventArgs());
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0013F58C File Offset: 0x0013D78C
		private void frm_NhaplydoHuy_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtDmucchung.Init();
				this.txtDmucchung.Focus();
				this.txtDmucchung.Select();
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0013F5EC File Offset: 0x0013D7EC
		private void frm_NhaplydoHuy_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0013F5F0 File Offset: 0x0013D7F0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				if (this.isValidData())
				{
					this.ma = this.txtDmucchung.myCode;
					this.ten = Utility.DoTrim(this.txtDmucchung.Text);
					this.ngay_thuchien = this.dtNgaythuchien.Value;
					base.DialogResult = DialogResult.OK;
					this.m_blnCancel = false;
					base.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.EnableButton(this.cmdSave, true);
				Utility.ShowMsg("Lỗi khi nhấn nút chấp nhận:\n" + ex.Message);
				throw;
			}
			finally
			{
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0013F6C4 File Offset: 0x0013D8C4
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtDmucchung.myCode == "-1" || Utility.DoTrim(this.txtDmucchung.myCode) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập " + this._name, true);
				this.txtDmucchung.Focus();
				this.txtDmucchung.SelectAll();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x040011F2 RID: 4594
		public DateTime ngay_thuchien = DateTime.Now;

		// Token: 0x040011F3 RID: 4595
		public string ma = "";

		// Token: 0x040011F4 RID: 4596
		public string ten = "";

		// Token: 0x040011F5 RID: 4597
		public bool m_blnCancel = true;

		// Token: 0x040011F6 RID: 4598
		private string _name = "";
	}
}
