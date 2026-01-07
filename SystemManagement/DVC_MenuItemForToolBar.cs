using System;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000F RID: 15
	public class DVC_MenuItemForToolBar
	{
		// Token: 0x0600007A RID: 122 RVA: 0x0000864C File Offset: 0x00006A4C
		[DebuggerNonUserCode]
		public DVC_MenuItemForToolBar()
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00008658 File Offset: 0x00006A58
		public IconMenuItem GetMenuItem(string pv_sRoleName, int pv_iRole, string pv_sDLLName, string pv_sFormName, string pv_sAssemblyName, string pv_sParameterList, string pv_sIconPath, int pv_intShorCutKey)
		{
			IconMenuItem fv_oMenuItem = new IconMenuItem(pv_sRoleName, pv_sIconPath, (Shortcut)pv_intShorCutKey);
			IconMenuItem iconMenuItem = fv_oMenuItem;
			iconMenuItem.mv_sParameterList = pv_sParameterList;
			iconMenuItem.mv_sRoleName = pv_sRoleName;
			iconMenuItem.mv_iID = pv_iRole;
			iconMenuItem.mv_sAssemblyName = pv_sAssemblyName;
			iconMenuItem.mv_sDLLName = pv_sDLLName;
			iconMenuItem.mv_sFormName = pv_sFormName;
			fv_oMenuItem.Click += this._Click;
			return fv_oMenuItem;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000086BC File Offset: 0x00006ABC
		private void _Click(object sender, EventArgs e)
		{
			try
			{
				this.ms_InvokeForm(((IconMenuItem)sender).mv_sAssemblyName, ((IconMenuItem)sender).mv_sDLLName, ((IconMenuItem)sender).mv_sFormName, ((IconMenuItem)sender).mv_sParameterList, ((IconMenuItem)sender).mv_sRoleName);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008730 File Offset: 0x00006B30
		public void ms_InvokeForm(string pv_sAssemblyName, string pv_sDLLName, string pv_sFormName, string pv_sParameterList, string pv_sText)
		{
			try
			{
				string s = "Bạn đang thực hiện chức năng: " + pv_sText + "\r\n";
				bool flag = pv_sFormName.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Chưa gán chức năng cho nút này", "Chức năng", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					s += "Các thông số cụ thể như sau: \r\n";
					s = s + "1.Tên DLL: " + pv_sDLLName + "\r\n";
					s = s + "2.Tên Form: " + pv_sFormName + "\r\n";
					s = Conversions.ToString(Operators.ConcatenateObject(s, Operators.ConcatenateObject("3.Danh sách tham số đầu vào của Form: ", Interaction.IIf(pv_sParameterList.Trim().Equals(string.Empty), "Không có", pv_sParameterList))));
					MessageBox.Show(s, "Chức năng", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				string s;
				MessageBox.Show(s, "Chức năng", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}
}
