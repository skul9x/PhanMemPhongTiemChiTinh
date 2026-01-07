using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EnvDTE;
using Microsoft.VisualStudio.TemplateWizard;

namespace CrystalDecisions.VSDesigner.Wizard
{
	// Token: 0x02000039 RID: 57
	internal class ReportProjectItemWizard : IWizard
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00014698 File Offset: 0x00013698
		private _DTE DTE
		{
			get
			{
				return this.dte;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000146B0 File Offset: 0x000136B0
		void IWizard.RunStarted(object application, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
		{
			try
			{
				this.dte = (_DTE)application;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000146F0 File Offset: 0x000136F0
		void IWizard.ProjectFinishedGenerating(Project project)
		{
			this.proj = project;
			this.rptItem = DesignerUtils.AddNewReportFromTemplate(project, "CrystalReport1.rpt");
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0001470C File Offset: 0x0001370C
		void IWizard.RunFinished()
		{
			foreach (object obj in this.proj.ProjectItems)
			{
				ProjectItem projectItem = (ProjectItem)obj;
				if (projectItem.Name.Equals("CrystalReport1.rpt"))
				{
					Window window = projectItem.Open("{00000000-0000-0000-0000-000000000000}");
					if (window != null)
					{
						window.Activate();
					}
					break;
				}
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000147AC File Offset: 0x000137AC
		void IWizard.BeforeOpeningFile(ProjectItem projectItem)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000147AF File Offset: 0x000137AF
		void IWizard.ProjectItemFinishedGenerating(ProjectItem projectItem)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000147B4 File Offset: 0x000137B4
		bool IWizard.ShouldAddProjectItem(string filePath)
		{
			return true;
		}

		// Token: 0x04000212 RID: 530
		private const string rptName = "CrystalReport1.rpt";

		// Token: 0x04000213 RID: 531
		private _DTE dte = null;

		// Token: 0x04000214 RID: 532
		private Project proj = null;

		// Token: 0x04000215 RID: 533
		private ProjectItem rptItem = null;
	}
}
