using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x0200002D RID: 45
	internal partial class BrowseReportSourceDialog : DesignTimeForm
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x0000DEE0 File Offset: 0x0000CEE0
		public BrowseReportSourceDialog(ReportViewerDesigner designer, object reportsource)
		{
			this.m_designer = designer;
			this.Site = designer.Component.Site;
			this.m_reportsource = reportsource;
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000DF80 File Offset: 0x0000CF80
		private bool CanCreateStronglyTypedReports
		{
			get
			{
				EnumProjLang currentProjLang = DesignerUtils.GetCurrentProjLang(this.m_designer.Component.Site);
				return DesignerUtils.CanCreateStronglyTypedReports(currentProjLang);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000DFAE File Offset: 0x0000CFAE
		protected void InitForm()
		{
			this.InitializeComponent();
			this.FillReportFileList();
			this.cmbReportList.Focus();
			this.updateUI();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000E4AC File Offset: 0x0000D4AC
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000E4C4 File Offset: 0x0000D4C4
		internal object ReportSource
		{
			get
			{
				return this.m_reportsource;
			}
			set
			{
				this.m_reportsource = value;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000E4D0 File Offset: 0x0000D4D0
		private bool IsReportFilePath(string filename)
		{
			return (filename.StartsWith("\\\\") || filename.IndexOf(":") != -1) && filename.EndsWith(BrowseReportSourceDialog.REPORT_EXT);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000E50C File Offset: 0x0000D50C
		private void handleReportFilePath(string reportName)
		{
			if (this.chkBoxAddToProject.Checked)
			{
				if (this.m_designer != null)
				{
					this.ReportSource = this.m_designer.AddReportToProject(reportName);
				}
			}
			else if (this.chkBoxReportDocument.Checked)
			{
				if (this.m_designer != null)
				{
					this.ReportSource = this.m_designer.AddReportDocument(reportName);
				}
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000E584 File Offset: 0x0000D584
		private void btnOK_Click(object sender, EventArgs e)
		{
			if (this.cmbReportList.SelectedItem == null)
			{
				string text = this.cmbReportList.Text;
				this.ReportSource = text;
				if (this.IsReportFilePath(text))
				{
					this.handleReportFilePath(text);
				}
			}
			else
			{
				this.ReportSource = this.cmbReportList.SelectedItem;
				if (this.cmbReportList.SelectedItem is string)
				{
					string text = this.cmbReportList.SelectedItem as string;
					if (this.IsReportFilePath(text))
					{
						this.handleReportFilePath(text);
					}
					else if (text.EndsWith(BrowseReportSourceDialog.REPORT_EXT))
					{
						if (this.m_designer != null)
						{
							this.ReportSource = this.m_designer.AddStronglyTypedReportDocument(text);
						}
					}
				}
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000E668 File Offset: 0x0000D668
		private void cmbReportList_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.cmbReportList.Text.CompareTo(BrowseReportSourceDialog.BROWSE_REPORT) == 0)
			{
				string text = this.BrowseReport();
				if (text.Length != 0)
				{
					this.cmbReportList.Items.Insert(0, text);
					this.cmbReportList.SelectedIndex = 0;
				}
				else
				{
					this.cmbReportList.SelectedIndex = -1;
				}
				this.cmbReportList.Focus();
			}
			this.updateUI();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000E6F1 File Offset: 0x0000D6F1
		private void cmbReportList_TextChanged(object sender, EventArgs e)
		{
			this.updateUI();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000E6FC File Offset: 0x0000D6FC
		private void chkBoxAddToProject_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkBoxAddToProject.Checked)
			{
				this.chkBoxReportDocument.Checked = true;
				this.chkBoxReportDocument.Enabled = false;
			}
			else
			{
				this.chkBoxReportDocument.Enabled = true;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000E74C File Offset: 0x0000D74C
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

		// Token: 0x060001D2 RID: 466 RVA: 0x0000E7BC File Offset: 0x0000D7BC
		protected void FillReportFileList()
		{
			this.cmbReportList.Items.Clear();
			bool flag = false;
			if (this.CanCreateStronglyTypedReports)
			{
				foreach (object obj in this.m_designer.GetReportsInProject())
				{
					if (this.ReportSource != null && this.ReportSource == obj)
					{
						flag = true;
					}
					this.cmbReportList.Items.Add(obj);
				}
			}
			this.cmbReportList.Items.Add(BrowseReportSourceDialog.BROWSE_REPORT);
			if (this.ReportSource != null && !flag)
			{
				this.cmbReportList.Items.Add(this.ReportSource);
			}
			this.cmbReportList.SelectedItem = this.ReportSource;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000E8C0 File Offset: 0x0000D8C0
		private void updateUI()
		{
			string text = this.cmbReportList.Text;
			if (!string.IsNullOrEmpty(text))
			{
				this.btnOK.Enabled = (text.Length > 0);
				if (this.IsReportFilePath(text) && this.CanCreateStronglyTypedReports)
				{
					this.chkBoxAddToProject.Enabled = true;
					this.chkBoxReportDocument.Enabled = true;
				}
				else if (text.EndsWith(BrowseReportSourceDialog.REPORT_EXT))
				{
					this.chkBoxAddToProject.Enabled = false;
					this.chkBoxReportDocument.Enabled = false;
					this.chkBoxAddToProject.Checked = false;
					this.chkBoxReportDocument.Checked = true;
				}
				else
				{
					this.chkBoxAddToProject.Enabled = false;
					this.chkBoxReportDocument.Enabled = false;
					this.chkBoxAddToProject.Checked = false;
					this.chkBoxReportDocument.Checked = false;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000E9BC File Offset: 0x0000D9BC
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.winform.10.2.browsereportdialogbox";
			}
		}

		// Token: 0x0400018F RID: 399
		private static string BROWSE_REPORT = VSShellSys.GetString("IDS_BROWSE_REPORT");

		// Token: 0x04000190 RID: 400
		private static string REPORT_EXT = ".rpt";

		// Token: 0x04000192 RID: 402
		private object m_reportsource = null;
	}
}
