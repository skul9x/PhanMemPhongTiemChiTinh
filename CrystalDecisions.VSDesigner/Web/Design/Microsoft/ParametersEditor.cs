using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000035 RID: 53
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ParametersEditor : UITypeEditor
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0001213C File Offset: 0x0001113C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					ParameterCollection parameterCollection = value as ParameterCollection;
					if (parameterCollection == null)
					{
						parameterCollection = new ParameterCollection();
					}
					string rptPath = null;
					if (context != null && context.Instance is Report)
					{
						rptPath = ((Report)context.Instance).FileName;
						rptPath = DesignerUtils.GetPhysicalReportPath(provider, rptPath);
					}
					ParameterCollectionEditForm dialog = new ParameterCollectionEditForm(provider, rptPath, parameterCollection);
					if (windowsFormsEditorService.ShowDialog(dialog) == DialogResult.OK)
					{
						if (context != null)
						{
							context.OnComponentChanged();
						}
						return parameterCollection;
					}
				}
			}
			return value;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001220C File Offset: 0x0001120C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			UITypeEditorEditStyle result;
			if (context != null && context.Instance != null)
			{
				result = UITypeEditorEditStyle.Modal;
			}
			else
			{
				result = base.GetEditStyle(context);
			}
			return result;
		}
	}
}
