using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000123 RID: 291
	public partial class frm_Chondanhmucdungchung : Form
	{
		// Token: 0x06001F1D RID: 7965 RVA: 0x003CFE98 File Offset: 0x003CE098
		public frm_Chondanhmucdungchung(string loaidanhmuc, string title1, string title2, string _name)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Text = title1;
			this.txtDmucchung.LOAI_DANHMUC = loaidanhmuc;
			this.lblTitle1.Text = title1;
			this.lblTitle2.Text = title2;
			this.lblName.Text = _name;
			this._name = _name;
			this.InitEvents();
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x003CFF38 File Offset: 0x003CE138
		private void InitEvents()
		{
			base.FormClosing += this.frm_Chondanhmucdungchung_FormClosing;
			base.Load += this.frm_Chondanhmucdungchung_Load;
			base.KeyDown += this.frm_Chondanhmucdungchung_KeyDown;
			this.txtDmucchung._OnShowData += this.txtDmucchung__OnShowData;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdSave.Click += this.cmdSave_Click;
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x003CFFC8 File Offset: 0x003CE1C8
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

		// Token: 0x06001F20 RID: 7968 RVA: 0x003D002B File Offset: 0x003CE22B
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x003D0038 File Offset: 0x003CE238
		private void frm_Chondanhmucdungchung_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001F22 RID: 7970 RVA: 0x003D00AC File Offset: 0x003CE2AC
		private void frm_Chondanhmucdungchung_Load(object sender, EventArgs e)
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

		// Token: 0x06001F23 RID: 7971 RVA: 0x003D010C File Offset: 0x003CE30C
		private void frm_Chondanhmucdungchung_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x003D0110 File Offset: 0x003CE310
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				if (this.isValidData())
				{
					this.ma = this.txtDmucchung.myCode;
					this.ten = Utility.DoTrim(this.txtDmucchung.Text);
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

		// Token: 0x06001F25 RID: 7973 RVA: 0x003D01C8 File Offset: 0x003CE3C8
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

		// Token: 0x040032A6 RID: 12966
		public string ma = "";

		// Token: 0x040032A7 RID: 12967
		public string ten = "";

		// Token: 0x040032A8 RID: 12968
		public bool m_blnCancel = true;

		// Token: 0x040032A9 RID: 12969
		private string _name = "";
	}
}
