using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000033 RID: 51
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class DataSourcesEditor : UITypeEditor
	{
		// Token: 0x06000212 RID: 530 RVA: 0x0001047C File Offset: 0x0000F47C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					DataSources dataSources = value as DataSources;
					if (dataSources == null)
					{
						dataSources = new DataSources();
					}
					string rptPath = null;
					if (context != null && context.Instance is Report)
					{
						rptPath = ((Report)context.Instance).FileName;
						rptPath = DesignerUtils.GetPhysicalReportPath(provider, rptPath);
					}
					DataSourceCollectionEditForm dialog = new DataSourceCollectionEditForm(provider, rptPath, dataSources);
					if (windowsFormsEditorService.ShowDialog(dialog) == DialogResult.OK)
					{
						if (context != null)
						{
							context.OnComponentChanged();
						}
						return dataSources;
					}
				}
			}
			return value;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0001054C File Offset: 0x0000F54C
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
