using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000036 RID: 54
	public partial class DBLoginDlg : CommonForm
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x00011D74 File Offset: 0x00010D74
		private DBLoginDlg()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00011DA4 File Offset: 0x00010DA4
		public DBLoginDlg(TableLogOnInfos logonInfos) : this()
		{
			this.m_savedLogonInfos = logonInfos;
			this.m_logonInfos = new LogOnDlgInfos();
			for (int i = 0; i < logonInfos.Count; i++)
			{
				TableLogOnInfo logonInfo = logonInfos[i];
				LogOnDlgInfo value = new LogOnDlgInfo(logonInfo);
				this.m_logonInfos.Add(value);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00011E00 File Offset: 0x00010E00
		public int DoModal(IWin32Window owner)
		{
			if (this.m_logonInfos != null && this.m_logonInfos.Count > 0)
			{
				this.UpdateControls();
				base.StartPosition = FormStartPosition.CenterParent;
				base.ShowDialog(owner);
			}
			return this.m_exitCode;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001255A File Offset: 0x0001155A
		private void OnFormLoad(object sender, EventArgs e)
		{
			base.ActiveControl = this.edtPwd;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0001256A File Offset: 0x0001156A
		private void lblServerName_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0001256D File Offset: 0x0001156D
		private void lblDataSrc_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00012570 File Offset: 0x00011570
		private void btnCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001257C File Offset: 0x0001157C
		private void btnBack_Click(object sender, EventArgs e)
		{
			if (!this.IsFirstItem(this.m_currentIndex))
			{
				this.UpdateData();
				this.m_currentIndex--;
				this.UpdateControls();
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000125BC File Offset: 0x000115BC
		private void btnNextorFinish_Click(object sender, EventArgs e)
		{
			this.UpdateData();
			if (!this.IsLastItem(this.m_currentIndex))
			{
				this.m_currentIndex++;
				this.UpdateControls();
			}
			else
			{
				if (this.UpdateUserData())
				{
					this.m_exitCode = 1;
				}
				base.Close();
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001261C File Offset: 0x0001161C
		private bool UpdateControls()
		{
			bool result;
			if (this.m_logonInfos == null)
			{
				result = false;
			}
			else
			{
				LogOnDlgInfo logOnDlgInfo = this.m_logonInfos[this.m_currentIndex];
				if (logOnDlgInfo.ReportName == null || logOnDlgInfo.ReportName == string.Empty)
				{
					this.lblReportNameLabel.Text = CRViewerSys.GetString("IDS_MAINREPORTLABEL");
				}
				else
				{
					this.lblReportNameLabel.Text = CRViewerSys.GetString("IDS_REPORTNAMELABEL");
				}
				this.lblReportName.Text = logOnDlgInfo.ReportName;
				this.lblTableName.Text = logOnDlgInfo.TableName;
				ConnectionInfo connectionInfo = logOnDlgInfo.ConnectionInfo;
				if (connectionInfo != null)
				{
					this.edtLoginID.Text = connectionInfo.UserID;
					this.lblLoginID.Text = CRViewerSys.GetString("IDS_LOGINID");
					this.edtPwd.Text = connectionInfo.Password;
					this.chkbUseIntegratedSecurity.Checked = connectionInfo.IntegratedSecurity;
					this.lblPwd.Text = CRViewerSys.GetString("IDS_PWD");
					this.txtDatabaseName.Text = connectionInfo.DatabaseName;
					this.txtServerName.Text = connectionInfo.ServerName;
				}
				if (this.IsLastItem(this.m_currentIndex))
				{
					this.btnNextorFinish.Text = CRViewerSys.GetString("IDS_FINISH");
				}
				else
				{
					this.btnNextorFinish.Text = CRViewerSys.GetString("IDS_NEXT");
				}
				if (this.IsFirstItem(this.m_currentIndex))
				{
					this.btnBack.Enabled = false;
				}
				else
				{
					this.btnBack.Enabled = true;
				}
				this.edtPwd.Focus();
				result = true;
			}
			return result;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000127F0 File Offset: 0x000117F0
		private bool UpdateData()
		{
			LogOnDlgInfo logOnDlgInfo = this.m_logonInfos[this.m_currentIndex];
			ConnectionInfo connectionInfo = logOnDlgInfo.ConnectionInfo;
			if (connectionInfo != null)
			{
				connectionInfo.UserID = this.edtLoginID.Text;
				connectionInfo.DatabaseName = this.txtDatabaseName.Text;
				connectionInfo.ServerName = this.txtServerName.Text;
				connectionInfo.Password = this.edtPwd.Text;
				connectionInfo.IntegratedSecurity = this.chkbUseIntegratedSecurity.Checked;
			}
			logOnDlgInfo.ReportName = this.lblReportName.Text;
			logOnDlgInfo.TableName = this.lblTableName.Text;
			return true;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000128A4 File Offset: 0x000118A4
		private bool UpdateUserData()
		{
			bool result;
			if (this.m_savedLogonInfos == null)
			{
				result = false;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < this.m_savedLogonInfos.Count; i++)
				{
					TableLogOnInfo tableLogOnInfo = this.m_savedLogonInfos[i];
					ConnectionInfo connectionInfo = tableLogOnInfo.ConnectionInfo;
					LogOnDlgInfo logOnDlgInfo = this.m_logonInfos[num];
					ConnectionInfo connectionInfo2 = logOnDlgInfo.ConnectionInfo;
					tableLogOnInfo.TableName = logOnDlgInfo.TableName;
					tableLogOnInfo.ReportName = logOnDlgInfo.ReportName;
					if (connectionInfo2 != null && connectionInfo != null)
					{
						connectionInfo.ServerName = connectionInfo2.ServerName;
						connectionInfo.DatabaseName = connectionInfo2.DatabaseName;
						connectionInfo.UserID = connectionInfo2.UserID;
						connectionInfo.Password = connectionInfo2.Password;
						connectionInfo.IntegratedSecurity = this.chkbUseIntegratedSecurity.Checked;
					}
					num++;
					if (num >= this.m_logonInfos.Count)
					{
						break;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000129B8 File Offset: 0x000119B8
		private bool IsLastItem(int index)
		{
			return index >= this.m_logonInfos.Count - 1;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000129E0 File Offset: 0x000119E0
		private bool IsFirstItem(int index)
		{
			return index == 0;
		}

		// Token: 0x040001DA RID: 474
		public const int IDCANCEL = -1;

		// Token: 0x040001DB RID: 475
		public const int IDOK = 1;

		// Token: 0x040001ED RID: 493
		private int m_exitCode = -1;

		// Token: 0x040001EE RID: 494
		private LogOnDlgInfos m_logonInfos = null;

		// Token: 0x040001EF RID: 495
		private int m_currentIndex = 0;

		// Token: 0x040001F0 RID: 496
		private TableLogOnInfos m_savedLogonInfos = null;
	}
}
