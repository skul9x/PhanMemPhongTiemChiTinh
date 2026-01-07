using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000023 RID: 35
	public class VSReportViewerDesignerHelper : VSReportSourceBoundDesignerHelper
	{
		// Token: 0x0600013C RID: 316 RVA: 0x0000A0C7 File Offset: 0x000090C7
		public VSReportViewerDesignerHelper(ControlDesigner designer) : base(designer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000A0DC File Offset: 0x000090DC
		protected ReportViewerDesigner ReportViewerDesigner
		{
			get
			{
				return this.m_designer as ReportViewerDesigner;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000A0FC File Offset: 0x000090FC
		protected CrystalReportViewer Viewer
		{
			get
			{
				CrystalReportViewer result;
				if (this.ReportViewerDesigner != null && this.ReportViewerDesigner.Component is CrystalReportViewer)
				{
					result = (CrystalReportViewer)this.ReportViewerDesigner.Component;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000A148 File Offset: 0x00009148
		public override void Initialize()
		{
			base.Initialize();
			if (this.Viewer != null)
			{
				this.Viewer.DesignTime = true;
				this.Viewer.DesignTimeWebFormPhysicalPath = base.GetWebFormPhysicalPath();
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000A18C File Offset: 0x0000918C
		public override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["BackColor"];
			if (propertyDescriptor != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BindableAttribute.No,
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["BackColor"] = TypeDescriptor.CreateProperty(base.GetType(), "BackColor", typeof(Color), attributes);
			}
			PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)properties["CssClass"];
			if (propertyDescriptor2 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["CssClass"] = TypeDescriptor.CreateProperty(base.GetType(), "CssClass", typeof(string), attributes);
			}
			PropertyDescriptor propertyDescriptor3 = (PropertyDescriptor)properties["Font"];
			if (propertyDescriptor3 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					NotifyParentPropertyAttribute.No,
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["Font"] = TypeDescriptor.CreateProperty(base.GetType(), "Font", typeof(FontInfo), attributes);
			}
			PropertyDescriptor propertyDescriptor4 = (PropertyDescriptor)properties["ForeColor"];
			if (propertyDescriptor4 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BindableAttribute.No,
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["ForeColor"] = TypeDescriptor.CreateProperty(base.GetType(), "ForeColor", typeof(Color), attributes);
			}
			PropertyDescriptor propertyDescriptor5 = (PropertyDescriptor)properties["Enabled"];
			if (propertyDescriptor5 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BindableAttribute.No,
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["Enabled"] = TypeDescriptor.CreateProperty(base.GetType(), "Enabled", typeof(bool), attributes);
			}
			PropertyDescriptor propertyDescriptor6 = (PropertyDescriptor)properties["MaintainState"];
			if (propertyDescriptor6 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["MaintainState"] = TypeDescriptor.CreateProperty(base.GetType(), "MaintainState", typeof(bool), attributes);
			}
			PropertyDescriptor propertyDescriptor7 = (PropertyDescriptor)properties["EnableViewState"];
			if (propertyDescriptor7 != null)
			{
				Attribute[] attributes = new Attribute[]
				{
					BrowsableAttribute.No,
					DesignerSerializationVisibilityAttribute.Hidden
				};
				properties["EnableViewState"] = TypeDescriptor.CreateProperty(base.GetType(), "EnableViewState", typeof(bool), attributes);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000A447 File Offset: 0x00009447
		protected override void GetDesignTimeHtml(HtmlTextWriter htmlTextWriter)
		{
			this.Viewer.DesignTimeRender(htmlTextWriter);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000A458 File Offset: 0x00009458
		protected void handleSeparatePagesChange()
		{
			if (!this.Viewer.SeparatePages)
			{
				this.Viewer.BorderStyle = BorderStyle.NotSet;
				IControlDesignerTag tag = this.ReportViewerDesigner.Tag;
				if (tag != null)
				{
					tag.RemoveAttribute("BorderStyle");
					tag.RemoveAttribute("BorderWidth");
					tag.RemoveAttribute("BorderColor");
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000A4C0 File Offset: 0x000094C0
		protected internal override void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			base.OnComponentChanged(sender, ce);
			if (ce.Member != null)
			{
				if (ce.Member.Name == "SeparatePages")
				{
					this.handleSeparatePagesChange();
					this.UpdateDesignView();
				}
				else if (ce.Member.Name == "GroupTreeStyle")
				{
					if (ce.Component is CrystalReportViewer)
					{
						CrystalReportViewer crystalReportViewer = (CrystalReportViewer)ce.Component;
						crystalReportViewer.RefreshReport();
					}
					this.UpdateDesignView();
				}
				else if (ce.Member.Name == "ClientTarget" || ce.Member.Name == "BestFitPage" || ce.Member.Name == "ZoomFactor")
				{
					this.UpdateDesignView();
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000A5C4 File Offset: 0x000095C4
		protected override void UpdateDesignView()
		{
			if (this.Viewer.BestFitPage)
			{
				IControlDesignerTag tag = this.ReportViewerDesigner.Tag;
				if (tag != null)
				{
					tag.RemoveAttribute("Width");
					if (!this.Viewer.Width.IsEmpty)
					{
						tag.SetAttribute("Width", this.Viewer.Width.ToString());
					}
					tag.RemoveAttribute("Height");
					if (!this.Viewer.Height.IsEmpty)
					{
						tag.SetAttribute("Height", this.Viewer.Height.ToString());
					}
				}
			}
			base.UpdateDesignView();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000A69C File Offset: 0x0000969C
		public override DesignerVerbCollection GetDesignerVerbs()
		{
			return new DesignerVerbCollection();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000A6B8 File Offset: 0x000096B8
		public override DesignerVerbCollection GetActionVerbs()
		{
			return new DesignerVerbCollection();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000A6D4 File Offset: 0x000096D4
		private void OnToggleGroupTree(object sender, EventArgs e)
		{
			this.Viewer.DisplayGroupTree = !this.Viewer.DisplayGroupTree;
			base.RaiseComponentChanged();
			if (base.IsDataBound)
			{
				this.UpdateDesignView();
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000A718 File Offset: 0x00009718
		private void OnToggleToolbar(object sender, EventArgs e)
		{
			this.Viewer.DisplayToolbar = !this.Viewer.DisplayToolbar;
			base.RaiseComponentChanged();
			if (base.IsDataBound)
			{
				this.UpdateDesignView();
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000A75C File Offset: 0x0000975C
		private void OnToggleSeparatePages(object sender, EventArgs e)
		{
			this.Viewer.SeparatePages = !this.Viewer.SeparatePages;
			base.RaiseComponentChanged();
			if (base.IsDataBound)
			{
				this.UpdateDesignView();
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000A7A0 File Offset: 0x000097A0
		private void OnToggleBestFitPage(object sender, EventArgs e)
		{
			this.Viewer.BestFitPage = !this.Viewer.BestFitPage;
			base.RaiseComponentChanged();
			if (base.IsDataBound)
			{
				this.UpdateDesignView();
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000A7E4 File Offset: 0x000097E4
		public override DesignerActionListCollection GetActionLists()
		{
			DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
			if (this.m_actionList == null)
			{
				this.m_actionList = new ReportViewerActionList(this);
			}
			designerActionListCollection.AddRange(base.GetActionLists());
			designerActionListCollection.Add(this.m_actionList);
			return designerActionListCollection;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000A838 File Offset: 0x00009838
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000A858 File Offset: 0x00009858
		public bool EnableToolbar
		{
			get
			{
				return this.Viewer.DisplayToolbar;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["DisplayToolbar"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000A89C File Offset: 0x0000989C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000A8BC File Offset: 0x000098BC
		public bool EnableGroupTree
		{
			get
			{
				return this.Viewer.DisplayGroupTree;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["DisplayGroupTree"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000A900 File Offset: 0x00009900
		// (set) Token: 0x06000151 RID: 337 RVA: 0x0000A920 File Offset: 0x00009920
		public bool EnableReportView
		{
			get
			{
				return this.Viewer.DisplayPage;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["DisplayPage"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000A964 File Offset: 0x00009964
		// (set) Token: 0x06000153 RID: 339 RVA: 0x0000A984 File Offset: 0x00009984
		public bool EnableDatabaseLogonPrompt
		{
			get
			{
				return this.Viewer.EnableDatabaseLogonPrompt;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["EnableDatabaseLogonPrompt"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000A9C8 File Offset: 0x000099C8
		// (set) Token: 0x06000155 RID: 341 RVA: 0x0000A9E8 File Offset: 0x000099E8
		public bool EnableParameterPrompt
		{
			get
			{
				return this.Viewer.EnableParameterPrompt;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["EnableParameterPrompt"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000AA2C File Offset: 0x00009A2C
		// (set) Token: 0x06000157 RID: 343 RVA: 0x0000AA4C File Offset: 0x00009A4C
		public bool ReuseParameterValuesOnRefresh
		{
			get
			{
				return this.Viewer.ReuseParameterValuesOnRefresh;
			}
			set
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Designer.Component)["ReuseParameterValuesOnRefresh"];
				propertyDescriptor.SetValue(base.Designer.Component, value);
			}
		}

		// Token: 0x04000160 RID: 352
		private const string REPORT_SOURCE = "ReportSource";

		// Token: 0x04000161 RID: 353
		private ReportViewerActionList m_actionList = null;
	}
}
