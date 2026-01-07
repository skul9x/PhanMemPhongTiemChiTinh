using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.Design;
using CrystalDecisions.ReportSource;
using EnvDTE;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000021 RID: 33
	public class ReportSourceDesignerBase : ControlDesigner
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000082A0 File Offset: 0x000072A0
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["ReportSource"];
			if (propertyDescriptor != null)
			{
				System.ComponentModel.AttributeCollection attributes = propertyDescriptor.Attributes;
				Attribute[] array = new Attribute[attributes.Count + 1];
				attributes.CopyTo(array, 0);
				array[attributes.Count] = new EditorAttribute(typeof(ReportSourceEditor), typeof(UITypeEditor));
				propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), "ReportSource", typeof(string), array);
				properties["ReportSource"] = propertyDescriptor;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000833C File Offset: 0x0000733C
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00008394 File Offset: 0x00007394
		public virtual string ReportSource
		{
			get
			{
				DataBinding dataBinding = base.DataBindings["ReportSource"];
				string result;
				if (dataBinding != null)
				{
					ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
					result = DesignerUtils.MakeStringForDatabinding(projItem, dataBinding.Expression);
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				if (value == null || value.Trim().Length == 0)
				{
					base.DataBindings.Remove("ReportSource");
				}
				else
				{
					DataBinding dataBinding = base.DataBindings["ReportSource"];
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
					base.DataBindings.Add(dataBinding);
				}
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000844C File Offset: 0x0000744C
		protected object CreateDataBindExpression(object obj)
		{
			try
			{
				if (!(obj is string))
				{
					return obj;
				}
				string text = (string)obj;
				ISite site = base.Component.Site;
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
							obj2 = text2;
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

		// Token: 0x06000103 RID: 259 RVA: 0x00008520 File Offset: 0x00007520
		protected virtual string GetWebFormPhysicalPath()
		{
			string result = string.Empty;
			if (base.Component.Site != null)
			{
				ProjectItem projectItem = (ProjectItem)base.Component.Site.GetService(typeof(ProjectItem));
				string text = projectItem.get_FileNames(1);
				int length = text.LastIndexOf('\\');
				result = text.Substring(0, length);
			}
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000858C File Offset: 0x0000758C
		protected object GetDataBindingObject(string expr)
		{
			object obj = null;
			ISite site = base.Component.Site;
			if (site != null)
			{
				IContainer container = (IContainer)site.GetService(typeof(IContainer));
				if (container != null)
				{
					obj = container.Components[expr];
					if (obj == null)
					{
						ProjectItem projItem = (ProjectItem)this.GetService(typeof(ProjectItem));
						obj = DesignerUtils.MakeStringForDatabinding(projItem, expr);
					}
				}
			}
			return obj;
		}

		// Token: 0x04000151 RID: 337
		private const string REPORT_SOURCE = "ReportSource";

		// Token: 0x04000152 RID: 338
		public const char BACKSLASH_CHAR = '\\';
	}
}
