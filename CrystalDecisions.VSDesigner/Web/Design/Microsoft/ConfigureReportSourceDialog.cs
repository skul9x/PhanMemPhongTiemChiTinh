using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.IO;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner;
using CrystalDecisions.VSDesigner.Util;
using CrystalDecisions.VSDesigner.Windows.Forms;
using EnvDTE;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000026 RID: 38
	internal partial class ConfigureReportSourceDialog : DesignTimeForm
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000B630 File Offset: 0x0000A630
		public ConfigureReportSourceDialog(ReportSourceDesigner designer)
		{
			this.m_designer = designer;
			this.Site = designer.Component.Site;
			this.InitForm();
			IUIService iuiservice = (IUIService)this.Site.GetService(typeof(IUIService));
			if (iuiservice != null)
			{
				Font font = iuiservice.Styles["DialogFont"] as Font;
				if (font != null)
				{
					this.Font = font;
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B6CF File Offset: 0x0000A6CF
		public ConfigureReportSourceDialog()
		{
			this.InitForm();
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000B700 File Offset: 0x0000A700
		protected CrystalReportSource ReportSource
		{
			get
			{
				return (this.m_designer != null) ? this.m_designer.ReportSource : null;
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000B728 File Offset: 0x0000A728
		protected void InitForm()
		{
			this.InitializeComponent();
			this.FillReportFileList();
			this.m_ReportFileList.Focus();
			this.m_OKButton.Enabled = (this.m_ReportFileList.Text.Length > 0);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000BA80 File Offset: 0x0000AA80
		private void m_OKButton_Click(object sender, EventArgs e)
		{
			string strB = string.Empty;
			if (this.m_designer != null && this.m_designer.Report != null)
			{
				strB = this.m_designer.Report.FileName;
			}
			this.ClickedFinishButton = true;
			if (FileNameValidator.Validate(this.m_ReportFileList.Text, true, false))
			{
				if (this.m_ReportFileList.Text.Length != 0 && this.m_ReportFileList.Text.CompareTo(ConfigureReportSourceDialog.BROWSE_REPORT) != 0 && this.m_ReportFileList.Text.CompareTo(strB) != 0)
				{
					this.m_designer.Report.FileName = this.m_ReportFileList.Text;
				}
			}
			base.Close();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000BB4D File Offset: 0x0000AB4D
		private void m_CancelButton_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000BB58 File Offset: 0x0000AB58
		private void m_ReportFileList_SelectedValueChanged(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (this.m_ReportFileList.Text.CompareTo(ConfigureReportSourceDialog.BROWSE_REPORT) == 0)
			{
				text = this.BrowseReport();
				if (string.IsNullOrEmpty(text))
				{
					this.m_ReportFileList.SelectedText = string.Empty;
				}
			}
			else if (this.m_ReportFileList.Text.CompareTo(ConfigureReportSourceDialog.NEW_REPORT) == 0)
			{
				text = this.CreateReport();
				if (string.IsNullOrEmpty(text))
				{
					this.m_ReportFileList.SelectedText = string.Empty;
				}
				else
				{
					this.m_NewReportName = text;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.m_ReportFileList.Items.Insert(0, text);
				this.m_ReportFileList.SelectedIndex = 0;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000BC30 File Offset: 0x0000AC30
		private string BrowseReport()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.CheckFileExists = false;
			openFileDialog.Title = VSShellSys.GetString("IDS_OPEN_REPORT_DIALOG_TITLE");
			openFileDialog.Filter = VSShellSys.GetString("IDS_OPEN_REPORT_DIALOG_FILTER");
			openFileDialog.Site = this.Site;
			string result;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				result = openFileDialog.FileName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000BCA0 File Offset: 0x0000ACA0
		public string FileName
		{
			get
			{
				return this.m_ReportFileList.Text;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000BCC0 File Offset: 0x0000ACC0
		protected void FillReportFileList()
		{
			this.m_ReportFileList.Items.Clear();
			if (this.Site != null)
			{
				ProjectItem projectItem = this.Site.GetService(typeof(ProjectItem)) as ProjectItem;
				Project containingProject = projectItem.ContainingProject;
				ArrayList reportFilesInProject = DesignerUtils.GetReportFilesInProject(containingProject);
				if (reportFilesInProject != null && reportFilesInProject.Count > 0)
				{
					foreach (object item in reportFilesInProject)
					{
						this.m_ReportFileList.Items.Add(item);
					}
				}
			}
			if (this.m_designer != null && this.m_designer.Report != null)
			{
				if (!string.IsNullOrEmpty(this.m_designer.Report.FileName))
				{
					int num = this.m_ReportFileList.FindStringExact(this.m_designer.Report.FileName);
					if (num >= 0)
					{
						this.m_ReportFileList.SelectedIndex = num;
					}
					else
					{
						this.m_ReportFileList.Items.Insert(0, this.m_designer.Report.FileName);
						this.m_ReportFileList.SelectedIndex = 0;
					}
				}
			}
			this.m_ReportFileList.Items.Add(ConfigureReportSourceDialog.NEW_REPORT);
			this.m_ReportFileList.Items.Add(ConfigureReportSourceDialog.BROWSE_REPORT);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000BE70 File Offset: 0x0000AE70
		private void m_ReportFileList_TextChanged(object sender, EventArgs e)
		{
			this.m_OKButton.Enabled = (this.m_ReportFileList.Text.Length > 0);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000BE94 File Offset: 0x0000AE94
		protected virtual string CreateReport()
		{
			IDesignerHost designerHost = null;
			if (this.m_designer != null && this.m_designer.Component != null && this.m_designer.Component.Site != null)
			{
				designerHost = (IDesignerHost)this.m_designer.Component.Site.GetService(typeof(IDesignerHost));
			}
			if (designerHost != null)
			{
				Project project = null;
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					project = projectItem.ContainingProject;
				}
				IUIService uiService = (IUIService)this.Site.GetService(typeof(IUIService));
				NewReportNameDialog newReportNameDialog = new NewReportNameDialog(DesignerUtils.GetUniqueReportName(project, this.ProjectPath), uiService);
				newReportNameDialog.Site = this.Site;
				DialogResult dialogResult = newReportNameDialog.ShowDialog();
				if (dialogResult == DialogResult.OK)
				{
					string text = newReportNameDialog.ReportName;
					while (!string.IsNullOrEmpty(text) && File.Exists(Path.Combine(this.ProjectPath, text)))
					{
						MessageBox.Show(string.Format(VSShellSys.GetString("IDS_FILE_EXISTS_DIALOG_MESSAGE"), text), VSShellSys.GetString("IDS_DESTINATION_FILE_EXISTS"));
						dialogResult = newReportNameDialog.ShowDialog();
						if (dialogResult == DialogResult.OK)
						{
							text = newReportNameDialog.ReportName;
						}
						else
						{
							text = string.Empty;
						}
					}
					return text;
				}
			}
			return string.Empty;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000C014 File Offset: 0x0000B014
		private string ProjectPath
		{
			get
			{
				IWebApplication webApplication = (IWebApplication)this.GetService(typeof(IWebApplication));
				string result;
				if (webApplication != null)
				{
					result = webApplication.RootProjectItem.PhysicalPath;
				}
				else
				{
					ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
					if (projectItem != null)
					{
						string text = projectItem.get_FileNames(1);
						int length = text.LastIndexOf('\\');
						result = text.Substring(0, length);
					}
					else
					{
						result = string.Empty;
					}
				}
				return result;
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000C0A0 File Offset: 0x0000B0A0
		private void ClosingDialog(object sender, CancelEventArgs e)
		{
			if (!FileNameValidator.Validate(this.FileName, true, this.ClickedFinishButton))
			{
				if (this.ClickedFinishButton)
				{
					e.Cancel = true;
				}
				else
				{
					this.m_ReportFileList.Text = string.Empty;
				}
			}
			this.ClickedFinishButton = false;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000C0F8 File Offset: 0x0000B0F8
		internal string NewReportName
		{
			get
			{
				return this.m_NewReportName;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000C110 File Offset: 0x0000B110
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.webform.10.2.configurecrystalreportsourcedialogbox";
			}
		}

		// Token: 0x04000170 RID: 368
		private static readonly string BROWSE_REPORT = VSShellSys.GetString("IDS_BROWSE_REPORT");

		// Token: 0x04000171 RID: 369
		private static readonly string NEW_REPORT = VSShellSys.GetString("IDS_NEW_REPORT");

		// Token: 0x04000172 RID: 370
		private static string INVALID_REPORT_SOURCE_NAME = VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE");

		// Token: 0x04000173 RID: 371
		private static string INVALID_REPORT_SOURCE_DESCRIPTION = VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE_DESCRIPTION");

		// Token: 0x04000175 RID: 373
		private string m_NewReportName = null;

		// Token: 0x04000176 RID: 374
		private bool ClickedFinishButton = false;
	}
}
