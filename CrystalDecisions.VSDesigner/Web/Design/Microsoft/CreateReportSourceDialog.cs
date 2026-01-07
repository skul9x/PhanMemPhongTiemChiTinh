using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.IO;
using System.Web.UI;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner;
using CrystalDecisions.VSDesigner.Util;
using CrystalDecisions.VSDesigner.Windows.Forms;
using EnvDTE;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x0200002E RID: 46
	internal partial class CreateReportSourceDialog : DesignTimeForm
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x0000E9F0 File Offset: 0x0000D9F0
		public CreateReportSourceDialog(ReportSourceBoundDesigner designer)
		{
			this.m_designer = designer;
			this.Site = designer.Component.Site;
			this.InitializeComponent();
			this.Text = CreateReportSourceDialog.DIALOG_TITLE;
			this.FillReportFileNameList();
			IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
			if (iuiservice != null)
			{
				Font font = iuiservice.Styles["DialogFont"] as Font;
				if (font != null)
				{
					this.Font = font;
					this.labelHeader.Font = new Font(font.Name, font.SizeInPoints * 1.2f, FontStyle.Bold);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000F1C0 File Offset: 0x0000E1C0
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000F1DD File Offset: 0x0000E1DD
		public virtual string ReportSourceID
		{
			get
			{
				return this.textBoxReportDataSourceName.Text;
			}
			set
			{
				this.textBoxReportDataSourceName.Text = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000F1F0 File Offset: 0x0000E1F0
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000F20D File Offset: 0x0000E20D
		public virtual string ReportPath
		{
			get
			{
				return this.comboBoxReportFileName.Text;
			}
			set
			{
				this.comboBoxReportFileName.Text = value;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000F220 File Offset: 0x0000E220
		private void comboBoxReportFileName_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBoxReportFileName.Text.CompareTo(CreateReportSourceDialog.NEW_REPORT) == 0)
			{
				string text = this.CreateReport();
				if (text.Length > 0)
				{
					this.comboBoxReportFileName.Items.Add(text);
					this.comboBoxReportFileName.SelectedIndex = this.comboBoxReportFileName.Items.Count - 1;
				}
				else
				{
					this.comboBoxReportFileName.SelectedText = string.Empty;
				}
			}
			else if (this.comboBoxReportFileName.Text.CompareTo(CreateReportSourceDialog.BROWSE_REPORT) == 0)
			{
				string text = this.BrowseReport();
				if (text.Length > 0)
				{
					this.comboBoxReportFileName.Items.Add(text);
					this.comboBoxReportFileName.SelectedIndex = this.comboBoxReportFileName.Items.Count - 1;
				}
				else
				{
					this.comboBoxReportFileName.SelectedText = string.Empty;
				}
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000F330 File Offset: 0x0000E330
		protected virtual string CreateReport()
		{
			IDesignerHost designerHost = null;
			if (this.Site != null)
			{
				designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			}
			string result;
			if (designerHost != null)
			{
				string text = null;
				Project project = null;
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					project = projectItem.ContainingProject;
				}
				IUIService uiService = (IUIService)this.GetService(typeof(IUIService));
				NewReportNameDialog newReportNameDialog = new NewReportNameDialog(DesignerUtils.GetUniqueReportName(project, this.ProjectPath), uiService);
				newReportNameDialog.Site = this.Site;
				bool flag = false;
				while (!flag)
				{
					DialogResult dialogResult = newReportNameDialog.ShowDialog();
					if (dialogResult != DialogResult.OK || string.IsNullOrEmpty(newReportNameDialog.ReportName))
					{
						text = string.Empty;
						break;
					}
					text = newReportNameDialog.ReportName;
					if (File.Exists(Path.Combine(this.ProjectPath, text)))
					{
						flag = false;
						MessageBox.Show(string.Format(VSShellSys.GetString("IDS_FILE_EXISTS_DIALOG_MESSAGE"), text), VSShellSys.GetString("IDS_DESTINATION_FILE_EXISTS"));
					}
					else
					{
						flag = FileNameValidator.Validate(text, false, true);
						if (flag)
						{
							this.m_NewReportName = text;
						}
					}
				}
				result = text;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000F49F File Offset: 0x0000E49F
		private void buttonFinish_Click(object sender, EventArgs e)
		{
			this.ClickedFinishButton = true;
			this.textBoxReportDataSourceName.Focus();
			this.textBoxReportDataSourceName.SelectAll();
			base.Close();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000F4C8 File Offset: 0x0000E4C8
		private bool EnableFinishButton()
		{
			return true;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000F4DC File Offset: 0x0000E4DC
		private string BrowseReport()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.CheckFileExists = false;
			openFileDialog.Title = VSShellSys.GetString("IDS_OPEN_REPORT_DIALOG_TITLE");
			openFileDialog.Filter = VSShellSys.GetString("IDS_OPEN_REPORT_DIALOG_FILTER");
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

		// Token: 0x060001E2 RID: 482 RVA: 0x0000F53C File Offset: 0x0000E53C
		private string CreateNewReportDataSourceID()
		{
			string result;
			if (this.Site != null)
			{
				INameCreationService nameCreationService = (INameCreationService)this.GetService(typeof(INameCreationService));
				if (nameCreationService != null)
				{
					result = nameCreationService.CreateName(this.Site.Container, typeof(CrystalReportSource));
				}
				else
				{
					result = this.Site.Name + "_ReportSource";
				}
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000F5B8 File Offset: 0x0000E5B8
		private CrystalReportSource CreateNewReportDataSource(string newReportDataSourceID, string reportSource)
		{
			CrystalReportSource crystalReportSource = new CrystalReportSource();
			crystalReportSource.ReportDocument.FileName = reportSource;
			System.Web.UI.Control control = crystalReportSource;
			if (control != null)
			{
				control.ID = newReportDataSourceID;
				if (this.Site != null)
				{
					INameCreationService nameCreationService = (INameCreationService)this.GetService(typeof(INameCreationService));
					if (nameCreationService != null)
					{
						try
						{
							nameCreationService.ValidateName(newReportDataSourceID);
						}
						catch (Exception ex)
						{
							MessageBox.Show(ex.Message, CreateReportSourceDialog.DIALOG_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.textBoxReportDataSourceName.Focus();
							return null;
						}
						catch
						{
							MessageBox.Show("Non-CLS Exception", CreateReportSourceDialog.DIALOG_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.textBoxReportDataSourceName.Focus();
							return null;
						}
						IContainer container = this.Site.Container;
						if (container != null)
						{
							ComponentCollection componentCollection = container.Components;
							if (componentCollection != null)
							{
								if (componentCollection[newReportDataSourceID] != null)
								{
									MessageBox.Show(VSShellSys.GetString("IDS_DUPLICATE_ID"), CreateReportSourceDialog.DIALOG_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Hand);
									this.textBoxReportDataSourceName.Focus();
									return null;
								}
							}
						}
					}
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						IComponent rootComponent = designerHost.RootComponent;
						if (rootComponent != null)
						{
							WebFormsRootDesigner webFormsRootDesigner = designerHost.GetDesigner(rootComponent) as WebFormsRootDesigner;
							if (webFormsRootDesigner != null)
							{
								WebFormsReferenceManager referenceManager = webFormsRootDesigner.ReferenceManager;
								if (referenceManager != null)
								{
									referenceManager.RegisterTagPrefix(typeof(CrystalReportSource));
								}
								string text = webFormsRootDesigner.AddControlToDocument(control, null, ControlLocation.First);
								if (text == null)
								{
								}
							}
						}
					}
				}
			}
			return crystalReportSource;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000F7B8 File Offset: 0x0000E7B8
		private void FillReportFileNameList()
		{
			this.comboBoxReportFileName.Items.Clear();
			if (this.Site != null)
			{
				ProjectItem projectItem = this.GetService(typeof(ProjectItem)) as ProjectItem;
				Project containingProject = projectItem.ContainingProject;
				ArrayList reportFilesInProject = DesignerUtils.GetReportFilesInProject(containingProject);
				if (reportFilesInProject != null && reportFilesInProject.Count > 0)
				{
					foreach (object item in reportFilesInProject)
					{
						this.comboBoxReportFileName.Items.Add(item);
					}
				}
			}
			this.comboBoxReportFileName.Items.Add(CreateReportSourceDialog.NEW_REPORT);
			this.comboBoxReportFileName.Items.Add(CreateReportSourceDialog.BROWSE_REPORT);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000F8B8 File Offset: 0x0000E8B8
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

		// Token: 0x060001E6 RID: 486 RVA: 0x0000F944 File Offset: 0x0000E944
		private void ClosingDialog(object sender, CancelEventArgs e)
		{
			if (!FileNameValidator.Validate(this.ReportPath, true, this.ClickedFinishButton))
			{
				if (this.ClickedFinishButton)
				{
					e.Cancel = true;
				}
				else
				{
					this.ReportPath = string.Empty;
				}
			}
			this.ClickedFinishButton = false;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000F994 File Offset: 0x0000E994
		internal string NewReportName
		{
			get
			{
				return this.m_NewReportName;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000F9AC File Offset: 0x0000E9AC
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.webform.10.2.addcrystalreportsourcedialogbox";
			}
		}

		// Token: 0x0400019D RID: 413
		private static string NEW_REPORT_DATA_SOURCE = VSShellSys.GetString("IDS_NEW_REPORT_DATA_SOURCE");

		// Token: 0x0400019E RID: 414
		private static string NEW_REPORT = VSShellSys.GetString("IDS_NEW_REPORT");

		// Token: 0x0400019F RID: 415
		private static string BROWSE_REPORT = VSShellSys.GetString("IDS_BROWSE_REPORT");

		// Token: 0x040001A0 RID: 416
		private static string DIALOG_TITLE = VSShellSys.GetString("IDS_REPORTSOURCEPICKER_TITLE");

		// Token: 0x040001A7 RID: 423
		private static string INVALID_REPORT_SOURCE_NAME = VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE");

		// Token: 0x040001A8 RID: 424
		private static string INVALID_REPORT_SOURCE_DESCRIPTION = VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE_DESCRIPTION");

		// Token: 0x040001AA RID: 426
		private string m_NewReportName = null;

		// Token: 0x040001AB RID: 427
		private ReportSourceBoundDesigner m_designer = null;

		// Token: 0x040001AC RID: 428
		private bool ClickedFinishButton = false;
	}
}
