using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;
using CrystalDecisions.VSDesigner.CodeGen;
using CrystalDecisions.VSDesigner.TrackProjDocEvents;
using CrystalDecisions.Windows.Forms;
using EnvDTE;

namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x0200002B RID: 43
	public class ReportViewerDesigner : ControlDesigner
	{
		// Token: 0x06000196 RID: 406 RVA: 0x0000C55C File Offset: 0x0000B55C
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentAdded += this.OnComponentAdded;
				componentChangeService.ComponentRemoved += this.OnComponentRemoved;
			}
			IDesignerEventService designerEventService = (IDesignerEventService)this.GetService(typeof(IDesignerEventService));
			if (designerEventService != null)
			{
				designerEventService.DesignerCreated += this.OnDesignerCreated;
			}
			this.Viewer.DesignTimeWinFormDirectory = this.GetDesignTimeWinFormDirectory();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000C5FC File Offset: 0x0000B5FC
		private string GetDesignTimeWinFormFileName()
		{
			string result = string.Empty;
			if (this.Control.Site != null)
			{
				ProjectItem projectItem = (ProjectItem)this.Control.Site.GetService(typeof(ProjectItem));
				string text = projectItem.get_FileNames(1);
				int num = text.LastIndexOf(Path.DirectorySeparatorChar);
				result = text.Substring(num + 1);
			}
			return result;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000C66C File Offset: 0x0000B66C
		private string GetDesignTimeWinFormDirectory()
		{
			string result = string.Empty;
			if (this.Control.Site != null)
			{
				ProjectItem projectItem = (ProjectItem)this.Control.Site.GetService(typeof(ProjectItem));
				string text = projectItem.get_FileNames(1);
				int length = text.LastIndexOf(Path.DirectorySeparatorChar);
				result = text.Substring(0, length);
			}
			return result;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000C6DC File Offset: 0x0000B6DC
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000C710 File Offset: 0x0000B710
		public virtual object ReportSource
		{
			get
			{
				object result;
				if (this.Viewer != null)
				{
					result = this.Viewer.ReportSource;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				if (this.Viewer != null)
				{
					base.UnhookChildControls(this.Viewer);
					if (value is string)
					{
						Type type = null;
						try
						{
							type = Type.GetType((string)value);
						}
						catch
						{
						}
						Type type2 = Type.GetType(ReportViewerDesigner.REPORT_CLASS);
						if (type != null && type.IsSubclassOf(type2))
						{
							IDesignerHost dhost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
							this.CreateComponentAndSetSource(dhost, type, type.Name);
						}
						else
						{
							if (!File.Exists(value.ToString()))
							{
								string text = string.Format(VSShellSys.GetString("IDS_ERROR_INVALID_REPORT_PATH"), value.ToString());
								MessageBox.Show(text, this.GetDesignTimeWinFormFileName());
							}
							this.Viewer.ReportSource = value;
						}
					}
					else
					{
						this.Viewer.ReportSource = value;
					}
				}
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000C81C File Offset: 0x0000B81C
		private string GetReportFilePath(ReportDocument newReport)
		{
			string result = newReport.FileName;
			if (newReport is ReportClass)
			{
				ReportClass reportClass = newReport as ReportClass;
				result = Path.Combine(this.Viewer.DesignTimeWinFormDirectory, reportClass.ResourceName);
			}
			return result;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000C868 File Offset: 0x0000B868
		internal CrystalReportViewer Viewer
		{
			get
			{
				return (CrystalReportViewer)this.Control;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000C888 File Offset: 0x0000B888
		internal ArrayList GetReportsInProject()
		{
			ArrayList arrayList = new ArrayList();
			ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
			if (projectItem != null)
			{
				Project containingProject = projectItem.ContainingProject;
				string directoryName = Path.GetDirectoryName(containingProject.FullName);
				this.AddReportInItems(arrayList, directoryName, containingProject.ProjectItems, string.Empty);
			}
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				foreach (object obj in designerHost.Container.Components)
				{
					IComponent component = (IComponent)obj;
					if (component is ReportDocument || component is EnterpriseReportDocument || component is EnterpriseReport)
					{
						arrayList.Add(component);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000C9AC File Offset: 0x0000B9AC
		private void AddReportInItems(ArrayList objList, string basePhysicalDir, ProjectItems projItems, string basePath)
		{
			foreach (object obj in projItems)
			{
				ProjectItem projectItem = (ProjectItem)obj;
				string text = Path.Combine(basePath, projectItem.Name);
				string text2 = Path.Combine(basePhysicalDir, text);
				bool flag;
				if (text2.StartsWith("http:"))
				{
					string text3 = projectItem.get_FileNames(1);
					flag = text3.EndsWith("\\");
				}
				else
				{
					flag = Directory.Exists(text2);
				}
				if (projectItem.Name.EndsWith(ReportViewerDesigner.REPORT_FILE_EXT) && !flag)
				{
					objList.Add(text);
				}
				else if (flag)
				{
					this.AddReportInItems(objList, basePhysicalDir, projectItem.ProjectItems, text);
				}
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000CAAC File Offset: 0x0000BAAC
		internal string GetBaseComponentName(Type compClass)
		{
			string name = compClass.Name;
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			for (int i = 0; i < name.Length; i++)
			{
				if (!char.IsUpper(name[i]) || (i != 0 && i != name.Length - 1 && !char.IsUpper(name[i + 1])))
				{
					stringBuilder.Append(name.Substring(i));
					break;
				}
				stringBuilder.Append(char.ToLower(name[i]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000CB54 File Offset: 0x0000BB54
		internal int GetComponentIndex(IContainer container, string baseName1)
		{
			int num = 1;
			string str = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(char.IsUpper(baseName1[0]) ? char.ToLower(baseName1[0]) : char.ToUpper(baseName1[0]));
			stringBuilder.Append(baseName1.Substring(1));
			str = stringBuilder.ToString();
			string name = baseName1 + num.ToString();
			string name2 = str + num.ToString();
			while (container.Components[name] != null || container.Components[name2] != null)
			{
				num++;
				name = baseName1 + num.ToString();
				name2 = str + num.ToString();
			}
			return num;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000CC27 File Offset: 0x0000BC27
		internal void OnCreateReportSource(object sender, EventArgs e)
		{
			this.CreateReportSource(false);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000CC34 File Offset: 0x0000BC34
		private void CreateReportSource(bool bSilent)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					Project containingProject = projectItem.ContainingProject;
					if (containingProject != null)
					{
						bool flag = true;
						string text = DesignerUtils.GetUniqueReportName(containingProject);
						for (;;)
						{
							if (!bSilent)
							{
								IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
								NewReportNameDialog newReportNameDialog = new NewReportNameDialog(text, iuiservice);
								newReportNameDialog.Site = base.Component.Site;
								DialogResult dialogResult = this.ShowDialog(newReportNameDialog);
								if (dialogResult != DialogResult.OK)
								{
									break;
								}
								text = newReportNameDialog.ReportName;
								while (!string.IsNullOrEmpty(text) && File.Exists(Path.Combine(this.GetDesignTimeWinFormDirectory(), text)))
								{
									iuiservice.ShowMessage(string.Format(VSShellSys.GetString("IDS_FILE_EXISTS_DIALOG_MESSAGE"), text));
									dialogResult = this.ShowDialog(newReportNameDialog);
									if (dialogResult == DialogResult.OK)
									{
										text = newReportNameDialog.ReportName;
									}
									else
									{
										text = string.Empty;
									}
								}
								if (string.IsNullOrEmpty(text))
								{
									break;
								}
							}
							if (bSilent)
							{
								string sourceFileName = Path.Combine(SharedUtils.CrystalInstallPath, "New Report.rpt");
								string text2 = Path.Combine(this.GetDesignTimeWinFormDirectory(), text);
								File.Copy(sourceFileName, text2);
								projectItem.DTE.ItemOperations.AddExistingItem(text2);
							}
							else
							{
								flag = !DesignerUtils.AddNewReportFromTemplateOrDisplayError(containingProject, text);
							}
							if (!flag)
							{
								goto Block_11;
							}
						}
						return;
						Block_11:
						string text3 = ReportCodeGenerator.MakeClassName(text);
						StringBuilder stringBuilder = new StringBuilder();
						if (containingProject != null)
						{
							stringBuilder.Append(containingProject.Properties.Item("RootNamespace").Value);
							stringBuilder.Append(".");
						}
						stringBuilder.Append(text3);
						Type type = designerHost.GetType(stringBuilder.ToString());
						this.CreateComponentAndSetSource(designerHost, type, text3);
					}
				}
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000CE78 File Offset: 0x0000BE78
		private void CreateComponentAndSetSource(IDesignerHost dhost, Type reportClassType, string reportComponentName)
		{
			if (dhost == null || reportClassType == null)
			{
				throw new CrystalReportsException("Can't resolve strongly report class at design time.");
			}
			reportComponentName += this.GetComponentIndex(dhost.Container, reportComponentName).ToString();
			IComponent component = dhost.CreateComponent(reportClassType, reportComponentName);
			if (component != null)
			{
				this.ChangeReportSource(component);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000CEE0 File Offset: 0x0000BEE0
		internal object AddReportToProject(string reportFilePath)
		{
			object result;
			if (reportFilePath.Length == 0 || !File.Exists(reportFilePath))
			{
				result = null;
			}
			else
			{
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					ProjectItem projectItem2 = null;
					Project containingProject = projectItem.ContainingProject;
					if (containingProject != null)
					{
						try
						{
							projectItem2 = containingProject.ProjectItems.AddFromFileCopy(reportFilePath);
						}
						catch (COMException ex)
						{
							string text = string.Format(VSShellSys.GetString("IDS_ERROR_ADDING_REPORT_TO_PROJ_MESSAGE"), ex.Message);
							MessageBox.Show(text, VSShellSys.GetString("IDS_ERROR_CREATING_NEW_REPORT_CAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							return null;
						}
					}
					if (projectItem2 != null)
					{
						return this.AddStronglyTypedReportDocument(Path.GetFileName(reportFilePath));
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000CFBC File Offset: 0x0000BFBC
		internal object AddReportDocument(string reportFilePath)
		{
			object result;
			if (reportFilePath.Length == 0 || !File.Exists(reportFilePath))
			{
				result = null;
			}
			else
			{
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						string name = "reportDocument" + this.GetComponentIndex(designerHost.Container, "ReportDocument").ToString();
						IComponent component = designerHost.CreateComponent(typeof(ReportDocument), name);
						if (component is ReportDocument)
						{
							ReportDocument reportDocument = (ReportDocument)component;
							reportDocument.FileName = reportFilePath;
							return reportDocument;
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000D09C File Offset: 0x0000C09C
		internal object AddStronglyTypedReportDocument(string reportNameInProject)
		{
			object result;
			if (reportNameInProject.Length == 0)
			{
				result = null;
			}
			else
			{
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				if (projectItem != null)
				{
					Project containingProject = projectItem.ContainingProject;
					StringBuilder stringBuilder = new StringBuilder();
					string text = ReportCodeGenerator.MakeClassName(reportNameInProject);
					bool flag = false;
					if (string.Compare(containingProject.Kind, GenerateReportCodeHandler.LANGUAGE_VB, true) == 0)
					{
						flag = true;
					}
					object value = containingProject.Properties.Item("RootNamespace").Value;
					if (flag && value != null && !value.ToString().Equals(string.Empty))
					{
						stringBuilder.Append(value);
						stringBuilder.Append(".");
					}
					ProjectItem projectItemByPath = DesignerUtils.GetProjectItemByPath(containingProject, reportNameInProject);
					object value2 = projectItemByPath.Properties.Item("CustomToolNamespace").Value;
					if (value2 != null && !value2.ToString().Equals(string.Empty))
					{
						stringBuilder.Append(value2);
						stringBuilder.Append(".");
					}
					else if (!flag)
					{
						if (value != null && !value.ToString().Equals(string.Empty))
						{
							stringBuilder.Append(value);
							stringBuilder.Append(".");
						}
						int num = reportNameInProject.LastIndexOf(Path.DirectorySeparatorChar);
						if (num >= 0)
						{
							string text2 = reportNameInProject.Substring(0, num);
							text2.Replace(Path.DirectorySeparatorChar, '.');
							stringBuilder.Append(text2);
							stringBuilder.Append(".");
						}
					}
					stringBuilder.Append(text);
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						Type type = designerHost.GetType(stringBuilder.ToString());
						if (type != null)
						{
							string name = text + this.GetComponentIndex(designerHost.Container, text).ToString();
							return designerHost.CreateComponent(type, name);
						}
						string text3 = string.Format(VSShellSys.GetString("IDS_ERROR_INVALID_REPORT"), new object[0]);
						MessageBox.Show(text3, VSShellSys.GetString("IDS_ERROR_OPENING_REPORT_FILE_CAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000D308 File Offset: 0x0000C308
		internal void OnBrowseReportSource(object sender, EventArgs e)
		{
			BrowseReportSourceDialog browseReportSourceDialog = new BrowseReportSourceDialog(this, this.Viewer.ReportSource);
			browseReportSourceDialog.Site = this.Viewer.Site;
			if (this.ShowDialog(browseReportSourceDialog) == DialogResult.OK)
			{
				this.ChangeReportSource(browseReportSourceDialog.ReportSource);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000D358 File Offset: 0x0000C358
		internal void OnClearReportSource(object sender, EventArgs e)
		{
			this.ChangeReportSource(null);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000D364 File Offset: 0x0000C364
		internal void OnEditReportSource(object sender, EventArgs e)
		{
			object reportSource = this.Viewer.ReportSource;
			string text = string.Empty;
			if (reportSource is ReportClass)
			{
				text = this.GetReportFilePath((ReportClass)reportSource);
			}
			else if (reportSource is string)
			{
				if (File.Exists((string)reportSource))
				{
					text = (string)reportSource;
				}
			}
			else if (reportSource is ReportDocument)
			{
				string fileName = ((ReportDocument)reportSource).FileName;
				if (SharedUtils.IsRasSdkUri(fileName))
				{
					text = fileName.Substring(SharedUtils.RASSDK_SCHEME.Length);
				}
				else
				{
					text = fileName;
				}
			}
			if (text.Length > 0)
			{
				DTE dte = (DTE)this.GetService(typeof(DTE));
				try
				{
					dte.ItemOperations.OpenFile(text, null);
				}
				catch
				{
					string text2 = string.Format(VSShellSys.GetString("IDS_ERROR_OPENING_REPORT_FILE_MESSAGE"), text);
					MessageBox.Show(text2, VSShellSys.GetString("IDS_ERROR_OPENING_REPORT_FILE_CAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000D49C File Offset: 0x0000C49C
		private void OnExpanding(object sender, EventArgs e)
		{
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000D49F File Offset: 0x0000C49F
		private void OnConvertToReport(object sender, EventArgs e)
		{
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000D4A4 File Offset: 0x0000C4A4
		private void OnComponentRemoved(object sender, ComponentEventArgs e)
		{
			if (this.Viewer.ReportSource == e.Component)
			{
				this.Viewer.ReportSource = null;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000D4D9 File Offset: 0x0000C4D9
		private void OnDesignerCreated(object sender, DesignerEventArgs e)
		{
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000D4DC File Offset: 0x0000C4DC
		private void OnComponentAdded(object sender, ComponentEventArgs e)
		{
			ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
			RptFileManager.AddProjectReferencesForRpt(projItem);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000D508 File Offset: 0x0000C508
		protected override void OnPaintAdornments(PaintEventArgs pe)
		{
			base.OnPaintAdornments(pe);
			if (this.Viewer != null)
			{
				base.HookChildControls(this.Viewer);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000D53C File Offset: 0x0000C53C
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[ReportViewerDesigner.REPORT_SOURCE];
			if (propertyDescriptor != null)
			{
				AttributeCollection attributes = propertyDescriptor.Attributes;
				Attribute[] array = new Attribute[attributes.Count + 1];
				attributes.CopyTo(array, 0);
				array[attributes.Count] = new EditorAttribute(typeof(ReportSourceEditor), typeof(UITypeEditor));
				propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), ReportViewerDesigner.REPORT_SOURCE, typeof(object), array);
				properties[ReportViewerDesigner.REPORT_SOURCE] = propertyDescriptor;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000D5D8 File Offset: 0x0000C5D8
		private DialogResult ShowDialog(Form form)
		{
			IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
			return iuiservice.ShowDialog(form);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000D608 File Offset: 0x0000C608
		protected virtual void ChangeReportSource(object newReportSource)
		{
			if (this.Viewer != null)
			{
				base.UnhookChildControls(this.Viewer);
				Thread.SetData(Thread.GetNamedDataSlot("DisablePaint"), true);
				PropertyDescriptor member = TypeDescriptor.GetProperties(typeof(CrystalReportViewer))[ReportViewerDesigner.REPORT_SOURCE];
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanging(this.Viewer, member);
				}
				object reportSource = this.Viewer.ReportSource;
				this.Viewer.ReportSource = newReportSource;
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanged(this.Viewer, member, reportSource, newReportSource);
				}
				Thread.SetData(Thread.GetNamedDataSlot("DisablePaint"), false);
				this.Viewer.Invalidate();
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000D6E8 File Offset: 0x0000C6E8
		protected override void Dispose(bool bDisposing)
		{
			if (bDisposing)
			{
				this.disposing = bDisposing;
			}
			if (!bDisposing)
			{
				this.disposed = true;
			}
			IDesignerEventService designerEventService = (IDesignerEventService)this.GetService(typeof(IDesignerEventService));
			if (designerEventService != null)
			{
				designerEventService.DesignerCreated -= this.OnDesignerCreated;
			}
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentAdded -= this.OnComponentAdded;
				componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
			}
			base.Dispose(bDisposing);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000D790 File Offset: 0x0000C790
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this.actionLists == null)
				{
					this.actionLists = new DesignerActionListCollection();
					this.actionLists.AddRange(base.ActionLists);
					this.actionLists.Add(new ReportViewerActionList(this));
				}
				return this.actionLists;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000D7EC File Offset: 0x0000C7EC
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerbCollection designerVerbCollection = new DesignerVerbCollection();
				designerVerbCollection.Add(new DesignerVerb(VSShellSys.GetString("IDS_TASK_CREATE_REPORTSOURCE_TEXT"), new EventHandler(this.OnCreateReportSource)));
				designerVerbCollection.Add(new DesignerVerb(VSShellSys.GetString("IDS_TASK_BROWSE_REPORTSOURCE_TEXT"), new EventHandler(this.OnBrowseReportSource)));
				if (this.ReportSource != null)
				{
					designerVerbCollection.Add(new DesignerVerb(VSShellSys.GetString("IDS_TASK_EDIT_REPORTSOURCE_TEXT"), new EventHandler(this.OnEditReportSource)));
					designerVerbCollection.Add(new DesignerVerb(VSShellSys.GetString("IDS_TASK_CLEAR_REPORTSOURCE_TEXT"), new EventHandler(this.OnClearReportSource)));
				}
				return designerVerbCollection;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000D89C File Offset: 0x0000C89C
		protected override void WndProc(ref Message m)
		{
			if (!this.disposing && !this.disposed)
			{
				try
				{
					base.WndProc(ref m);
				}
				catch
				{
					if (!this.disposing && !this.disposed)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0400017C RID: 380
		private DesignerActionListCollection actionLists;

		// Token: 0x0400017D RID: 381
		protected static readonly string REPORT_SOURCE = "ReportSource";

		// Token: 0x0400017E RID: 382
		protected static readonly string REPORT_FILE_EXT = ".rpt";

		// Token: 0x0400017F RID: 383
		protected static readonly string REPORT_CLASS = "CrystalDecisions.CrystalReports.Engine.ReportClass";

		// Token: 0x04000180 RID: 384
		private bool disposing = false;

		// Token: 0x04000181 RID: 385
		private bool disposed = false;
	}
}
