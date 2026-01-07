using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace SView
{
	// Token: 0x0200003B RID: 59
	public class mdlStatic
	{
		// Token: 0x0600014A RID: 330 RVA: 0x0000AD68 File Offset: 0x00008F68
		public static string sDBnull(object pv_obj)
		{
			string result;
			if (pv_obj == null || Convert.IsDBNull(pv_obj))
			{
				result = "";
			}
			else
			{
				result = pv_obj.ToString().Trim();
			}
			return result;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000ADA4 File Offset: 0x00008FA4
		public static void AttatchVirtualKeyboard(Control Parentctrl)
		{
			try
			{
				foreach (object obj in Parentctrl.Controls)
				{
					Control control = (Control)obj;
					control.GotFocus += mdlStatic._ctrl_GotFocus;
					mdlStatic.AttatchVirtualKeyboard(control);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000AE34 File Offset: 0x00009034
		private static void _ctrl_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{tab}");
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000AE78 File Offset: 0x00009078
		private static void _ctrl_GotFocus(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000AEA0 File Offset: 0x000090A0
		public static void HandleGotFocusEventForTextBoxFromThis(Form frm)
		{
			foreach (object obj in frm.Controls)
			{
				Control control = (Control)obj;
				if (control.GetType().Equals(typeof(TextBox)))
				{
					TextBox textBox = control as TextBox;
					textBox.GotFocus += mdlStatic.objTxt_GotFocus;
				}
				else
				{
					mdlStatic.DelegateEventForTextBoxControls(control);
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000AF44 File Offset: 0x00009144
		private static void DelegateEventForTextBoxControls(Control _container)
		{
			foreach (object obj in _container.Controls)
			{
				Control control = (Control)obj;
				if (control.GetType().Equals(typeof(TextBox)))
				{
					TextBox textBox = control as TextBox;
					textBox.GotFocus += mdlStatic.objTxt_GotFocus;
				}
				else
				{
					mdlStatic.DelegateEventForTextBoxControls(control);
				}
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000AFE8 File Offset: 0x000091E8
		private static void objTxt_GotFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000AFEC File Offset: 0x000091EC
		public static string sDBnull(object pv_obj, string reval)
		{
			string result;
			if (pv_obj == null || Convert.IsDBNull(pv_obj))
			{
				result = reval;
			}
			else
			{
				result = pv_obj.ToString().Trim();
			}
			return result;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000B024 File Offset: 0x00009224
		public static int intDBnull(object pv_obj)
		{
			int result;
			if (pv_obj == null || Convert.IsDBNull(pv_obj))
			{
				result = -1;
			}
			else
			{
				result = (int)pv_obj;
			}
			return result;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000B058 File Offset: 0x00009258
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000B0C4 File Offset: 0x000092C4
		public static string GetYYMMDD(string tDate)
		{
			string[] array = tDate.Split(new char[]
			{
				'/'
			});
			return Strings.Right(array[2], 2) + array[1] + array[0];
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000B100 File Offset: 0x00009300
		public static bool _IsNumeric(object obj)
		{
			return Information.IsNumeric(obj);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000B118 File Offset: 0x00009318
		public static int intDBnull(object pv_obj, int reval)
		{
			int result;
			if (pv_obj == null)
			{
				result = reval;
			}
			else
			{
				result = (int)pv_obj;
			}
			return result;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000B144 File Offset: 0x00009344
		public static void SetMsg(Label lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000B180 File Offset: 0x00009380
		public static void SetMessage(Label lblMsg, string Message, bool isErr)
		{
			lblMsg.Text = Message;
			lblMsg.Visible = isErr;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000B194 File Offset: 0x00009394
		public static void SetMsg(ToolStripStatusLabel lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public static void SetMessage(ToolStripStatusLabel lblMsg, string Message, bool isErr)
		{
			lblMsg.Text = Message;
			lblMsg.Visible = isErr;
		}

		// Token: 0x04000161 RID: 353
		public static bool isDisplayImg = false;

		// Token: 0x04000162 RID: 354
		public static string sServer = "10.0.0.1";

		// Token: 0x04000163 RID: 355
		public static string sUser = "evnit\tuantt";

		// Token: 0x04000164 RID: 356
		public static string sPass = "chienbinh";

		// Token: 0x04000165 RID: 357
		public static string sPathNhan = "Traodoi";

		// Token: 0x04000166 RID: 358
		public static int iPort = 2122;

		// Token: 0x04000167 RID: 359
		public static SqlConnection gConn;

		// Token: 0x04000168 RID: 360
		public static string gv_sComName = Environment.MachineName;

		// Token: 0x04000169 RID: 361
		public static string gv_sDBName = "Assembly";

		// Token: 0x0400016A RID: 362
		public static string gv_sUID = "";

		// Token: 0x0400016B RID: 363
		public static string gv_sStaffName = "";

		// Token: 0x0400016C RID: 364
		public static int gv_StaffID = -1;

		// Token: 0x0400016D RID: 365
		public static string gv_sPWD = "";

		// Token: 0x0400016E RID: 366
		public static string gv_sConnString = "";

		// Token: 0x0400016F RID: 367
		public static string ProductKey = "";

		// Token: 0x04000170 RID: 368
		public static string AppInfor = "";
	}
}
