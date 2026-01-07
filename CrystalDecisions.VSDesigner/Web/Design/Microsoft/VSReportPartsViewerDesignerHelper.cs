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
	// Token: 0x02000024 RID: 36
	public class VSReportPartsViewerDesignerHelper : VSReportSourceBoundDesignerHelper
	{
		// Token: 0x06000158 RID: 344 RVA: 0x0000AA8D File Offset: 0x00009A8D
		public VSReportPartsViewerDesignerHelper(ControlDesigner designer) : base(designer)
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000AA9C File Offset: 0x00009A9C
		protected ReportPartsViewerDesigner ReportPartsViewerDesigner
		{
			get
			{
				return this.m_designer as ReportPartsViewerDesigner;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000AABC File Offset: 0x00009ABC
		protected CrystalReportPartsViewer Viewer
		{
			get
			{
				CrystalReportPartsViewer result;
				if (this.ReportPartsViewerDesigner != null && this.ReportPartsViewerDesigner.Component is CrystalReportPartsViewer)
				{
					result = (CrystalReportPartsViewer)this.ReportPartsViewerDesigner.Component;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000AB08 File Offset: 0x00009B08
		public override void Initialize()
		{
			base.Initialize();
			if (this.Viewer != null)
			{
				this.Viewer.DesignTime = true;
				this.Viewer.DesignTimeWebFormPhysicalPath = base.GetWebFormPhysicalPath();
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000AB4C File Offset: 0x00009B4C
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

		// Token: 0x0600015D RID: 349 RVA: 0x0000AE07 File Offset: 0x00009E07
		protected override void GetDesignTimeHtml(HtmlTextWriter htmlTextWriter)
		{
			this.Viewer.DesignTimeRender(htmlTextWriter);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000AE18 File Offset: 0x00009E18
		protected internal override void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			base.OnComponentChanged(sender, ce);
			if (ce.Member != null)
			{
				if (ce.Member.Name == "ReportTitle")
				{
					if (this.Viewer.IsDisplayTitle)
					{
						this.UpdateDesignView();
					}
				}
				else if (ce.Member.Name == "ClientTarget" || ce.Member.Name == "BatchSize" || ce.Member.Name == "RotateSections" || ce.Member.Name == "HasBorder" || ce.Member.Name == "PersistLayout" || ce.Member.Name == "IsDisplayHeadings" || ce.Member.Name == "IsDisplayTitle" || ce.Member.Name == "EnableDrillDown" || ce.Member.Name == "HasPageNavigationLinks" || ce.Member.Name == "ZoomFactor")
				{
					this.UpdateDesignView();
				}
			}
		}

		// Token: 0x04000162 RID: 354
		private const string REPORT_SOURCE = "ReportSource";
	}
}
