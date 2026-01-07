using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Drawing.Design;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CRVsPackageLib;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.VSDesigner;
using EnvDTE;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000022 RID: 34
	public abstract class VSReportSourceBoundDesignerHelper : ReportSourceBoundDesignerHelper
	{
		// Token: 0x06000106 RID: 262 RVA: 0x00008623 File Offset: 0x00007623
		public VSReportSourceBoundDesignerHelper(System.Web.UI.Design.ControlDesigner designer) : base(designer)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00008658 File Offset: 0x00007658
		internal ReportSourceBoundDesigner Designer
		{
			get
			{
				return (ReportSourceBoundDesigner)this.m_designer;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00008678 File Offset: 0x00007678
		internal CrystalReportViewerBase ReportSourceBoundControl
		{
			get
			{
				return (CrystalReportViewerBase)this.Designer.Component;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000869A File Offset: 0x0000769A
		private void clearCacheObject()
		{
			this.m_rs = null;
			this.m_rsDesigner = null;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000086AC File Offset: 0x000076AC
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000086F0 File Offset: 0x000076F0
		public override string ReportSourceID
		{
			get
			{
				string result;
				if (!string.IsNullOrEmpty(this.m_rsID))
				{
					result = this.m_rsID;
				}
				else
				{
					CrystalReportViewerBase reportSourceBoundControl = this.ReportSourceBoundControl;
					if (reportSourceBoundControl != null)
					{
						result = reportSourceBoundControl.ReportSourceID;
					}
					else
					{
						result = null;
					}
				}
				return result;
			}
			set
			{
				this.RaiseComponentChanging("ReportSource");
				if (value != null && string.Compare(value, VSReportSourceBoundDesignerHelper.NEW_REPORT_SOURCE_ID, false) == 0)
				{
					this.CreateReportSource();
				}
				else if (value != null && string.Compare(value, VSReportSourceBoundDesignerHelper.NO_REPORT_SOURCE_ID, false) == 0)
				{
					this.OnReportSourceIDChanging();
					this.ReportSourceBoundControl.ReportSourceID = string.Empty;
					this.WritePropertyToASPX(VSReportSourceBoundDesignerHelper.REPORT_SOURCE_ID, string.Empty);
					this.m_rsID = string.Empty;
					this.clearCacheObject();
					this.OnReportSourceIDChanged();
				}
				else if (this.ReportSourceBoundControl != null)
				{
					this.OnReportSourceIDChanging();
					this.ReportSourceBoundControl.ReportSourceID = value;
					this.WritePropertyToASPX(VSReportSourceBoundDesignerHelper.REPORT_SOURCE_ID, value);
					this.m_rsID = value;
					this.clearCacheObject();
					this.OnReportSourceIDChanged();
				}
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000087DC File Offset: 0x000077DC
		public override void Initialize()
		{
			this.RootDesigner.LoadComplete += this.OnWebFormLoadComplete;
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved += this.OnComponentRemoved;
				componentChangeService.ComponentChanged += this.OnComponentChanged;
				componentChangeService.ComponentAdded += this.OnComponentAdded;
				componentChangeService.ComponentRemoving += this.OnComponentRemoving;
			}
			try
			{
				IServiceProvider serviceProvider = (IServiceProvider)this.GetService(typeof(IServiceProvider));
				ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
				CRVSConfigWebFile crvsconfigWebFile = new CRVSConfigWebFileClass();
				crvsconfigWebFile.AddAssemblies(serviceProvider, projectItem);
				IWebApplication webApplication = (IWebApplication)this.GetService(typeof(IWebApplication));
				Configuration configuration = webApplication.OpenWebConfiguration(false);
				AppSettingsSection appSettings = configuration.AppSettings;
				appSettings.SectionInformation.ForceSave = true;
				if (appSettings.Settings["CrystalImageCleaner-AutoStart"] == null)
				{
					appSettings.Settings.Add("CrystalImageCleaner-AutoStart", "true");
				}
				if (appSettings.Settings["CrystalImageCleaner-Sleep"] == null)
				{
					appSettings.Settings.Add("CrystalImageCleaner-Sleep", "60000");
				}
				if (appSettings.Settings["CrystalImageCleaner-Age"] == null)
				{
					appSettings.Settings.Add("CrystalImageCleaner-Age", "120000");
				}
				configuration.Save();
			}
			catch
			{
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000089B4 File Offset: 0x000079B4
		public override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[VSReportSourceBoundDesignerHelper.REPORT_SOURCE_ID];
			if (propertyDescriptor != null)
			{
				System.ComponentModel.AttributeCollection attributes = propertyDescriptor.Attributes;
				Attribute[] array = new Attribute[attributes.Count + 1];
				attributes.CopyTo(array, 0);
				array[attributes.Count] = new EditorAttribute(typeof(ReportSourceIDEditor), typeof(UITypeEditor));
				propertyDescriptor = TypeDescriptor.CreateProperty(this.Designer.GetType(), VSReportSourceBoundDesignerHelper.REPORT_SOURCE_ID, typeof(string), array);
				properties[VSReportSourceBoundDesignerHelper.REPORT_SOURCE_ID] = propertyDescriptor;
			}
			this.HideProperties(properties, "DataMember");
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00008A60 File Offset: 0x00007A60
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00008AE4 File Offset: 0x00007AE4
		public override string ReportSource
		{
			get
			{
				DataBinding dataBinding = this.Designer.DataBindings["ReportSource"];
				string result;
				if (dataBinding != null)
				{
					ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
					if (dataBinding.Expression.StartsWith(VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX))
					{
						result = this.GetProjectReportFileNameFromDataBinding(projItem, dataBinding.Expression);
					}
					else
					{
						result = DesignerUtils.MakeStringForDatabinding(projItem, dataBinding.Expression);
					}
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && !File.Exists(value) && value.ToLower().EndsWith(".rpt") && !value.StartsWith("\\") && this.IsReportInProject(value))
				{
					this.Designer.DataBindings.Add(new DataBinding("ReportSource", typeof(object), value));
				}
				else if (value == null || value.Trim().Length == 0)
				{
					this.Designer.DataBindings.Remove("ReportSource");
				}
				else
				{
					DataBinding dataBinding = this.Designer.DataBindings["ReportSource"];
					object obj = this.CreateDataBindExpression(value);
					string expression;
					if (obj is string)
					{
						expression = obj.ToString();
					}
					else
					{
						expression = value;
					}
					if (dataBinding == null)
					{
						dataBinding = new DataBinding("ReportSource", typeof(object), expression);
					}
					else
					{
						dataBinding.Expression = expression;
					}
					this.Designer.DataBindings.Add(dataBinding);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008C24 File Offset: 0x00007C24
		private bool IsReportInProject(string newReportName)
		{
			return !string.IsNullOrEmpty(newReportName) && File.Exists(Path.Combine(this.GetWebFormPhysicalPath(), newReportName));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00008C58 File Offset: 0x00007C58
		protected object CreateDataBindExpression(object obj)
		{
			try
			{
				if (!(obj is string))
				{
					return obj;
				}
				string text = (string)obj;
				ISite site = this.Designer.Component.Site;
				if (site != null)
				{
					IContainer container = (IContainer)site.GetService(typeof(IContainer));
					if (container != null)
					{
						object obj2 = container.Components[text];
						if (obj2 == null)
						{
							ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
							string text2 = DesignerUtils.AddSlashAndQuotesInDatabinding(projItem, text);
							if (!text.StartsWith("\\") && text.IndexOf(":") == -1 && text.EndsWith(".rpt"))
							{
								StringBuilder stringBuilder = new StringBuilder();
								stringBuilder.Append(VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX);
								stringBuilder.Append(text2);
								stringBuilder.Append(VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_SUFFIX);
								obj2 = stringBuilder.ToString();
							}
							else
							{
								obj2 = text2;
							}
						}
						return obj2;
					}
				}
			}
			catch
			{
			}
			return obj;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008DB0 File Offset: 0x00007DB0
		protected object GetDataBindingObject(string expr)
		{
			object obj = null;
			ISite site = this.Designer.Component.Site;
			if (site != null)
			{
				IContainer container = (IContainer)site.GetService(typeof(IContainer));
				if (container != null)
				{
					obj = container.Components[expr];
					if (obj == null)
					{
						ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
						if (expr.StartsWith(VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX))
						{
							return Path.Combine(this.GetWebFormPhysicalPath(), this.GetProjectReportFileNameFromDataBinding(projItem, expr));
						}
						obj = DesignerUtils.MakeStringForDatabinding(projItem, expr);
					}
				}
			}
			return obj;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00008E78 File Offset: 0x00007E78
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00008EA8 File Offset: 0x00007EA8
		protected virtual bool DisplayDesignTimePlaceHolder
		{
			get
			{
				return (this.IsDataBound && this.RootDesigner.IsLoading) || this.m_bDisplayPlaceHolder;
			}
			set
			{
				this.m_bDisplayPlaceHolder = value;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008EB2 File Offset: 0x00007EB2
		protected virtual void GetDesignTimeHtml(HtmlTextWriter htmlTextWriter)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008EB8 File Offset: 0x00007EB8
		public override string GetDesignTimeHtml()
		{
			string result;
			if (this.DisplayDesignTimePlaceHolder && !this.IsInUserControl)
			{
				result = this.CreatePlaceHolderDesignTimeHtml(VSShellSys.GetString("ID_LoadingHtml"));
			}
			else
			{
				StringWriter stringWriter = new StringWriter();
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				try
				{
					if (this.IsDataBound)
					{
						this.TryUsingDataBinding();
					}
					this.GetDesignTimeHtml(htmlTextWriter);
				}
				catch (Exception ex)
				{
					if (ex is LogOnException)
					{
						return this.CreatePlaceHolderDesignTimeHtml(VSShellSys.GetString("ID_NoPreviewLogon"));
					}
					if (ex is ParameterFieldCurrentValueException)
					{
						return this.CreatePlaceHolderDesignTimeHtml(VSShellSys.GetString("ID_NoPreviewParam"));
					}
					return this.CreatePlaceHolderDesignTimeHtml(VSShellSys.GetString("ID_NoPreviewGeneric") + " " + ex.Message);
				}
				catch
				{
					return this.CreatePlaceHolderDesignTimeHtml(VSShellSys.GetString("ID_NoPreviewGeneric") + " Non-CLS Exception");
				}
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008FE0 File Offset: 0x00007FE0
		protected string GetWebFormPhysicalPath()
		{
			string result = string.Empty;
			ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
			if (projectItem != null)
			{
				string text = projectItem.get_FileNames(1);
				int length = text.LastIndexOf('\\');
				result = text.Substring(0, length);
			}
			return result;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00009038 File Offset: 0x00008038
		protected virtual WebFormsRootDesigner RootDesigner
		{
			get
			{
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					IComponent rootComponent = designerHost.RootComponent;
					if (rootComponent != null)
					{
						return designerHost.GetDesigner(rootComponent) as WebFormsRootDesigner;
					}
				}
				return null;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000908C File Offset: 0x0000808C
		protected virtual bool IsInUserControl
		{
			get
			{
				try
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						IComponent rootComponent = designerHost.RootComponent;
						if (rootComponent is System.Web.UI.UserControl)
						{
							return true;
						}
					}
					if (this.ReportSourceBoundControl != null && this.ReportSourceBoundControl.Parent is System.Web.UI.UserControl)
					{
						return true;
					}
				}
				catch
				{
				}
				return false;
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00009120 File Offset: 0x00008120
		public override void Dispose(bool disposeManaged)
		{
			if (disposeManaged)
			{
				this.RootDesigner.LoadComplete -= this.OnWebFormLoadComplete;
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
					componentChangeService.ComponentChanged -= this.OnComponentChanged;
					componentChangeService.ComponentRemoving -= this.OnComponentRemoving;
					componentChangeService.ComponentAdded -= this.OnComponentAdded;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000091CC File Offset: 0x000081CC
		protected internal virtual void OnComponentAdded(object sender, ComponentEventArgs e)
		{
			if (e.Component is CrystalReportSource)
			{
				CrystalReportSource crystalReportSource = (CrystalReportSource)e.Component;
				if (crystalReportSource.ID == this.ReportSourceID)
				{
					this.ConnectReportSource();
					this.OnReportSourceChanged();
				}
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00009228 File Offset: 0x00008228
		protected internal virtual void OnComponentRemoving(object sender, ComponentEventArgs e)
		{
			if (e.Component is CrystalReportSource)
			{
				CrystalReportSource crystalReportSource = (CrystalReportSource)e.Component;
				if (crystalReportSource.ID == this.ReportSourceID)
				{
					this.DisconnectFromReportSource();
					this.clearCacheObject();
				}
			}
			else if (e.Component is CrystalReportViewerBase)
			{
				if (e.Component == this.Designer.Component)
				{
					this.DisconnectFromReportSource();
				}
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000092BD File Offset: 0x000082BD
		protected internal virtual void OnComponentChanging(object sender, ComponentChangingEventArgs e)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000092C0 File Offset: 0x000082C0
		protected internal virtual void OnComponentRemoved(object sender, ComponentEventArgs e)
		{
			IDataBindingsAccessor dataBindingsAccessor = (IDataBindingsAccessor)this.Designer.Component;
			if (dataBindingsAccessor != null && dataBindingsAccessor.HasDataBindings)
			{
				DataBindingCollection dataBindings = dataBindingsAccessor.DataBindings;
				DataBinding dataBinding = dataBindings["ReportSource"];
				if (dataBinding != null && dataBinding.Expression == e.Component.Site.Name)
				{
					dataBindings.Remove(dataBinding);
					this.WritePropertyToASPX("ReportSource", null);
					this.ReportSourceBoundControl.ReportSource = null;
					this.UpdateDesignView();
				}
			}
			if (e.Component is CrystalReportSource)
			{
				CrystalReportSource crystalReportSource = (CrystalReportSource)e.Component;
				if (crystalReportSource.ID == this.ReportSourceBoundControl.ReportSourceID)
				{
					this.OnReportSourceChanged();
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000093AB File Offset: 0x000083AB
		public override void ComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			this.OnComponentChanged(sender, ce);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000093B8 File Offset: 0x000083B8
		protected internal virtual void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			if (ce.Component is CrystalReportSource)
			{
				CrystalReportSource crystalReportSource = (CrystalReportSource)ce.Component;
				if (crystalReportSource.ID == this.ReportSourceID)
				{
					this.handleDataSourceChanged(sender, EventArgs.Empty);
					return;
				}
			}
			if (ce.Component == this.ReportSourceBoundControl)
			{
				if (ce.Member != null)
				{
					if (ce.Member.Name == "Width")
					{
						this.handleWidthChange();
					}
					else if (ce.Member.Name == "Height")
					{
						this.handleHeightChange();
					}
					else if (ce.Member.Name == "ReportSource" || ce.Member.Name == "ViewTimeSelectionFormula" || ce.Member.Name == "SelectionFormula")
					{
						if (ce.Member.Name == "ReportSource")
						{
							this.WritePropertyToASPX("ReportSource", this.ReportSource);
						}
						this.UpdateDesignView();
					}
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00009518 File Offset: 0x00008518
		protected virtual void UpdateDesignView()
		{
			if (this.IsDataBound)
			{
				this.DisplayDesignTimePlaceHolder = true;
				this.Designer.UpdateDesignTimeHtml();
				try
				{
					this.TryUsingDataBinding();
				}
				finally
				{
					this.DisplayDesignTimePlaceHolder = false;
				}
			}
			this.Designer.UpdateDesignTimeHtml();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000957C File Offset: 0x0000857C
		protected internal virtual void OnWebFormLoadComplete(object source, EventArgs e)
		{
			this.OnReportSourceChanged();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00009588 File Offset: 0x00008588
		protected virtual bool TryUsingDataBinding()
		{
			CrystalReportSource reportSourceControl = this.ReportSourceControl;
			bool result;
			if (reportSourceControl != null)
			{
				this.ReportSourceBoundControl.ReportSource = reportSourceControl;
				result = true;
			}
			else
			{
				if (!string.IsNullOrEmpty(this.ReportSource) && this.ReportSource.ToLower().EndsWith(".rpt"))
				{
					if (!File.Exists(this.ReportSource) && this.IsReportInProject(this.ReportSource))
					{
						string reportSource = Path.Combine(this.GetWebFormPhysicalPath(), this.ReportSource);
						this.ReportSourceBoundControl.ReportSource = reportSource;
						return true;
					}
				}
				DataBindingCollection dataBindings = ((IDataBindingsAccessor)this.ReportSourceBoundControl).DataBindings;
				DataBinding dataBinding = dataBindings["ReportSource"];
				if (dataBinding == null)
				{
					this.ReportSourceBoundControl.ReportSource = null;
					result = false;
				}
				else
				{
					try
					{
						this.ReportSourceBoundControl.ReportSource = this.GetDataBindingObject(dataBinding.Expression);
					}
					catch
					{
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000096A8 File Offset: 0x000086A8
		protected void handleWidthChange()
		{
			this.WritePropertyToASPX("Width", this.ReportSourceBoundControl.Width);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000096C7 File Offset: 0x000086C7
		protected void handleHeightChange()
		{
			this.WritePropertyToASPX("Height", this.ReportSourceBoundControl.Height);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000096E8 File Offset: 0x000086E8
		protected void RaiseComponentChanged()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanged(this.Designer.Component, null, null, null);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000972C File Offset: 0x0000872C
		protected void RaiseComponentChanging(string propName)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.Designer.Component);
				if (properties != null)
				{
					PropertyDescriptor propertyDescriptor = properties.Find(propName, false);
					if (propertyDescriptor != null)
					{
						componentChangeService.OnComponentChanging(this.Designer.Component, propertyDescriptor);
					}
				}
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000979C File Offset: 0x0000879C
		protected void HideProperties(IDictionary properties, string propName)
		{
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[propName];
			if (propertyDescriptor != null)
			{
				System.ComponentModel.AttributeCollection attributes = propertyDescriptor.Attributes;
				int num = -1;
				int count = attributes.Count;
				for (int i = 0; i < attributes.Count; i++)
				{
					if (attributes[i] is BrowsableAttribute)
					{
						num = i;
						break;
					}
				}
				int num2;
				if (num == -1)
				{
					num2 = count + 2;
				}
				else
				{
					num2 = count + 1;
				}
				Attribute[] array = new Attribute[num2];
				attributes.CopyTo(array, 0);
				array[count] = new TypeConverterAttribute(typeof(DataSourceConverter));
				if (num == -1)
				{
					array[count + 1] = BrowsableAttribute.No;
				}
				else
				{
					array[num] = BrowsableAttribute.No;
				}
				propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), propName, typeof(string), array);
				properties[propName] = propertyDescriptor;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000098A0 File Offset: 0x000088A0
		protected CrystalReportSource ReportSourceControl
		{
			get
			{
				CrystalReportSource result;
				if (this.m_rs != null)
				{
					result = this.m_rs;
				}
				else
				{
					string reportSourceID = this.ReportSourceID;
					if (reportSourceID != null && reportSourceID.Length != 0)
					{
						IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
						if (designerHost != null)
						{
							System.Web.UI.Control control = ViewerGlobal.FindControlAtDesignTime(this.ReportSourceBoundControl, reportSourceID);
							this.m_rs = (control as CrystalReportSource);
							return control as CrystalReportSource;
						}
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000992C File Offset: 0x0000892C
		protected ReportSourceDesigner ReportSourceDesigner
		{
			get
			{
				ReportSourceDesigner result;
				if (this.m_rsDesigner != null)
				{
					result = this.m_rsDesigner;
				}
				else
				{
					ReportSourceDesigner reportSourceDesigner = null;
					CrystalReportSource reportSourceControl = this.ReportSourceControl;
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					if (reportSourceControl != null && designerHost != null)
					{
						reportSourceDesigner = (designerHost.GetDesigner(reportSourceControl) as ReportSourceDesigner);
					}
					this.m_rsDesigner = reportSourceDesigner;
					result = reportSourceDesigner;
				}
				return result;
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000999C File Offset: 0x0000899C
		public override DesignerActionListCollection GetActionLists()
		{
			DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
			if (this.m_actionList == null)
			{
				this.m_actionList = new ReportSourceBoundActionList(this);
			}
			designerActionListCollection.AddRange(base.GetActionLists());
			designerActionListCollection.Add(this.m_actionList);
			ReportSourceDesigner reportSourceDesigner = this.ReportSourceDesigner;
			if (reportSourceDesigner != null)
			{
				designerActionListCollection.AddRange(reportSourceDesigner.ActionLists);
			}
			return designerActionListCollection;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00009A0C File Offset: 0x00008A0C
		public override DesignerVerbCollection GetActionVerbs()
		{
			return base.GetActionVerbs();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00009A24 File Offset: 0x00008A24
		protected virtual void CreateReportSource()
		{
			System.Web.UI.Design.ControlDesigner.InvokeTransactedChange(this.Designer.Component, new TransactedChangeCallback(this.CreateReportSourceCallback), null, VSShellSys.GetString("ID_CreateReportSourceTransaction"));
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00009A50 File Offset: 0x00008A50
		public bool CreateReportSourceCallback(object context)
		{
			CreateReportSourceDialog createReportSourceDialog = new CreateReportSourceDialog(this.Designer);
			IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
			bool result;
			if (iuiservice != null)
			{
				CrystalReportSource crystalReportSource;
				for (;;)
				{
					DialogResult dialogResult = iuiservice.ShowDialog(createReportSourceDialog);
					if (dialogResult != DialogResult.OK)
					{
						goto IL_133;
					}
					if (this.IsReportSourceIDValid(createReportSourceDialog.ReportSourceID))
					{
						if (createReportSourceDialog.NewReportName == createReportSourceDialog.ReportPath)
						{
							ProjectItem projectItem = (ProjectItem)this.GetService(typeof(ProjectItem));
							if (projectItem != null)
							{
								Project containingProject = projectItem.ContainingProject;
								DesignerUtils.AddNewReportFromTemplateOrDisplayError(containingProject, createReportSourceDialog.NewReportName);
							}
						}
						crystalReportSource = this.CreateNewReportSource(createReportSourceDialog.ReportSourceID, createReportSourceDialog.ReportPath);
						if (crystalReportSource != null)
						{
							break;
						}
					}
				}
				this.OnReportSourceIDChanging();
				this.ReportSourceBoundControl.ReportSourceID = crystalReportSource.ID;
				this.m_rsID = crystalReportSource.ID;
				this.clearCacheObject();
				this.ReportSourceDesigner.Report.FileName = createReportSourceDialog.ReportPath;
				this.OnReportSourceIDChanged();
				bool flag = true;
				goto IL_141;
				IL_133:
				flag = false;
				IL_141:
				result = flag;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00009BAC File Offset: 0x00008BAC
		private bool IsReportSourceIDValid(string newReportSourceID)
		{
			ISite site = this.ReportSourceBoundControl.Site;
			bool result;
			if (site != null)
			{
				INameCreationService nameCreationService = (INameCreationService)site.GetService(typeof(INameCreationService));
				if (nameCreationService != null)
				{
					try
					{
						nameCreationService.ValidateName(newReportSourceID);
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message, this.Designer.Component.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return false;
					}
					catch
					{
						MessageBox.Show("Non-CLS Exception", this.Designer.Component.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return false;
					}
					IContainer container = site.Container;
					if (container != null)
					{
						ComponentCollection components = container.Components;
						if (components != null)
						{
							if (components[newReportSourceID] != null)
							{
								MessageBox.Show(VSShellSys.GetString("IDS_DUPLICATE_ID"), this.Designer.Component.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
								return false;
							}
						}
					}
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00009CE0 File Offset: 0x00008CE0
		private CrystalReportSource CreateNewReportSource(string newReportSourceID, string reportSource)
		{
			CrystalReportSource crystalReportSource = new CrystalReportSource();
			crystalReportSource.Report.FileName = reportSource;
			System.Web.UI.Control control = crystalReportSource;
			if (control != null)
			{
				if (!this.IsReportSourceIDValid(newReportSourceID))
				{
					return null;
				}
				control.ID = newReportSourceID;
				ISite site = this.ReportSourceBoundControl.Site;
				if (site != null)
				{
					IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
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
								System.Web.UI.Control reportSourceBoundControl = this.ReportSourceBoundControl;
								string text = webFormsRootDesigner.AddControlToDocument(control, reportSourceBoundControl, ControlLocation.After);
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00009DF4 File Offset: 0x00008DF4
		protected bool IsDataBound
		{
			get
			{
				return this.Designer.DataBindings["ReportSource"] != null || !string.IsNullOrEmpty(this.Designer.ReportSourceID);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00009E34 File Offset: 0x00008E34
		protected bool IsPropertyBound(string propName)
		{
			return this.Designer.DataBindings[propName] != null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009E60 File Offset: 0x00008E60
		protected string GetProjectReportFileNameFromDataBinding(ProjectItem projItem, string sExpr)
		{
			string result;
			if (sExpr.Length == 0)
			{
				result = sExpr;
			}
			else if (sExpr.StartsWith(VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX))
			{
				int num = 0;
				int num2 = sExpr.IndexOf(VSReportSourceBoundDesignerHelper.REPORT_FILE_EXT);
				string sExpr2 = sExpr.Substring(num + VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX.Length, num2 - (num + VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_PREFIX.Length) + VSReportSourceBoundDesignerHelper.SERVER_REPORT_DATABIND_SUFFIX.Length + 2);
				result = DesignerUtils.MakeStringForDatabinding(projItem, sExpr2);
			}
			else
			{
				result = sExpr;
			}
			return result;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009EE4 File Offset: 0x00008EE4
		protected virtual void OnReportSourceChanged()
		{
			if (this.ReportSourceDesigner != null && string.IsNullOrEmpty(this.ReportSourceDesigner.Report.FileName))
			{
				this.Designer.UpdateDesignTimeHtml();
			}
			else
			{
				if (!this.IsInUserControl)
				{
					this.DisplayDesignTimePlaceHolder = true;
					this.Designer.UpdateDesignTimeHtml();
				}
				try
				{
					this.TryUsingDataBinding();
				}
				finally
				{
					this.DisplayDesignTimePlaceHolder = false;
				}
				this.Designer.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009F7C File Offset: 0x00008F7C
		protected virtual void OnReportSourceIDChanging()
		{
			this.DisconnectFromReportSource();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009F86 File Offset: 0x00008F86
		protected virtual void OnReportSourceIDChanged()
		{
			this.ConnectReportSource();
			this.OnReportSourceChanged();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009F97 File Offset: 0x00008F97
		private void handleDataSourceChanged(object sender, EventArgs e)
		{
			this.OnReportSourceChanged();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00009FA4 File Offset: 0x00008FA4
		private void WritePropertyToASPX(string propname, object propvalue)
		{
			if (!string.IsNullOrEmpty(propname))
			{
				IControlDesignerTag tag = this.Designer.Tag;
				if (tag != null)
				{
					tag.RemoveAttribute(propname);
					if (propvalue != null && !string.IsNullOrEmpty(propvalue.ToString()))
					{
						tag.SetAttribute(propname, propvalue.ToString());
					}
				}
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000A004 File Offset: 0x00009004
		protected virtual void ConnectReportSource()
		{
			if (this.ReportSourceDesigner != null)
			{
				this.ReportSourceDesigner.DataSourceChanged += this.handleDataSourceChanged;
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000A03C File Offset: 0x0000903C
		protected virtual void DisconnectFromReportSource()
		{
			if (this.ReportSourceDesigner != null)
			{
				this.ReportSourceDesigner.DataSourceChanged -= this.handleDataSourceChanged;
			}
		}

		// Token: 0x04000153 RID: 339
		private const string REPORT_SOURCE = "ReportSource";

		// Token: 0x04000154 RID: 340
		public const char BACKSLASH_CHAR = '\\';

		// Token: 0x04000155 RID: 341
		private bool m_bDisplayPlaceHolder = false;

		// Token: 0x04000156 RID: 342
		private static readonly string REPORT_SOURCE_ID = "ReportSourceID";

		// Token: 0x04000157 RID: 343
		private static readonly string NEW_REPORT_SOURCE_ID = VSShellSys.GetString("ID_NEW_REPORTSOURCE");

		// Token: 0x04000158 RID: 344
		private static readonly string NO_REPORT_SOURCE_ID = VSShellSys.GetString("ID_NONE");

		// Token: 0x04000159 RID: 345
		private static readonly string SERVER_REPORT_DATABIND_PREFIX = "HttpContext.Current.Server.MapPath( ";

		// Token: 0x0400015A RID: 346
		private static readonly string SERVER_REPORT_DATABIND_SUFFIX = " )";

		// Token: 0x0400015B RID: 347
		private static readonly string REPORT_FILE_EXT = ".rpt";

		// Token: 0x0400015C RID: 348
		private string m_rsID = string.Empty;

		// Token: 0x0400015D RID: 349
		private CrystalReportSource m_rs = null;

		// Token: 0x0400015E RID: 350
		private ReportSourceDesigner m_rsDesigner = null;

		// Token: 0x0400015F RID: 351
		private ReportSourceBoundActionList m_actionList = null;
	}
}
