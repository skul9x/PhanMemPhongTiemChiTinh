using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x02000125 RID: 293
	public partial class frm_ChietkhauTrenHoadon : Form
	{
		// Token: 0x06001F33 RID: 7987 RVA: 0x003D1B4C File Offset: 0x003CFD4C
		public frm_ChietkhauTrenHoadon()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x003D1BC0 File Offset: 0x003CFDC0
		private void InitEvents()
		{
			base.FormClosing += this.frm_ChietkhauTrenHoadon_FormClosing;
			base.Load += this.frm_ChietkhauTrenHoadon_Load;
			base.KeyDown += this.frm_ChietkhauTrenHoadon_KeyDown;
			this.chkBoChitiet.CheckedChanged += this.chkBoChitiet_CheckedChanged;
			this.txtPtramCK.TextChanged += this.txtPtramCK_TextChanged;
			this.txtPtramCK.ValueChanged += this.txtPtramCK_ValueChanged;
			this.txtTienChietkhau.TextChanged += this.txtTienChietkhau_TextChanged;
			this.txtTienChietkhau.ValueChanged += this.txtTienChietkhau_ValueChanged;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.txtLydochietkhau._OnShowData += this.txtLydochietkhau__OnShowData;
			this.txtLydochietkhau._OnSaveAs += this.txtLydochietkhau__OnSaveAs;
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x003D1CE0 File Offset: 0x003CFEE0
		private void txtLydochietkhau__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLydochietkhau.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydochietkhau.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLydochietkhau.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLydochietkhau.myCode;
					this.txtLydochietkhau.Init();
					this.txtLydochietkhau.SetCode(myCode);
					this.txtLydochietkhau.Focus();
				}
			}
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x003D1D7C File Offset: 0x003CFF7C
		private void txtLydochietkhau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG("LYDOCHIETKHAU");
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydochietkhau.myCode;
				this.txtLydochietkhau.Init();
				this.txtLydochietkhau.SetCode(myCode);
				this.txtLydochietkhau.Focus();
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x003D1DDC File Offset: 0x003CFFDC
		private void txtTienChietkhau_ValueChanged(object sender, EventArgs e)
		{
			this.txtTongtienchietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienChietkhau.Text) + (this.chkBoChitiet.Checked ? 0m : Utility.DecimaltoDbnull(this.txtCKChitiet.Text, 0m)));
			this.txtTongtienCuoicung.Text = (this.TongtienBN - Utility.DecimaltoDbnull(this.txtTongtienchietkhau.Text)).ToString();
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x003D1E75 File Offset: 0x003D0075
		private void txtPtramCK_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x003D1E78 File Offset: 0x003D0078
		private void txtTienChietkhau_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x003D1E7C File Offset: 0x003D007C
		private void chkBoChitiet_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkBoChitiet.Checked)
			{
				this.txtTiensauCK.Text = this.TongtienBN.ToString();
				this.txtTongtienchietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienChietkhau.Text));
			}
			else
			{
				this.txtTiensauCK.Text = (this.TongtienBN - this.TongCKChitiet).ToString();
				this.txtTongtienchietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienChietkhau.Text) + (this.chkBoChitiet.Checked ? 0m : Utility.DecimaltoDbnull(this.txtCKChitiet.Text, 0m)));
			}
			this.txtTongtienCuoicung.Text = (this.TongtienBN - Utility.DecimaltoDbnull(this.txtTongtienchietkhau.Text)).ToString();
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x003D1F94 File Offset: 0x003D0194
		private void txtPtramCK_TextChanged(object sender, EventArgs e)
		{
			this.txtTienChietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTiensauCK.Text) * Utility.DecimaltoDbnull(this.txtPtramCK.Text) / 100m);
			this.txtTongtienchietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienChietkhau.Text) + (this.chkBoChitiet.Checked ? 0m : Utility.DecimaltoDbnull(this.txtCKChitiet.Text, 0m)));
			this.txtTongtienCuoicung.Text = (this.TongtienBN - Utility.DecimaltoDbnull(this.txtTongtienchietkhau.Text)).ToString();
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x003D2074 File Offset: 0x003D0274
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x003D2080 File Offset: 0x003D0280
		private void frm_ChietkhauTrenHoadon_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001F3E RID: 7998 RVA: 0x003D20F4 File Offset: 0x003D02F4
		private void frm_ChietkhauTrenHoadon_Load(object sender, EventArgs e)
		{
			try
			{
				this.setProperties();
				this.txtLydochietkhau.Init();
				this.txtCKChitiet.Text = this.TongCKChitiet.ToString();
				this.txtTongtienBN.Text = this.TongtienBN.ToString();
				this.txtTiensauCK.Text = (this.TongtienBN - this.TongCKChitiet).ToString();
				this.txtTongtienCuoicung.Text = (this.TongtienBN - this.TongCKChitiet).ToString();
				this.txtTongtienchietkhau.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienChietkhau.Text) + (this.chkBoChitiet.Checked ? 0m : Utility.DecimaltoDbnull(this.txtCKChitiet.Text, 0m)));
				this.txtPtramCK.Focus();
				this.txtPtramCK.Select();
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x003D2248 File Offset: 0x003D0448
		private void setProperties()
		{
			try
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						EditBox editBox = new EditBox();
						editBox = (EditBox)control;
						editBox.Clear();
						editBox.ReadOnly = true;
						editBox.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x003D2310 File Offset: 0x003D0510
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x003D232C File Offset: 0x003D052C
		private void frm_ChietkhauTrenHoadon_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x003D2330 File Offset: 0x003D0530
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				if (this.isValidData())
				{
					this.TongCKHoadon = Utility.DecimaltoDbnull(this.txtTienChietkhau.Value, 0);
					this.TongtienCK = Utility.DecimaltoDbnull(this.txtTongtienchietkhau.Text, 0);
					this.ma_ldoCk = this.txtLydochietkhau.myCode;
					this.m_blnCancel = false;
					base.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.EnableButton(this.cmdSave, true);
				Utility.ShowMsg("Lỗi khi nhấn nút Ghi:\n" + ex.Message);
				throw;
			}
			finally
			{
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x003D2414 File Offset: 0x003D0614
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (Utility.DecimaltoDbnull(this.txtPtramCK.Value, 0m) < 0m || Utility.DecimaltoDbnull(this.txtPtramCK.Value, 0m) > 100m)
			{
				Utility.SetMsg(this.lblMsg, "% chiết khấu chỉ được cho phép trong khoảng từ 0-100. Mời bạn nhập lại", true);
				this.txtPtramCK.Focus();
				this.txtPtramCK.Select();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtTienChietkhau.Value, 0m) > Utility.DecimaltoDbnull(this.txtTongtienBN.Text, 0m))
			{
				Utility.SetMsg(this.lblMsg, "Tổng tiền chiết khấu không được phép vượt quá tổng tiền bệnh nhân phải trả. Mời bạn nhập lại", true);
				this.txtTienChietkhau.Focus();
				this.txtTienChietkhau.Select();
				result = false;
			}
			else if (this.txtLydochietkhau.myCode == "-1" || Utility.DoTrim(this.txtLydochietkhau.myCode) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập lý do chiết khấu", true);
				this.txtLydochietkhau.Focus();
				this.txtLydochietkhau.SelectAll();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x040032CA RID: 13002
		public decimal TongCKChitiet = 0m;

		// Token: 0x040032CB RID: 13003
		public decimal TongtienBN = 0m;

		// Token: 0x040032CC RID: 13004
		public decimal TongCKHoadon = 0m;

		// Token: 0x040032CD RID: 13005
		public decimal TongtienCK = 0m;

		// Token: 0x040032CE RID: 13006
		public string ma_ldoCk = "";

		// Token: 0x040032CF RID: 13007
		public bool m_blnCancel = true;
	}
}
