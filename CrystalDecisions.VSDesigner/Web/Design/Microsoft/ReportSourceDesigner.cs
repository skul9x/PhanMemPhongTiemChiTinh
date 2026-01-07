using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.IO;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.VSDesigner;
using EnvDTE;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000025 RID: 37
	public class ReportSourceDesigner : System.Web.UI.Design.ControlDesigner
	{
		// Token: 0x0600015F RID: 351 RVA: 0x0000AF80 File Offset: 0x00009F80
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			CrystalReportSource crystalReportSource = component as CrystalReportSource;
			crystalReportSource.DataSourceChanged += this.OnCrystalReportSourceChanged;
			crystalReportSource.ProjectPath = this.ProjectPath;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000AFC0 File Offset: 0x00009FC0
		protected override void Dispose(bool disposeManaged)
		{
			if (disposeManaged)
			{
				if (base.Component != null)
				{
					((CrystalReportSource)base.Component).DataSourceChanged -= this.OnCrystalReportSourceChanged;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B00C File Offset: 0x0000A00C
		public virtual void Configure()
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			DesignerTransaction designerTransaction = designerHost.CreateTransaction();
			try
			{
				DialogResult dialogResult = DialogResult.Cancel;
				ConfigureReportSourceDialog configureReportSourceDialog = new ConfigureReportSourceDialog(this);
				configureReportSourceDialog.Site = base.Component.Site;
				IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
				if (iuiservice != null)
				{
					dialogResult = iuiservice.ShowDialog(configureReportSourceDialog);
				}
				if (dialogResult == DialogResult.OK)
				{
					designerTransaction.Commit();
					if (configureReportSourceDialog.NewReportName == this.Report.FileName)
					{
						ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
						if (projectItem != null)
						{
							Project containingProject = projectItem.ContainingProject;
							DesignerUtils.AddNewReportFromTemplateOrDisplayError(containingProject, configureReportSourceDialog.NewReportName);
						}
					}
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.Component);
					if (properties != null)
					{
						PropertyDescriptor member = properties.Find("Report", false);
						base.RaiseComponentChanged(member, null, null);
					}
				}
				else
				{
					designerTransaction.Cancel();
				}
			}
			catch
			{
				designerTransaction.Cancel();
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000B164 File Offset: 0x0000A164
		public virtual void Edit()
		{
			string text = string.Empty;
			if (this.ReportSource != null && this.ReportSource.Report != null)
			{
				text = this.ReportSource.Report.FileName;
			}
			if (text.Equals(string.Empty))
			{
				MessageBox.Show(VSShellSys.GetString("IDS_REPORT_SOURCE_NOT_SET"), VSShellSys.GetString("IDS_EDITREPORT_ERROR_MSGBOX_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				if (!File.Exists(text))
				{
					text = Path.Combine(this.ProjectPath, text);
					if (!File.Exists(text))
					{
						MessageBox.Show(VSShellSys.GetString("IDS_REPORT_SOURCE_NOT_SET"), VSShellSys.GetString("IDS_EDITREPORT_ERROR_MSGBOX_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
				}
				DTE dte = (DTE)this.GetService(typeof(DTE));
				if (dte != null)
				{
					try
					{
						dte.ItemOperations.OpenFile(text, "{00000000-0000-0000-0000-000000000000}");
						this.OnDataSourceChanged(new EventArgs());
					}
					catch
					{
						string text2 = string.Format(VSShellSys.GetString("IDS_ERROR_OPENING_REPORT_FILE_MESSAGE"), text);
						MessageBox.Show(text2, VSShellSys.GetString("IDS_ERROR_OPENING_REPORT_FILE_CAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000B2A0 File Offset: 0x0000A2A0
		private void OnConfigureReportSource(object sender, EventArgs e)
		{
			this.Configure();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000B2AA File Offset: 0x0000A2AA
		private void OnEditReportSource(object sender, EventArgs e)
		{
			this.Edit();
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000B2B4 File Offset: 0x0000A2B4
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["FileName"];
			if (propertyDescriptor != null)
			{
				AttributeCollection attributes = propertyDescriptor.Attributes;
				Attribute[] array = new Attribute[attributes.Count + 1];
				attributes.CopyTo(array, 0);
				array[attributes.Count] = new EditorAttribute(typeof(ReportSourceEditor), typeof(UITypeEditor));
				propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), "FileName", typeof(string), array);
				properties["FileName"] = propertyDescriptor;
			}
			propertyDescriptor = (PropertyDescriptor)properties["ReportDocument"];
			if (propertyDescriptor != null)
			{
				AttributeCollection attributes = propertyDescriptor.Attributes;
				Attribute[] array = new Attribute[attributes.Count];
				attributes.CopyTo(array, 0);
				propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), "ReportDocument", typeof(ReportDocument), array);
				properties["ReportDocument"] = propertyDescriptor;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000B3B0 File Offset: 0x0000A3B0
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection result;
				try
				{
					DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
					if (this.m_actionList == null)
					{
						this.m_actionList = new ReportSourceActionList(this);
					}
					designerActionListCollection.Add(this.m_actionList);
					result = designerActionListCollection;
				}
				catch
				{
					throw;
				}
				return result;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000B40C File Offset: 0x0000A40C
		public CrystalReportSource ReportSource
		{
			get
			{
				return (CrystalReportSource)base.Component;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000B42C File Offset: 0x0000A42C
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000B449 File Offset: 0x0000A449
		public virtual Report Report
		{
			get
			{
				return this.ReportSource.Report;
			}
			set
			{
				this.ReportSource.Report = value;
				this.OnDataSourceChanged(new EventArgs());
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000B468 File Offset: 0x0000A468
		private string GetReportPathInProject(string reportName)
		{
			string result;
			if (string.IsNullOrEmpty(reportName))
			{
				result = reportName;
			}
			else if (!File.Exists(reportName) && reportName.ToLower().EndsWith(".rpt") && !reportName.StartsWith("\\") && this.IsReportInProject(reportName))
			{
				result = Path.Combine(this.ProjectPath, reportName);
			}
			else
			{
				result = reportName;
			}
			return result;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000B4D4 File Offset: 0x0000A4D4
		public virtual ReportDocument ReportDocument
		{
			get
			{
				return this.ReportSource.ReportDocument;
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000B4F4 File Offset: 0x0000A4F4
		private bool IsReportInProject(string newReportName)
		{
			return !string.IsNullOrEmpty(newReportName) && File.Exists(Path.Combine(this.ProjectPath, newReportName));
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000B528 File Offset: 0x0000A528
		protected string ProjectPath
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_projectPath))
				{
					ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
					if (projectItem != null)
					{
						string text = projectItem.get_FileNames(1);
						int length = text.LastIndexOf('\\');
						this.m_projectPath = text.Substring(0, length);
					}
				}
				return this.m_projectPath;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000B597 File Offset: 0x0000A597
		protected void OnCrystalReportSourceChanged(object sender, EventArgs e)
		{
			this.OnDataSourceChanged(e);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600016F RID: 367 RVA: 0x0000B5A2 File Offset: 0x0000A5A2
		// (remove) Token: 0x06000170 RID: 368 RVA: 0x0000B5BB File Offset: 0x0000A5BB
		public event EventHandler DataSourceChanged;

		// Token: 0x06000171 RID: 369 RVA: 0x0000B5D4 File Offset: 0x0000A5D4
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			if (this.DataSourceChanged != null)
			{
				this.DataSourceChanged(this, e);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000B600 File Offset: 0x0000A600
		public override string GetDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml();
		}

		// Token: 0x04000163 RID: 355
		private const string FILENAME = "FileName";

		// Token: 0x04000164 RID: 356
		private const string PROPNAME_REPORTDOCUMENT = "ReportDocument";

		// Token: 0x04000165 RID: 357
		private const string SERVER_REPORT_DATABIND_PREFIX = "HttpContext.Current.Server.MapPath( ";

		// Token: 0x04000166 RID: 358
		private const string SERVER_REPORT_DATABIND_SUFFIX = " )";

		// Token: 0x04000167 RID: 359
		private const string REPORT_FILE_EXT = ".rpt";

		// Token: 0x04000168 RID: 360
		public const char BACKSLASH_CHAR = '\\';

		// Token: 0x04000169 RID: 361
		private ReportSourceActionList m_actionList = null;

		// Token: 0x0400016A RID: 362
		private string m_projectPath = null;
	}
}
