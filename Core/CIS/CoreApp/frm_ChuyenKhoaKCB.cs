using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.Core.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;

namespace CIS.CoreApp
{
	// Token: 0x02000008 RID: 8
	public partial class frm_ChuyenKhoaKCB : Form
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000026 RID: 38 RVA: 0x00002F08 File Offset: 0x00001108
		// (remove) Token: 0x06000027 RID: 39 RVA: 0x00002F44 File Offset: 0x00001144
		public event frm_ChuyenKhoaKCB.OnChangedDepartment _OnChangedDepartment;

		// Token: 0x06000028 RID: 40 RVA: 0x00002F80 File Offset: 0x00001180
		public frm_ChuyenKhoaKCB()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002FDC File Offset: 0x000011DC
		private void frm_ChuyenKhoaKCB_Load(object sender, EventArgs e)
		{
			try
			{
				bool obj = new LoginService().isAdmin(Utility.sDbnull(globalVariables.UserName));
				DataBinding.BindDataCombox(this.cboKhoaKCB, THU_VIEN_CHUNG.LaydanhsachKhoaKhidangnhap(globalVariables.UserName, Utility.Bool2byte(obj)), DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa làm việc---", false);
				this.cboKhoaKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaKCB, PropertyLib._AppProperties.Makhoathien);
			}
			catch (Exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003078 File Offset: 0x00001278
		private void txtUserName_LostFocus(object sender, EventArgs eventArgs)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000307C File Offset: 0x0000127C
		private void frm_ChuyenKhoaKCB_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600002C RID: 44 RVA: 0x000030C0 File Offset: 0x000012C0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			try
			{
				base.Close();
			}
			catch
			{
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000030F0 File Offset: 0x000012F0
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cboKhoaKCB.SelectedValue.ToString() == "-1")
				{
					UIAction.SetTextStatus(this.lblMsg, "Bạn cần chọn khoa làm việc", true);
					this.cboKhoaKCB.Focus();
				}
				else if (this.cboKhoaKCB.SelectedValue.ToString().ToUpper() == globalVariablesPrivate.objKhoaphong.MaKhoaphong.ToUpper())
				{
					UIAction.SetTextStatus(this.lblMsg, "Bạn cần chọn khoa làm việc khác khoa làm việc hiện tại (" + globalVariablesPrivate.objKhoaphong.TenKhoaphong + ")", true);
					this.cboKhoaKCB.Focus();
				}
				else if (Utility.AcceptQuestion(string.Format("Bạn đã chắc chắn muốn chuyển từ {0} sang {1} để làm việc hay không?\nChú ý: Sau khi chuyển hệ thống sẽ tắt toàn bộ các chức năng bạn đang bật và tự động bật lại ở chế độ mới mở(Do vậy tốt hơn hết bạn cần kết thúc các công việc đang làm dang dở ở khoa {2} trước khi chuyển khoa làm việc mới)", globalVariablesPrivate.objKhoaphong.TenKhoaphong, this.cboKhoaKCB.Text, globalVariablesPrivate.objKhoaphong.TenKhoaphong), "Xác nhận chuyển khoa", true))
				{
					Application.DoEvents();
					Utility.WaitNow(this);
					this.cmdLogin.Enabled = false;
					if (!this.IsValid())
					{
						this.cmdLogin.Enabled = true;
						Utility.DefaultNow(this);
					}
					else
					{
						PropertyLib._AppProperties.Makhoathien = Utility.sDbnull(this.cboKhoaKCB.SelectedValue, "KKB");
						globalVariables.MA_KHOA_THIEN = PropertyLib._AppProperties.Makhoathien;
						PropertyLib.SaveProperty(PropertyLib._AppProperties);
						this.b_Cancel = false;
						base.Close();
						this._OnChangedDepartment();
						Utility.DefaultNow(this);
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.cmdLogin.Enabled = true;
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000032D8 File Offset: 0x000014D8
		private bool IsValid()
		{
			UIAction.SetTextStatus(this.lblMsg, "", false);
			this.LoadDataForm();
			return true;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003304 File Offset: 0x00001504
		private void LoadDataForm()
		{
			Application.DoEvents();
			this.LoadList();
			Application.DoEvents();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000331C File Offset: 0x0000151C
		private void Try2SaveXML()
		{
			try
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\Config.xml");
				dataSet.Tables[0].Rows[0]["INTERFACEDISPLAY"] = globalVariables.sMenuStyle;
				dataSet.WriteXml(Application.StartupPath + "\\Config.xml", XmlWriteMode.IgnoreSchema);
			}
			catch
			{
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000033A0 File Offset: 0x000015A0
		public void LoadList()
		{
			try
			{
				globalVariables.idKhoatheoMay = (short)THU_VIEN_CHUNG.LayIdPhongbanTheoMay(globalVariables.MA_KHOA_THIEN);
				globalVariablesPrivate.objKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((int)globalVariables.idKhoatheoMay);
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000033FC File Offset: 0x000015FC
		private void chkRemember_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003400 File Offset: 0x00001600
		private void txtPassWord_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdLogin_Click(this.cmdLogin, new EventArgs());
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003434 File Offset: 0x00001634
		private void lnkHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string appName = "http://www.facebook.com/HIS.QLBV";
			Utility.OpenProcess(appName);
		}

		// Token: 0x04000009 RID: 9
		private BackgroundWorker bw = new BackgroundWorker();

		// Token: 0x0400000A RID: 10
		private bool b_HasSuccess = false;

		// Token: 0x0400000B RID: 11
		public bool blnRelogin = false;

		// Token: 0x0400000C RID: 12
		private bool isProcessRunning1 = false;

		// Token: 0x0400000D RID: 13
		private bool isProcessRunning = false;

		// Token: 0x0400000E RID: 14
		public bool b_Cancel = true;

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000038 RID: 56
		public delegate void OnChangedDepartment();
	}
}
