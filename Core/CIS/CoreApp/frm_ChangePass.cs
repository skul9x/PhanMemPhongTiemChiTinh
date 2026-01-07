using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using VNS.Core.Classes;
using VNS.Libs;
using VNS.Properties;

namespace CIS.CoreApp
{
	// Token: 0x02000012 RID: 18
	public partial class frm_ChangePass : Form
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000A959 File Offset: 0x00008B59
		public frm_ChangePass()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.chkCloseAfterChange.Checked = PropertyLib._AppProperties.CloseAfterPWDChange;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000A98F File Offset: 0x00008B8F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000A99C File Offset: 0x00008B9C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.Invali())
			{
				if (LoginService.UpdatePass(this.txtNewPass.Text) > 0)
				{
					Utility.ShowMsg("Bạn đổi mật khẩu thành công. Nhấn Ok để kết thúc", "Thông báo", MessageBoxIcon.Asterisk);
					if (this.chkCloseAfterChange.Checked)
					{
						PropertyLib._AppProperties.PWD = this.txtNewPass.Text;
						base.Close();
					}
					else
					{
						PropertyLib._AppProperties.PWD = this.txtNewPass.Text;
						this.txtOldPass.Text = this.txtNewPass.Text;
						this.txtNewPass.Clear();
						this.txtReNewPass.Clear();
						this.txtNewPass.Focus();
					}
				}
				else
				{
					Utility.ShowMsg("Bạn đổi mật khẩu thành công", "Thông báo");
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000AA88 File Offset: 0x00008C88
		private bool Invali()
		{
			bool result;
			if (Utility.DoTrim(PropertyLib._AppProperties.PWD) != Utility.DoTrim(this.txtOldPass.Text))
			{
				Utility.ShowMsg("Mật khẩu hiện tại bạn nhập không đúng. Đề nghị kiểm tra lại", "Thông báo");
				this.txtOldPass.Focus();
				result = false;
			}
			else if (!this.txtNewPass.Text.Equals(this.txtReNewPass.Text))
			{
				Utility.ShowMsg("Mật khẩu mới không trùng với mật khẩu nhập lại! ", "Thông báo");
				this.txtNewPass.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000AB28 File Offset: 0x00008D28
		private void frm_ChangePass_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
		}
	}
}
