using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms.Design;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000016 RID: 22
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ReportSourceEditor : UITypeEditor
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x0000630C File Offset: 0x0000530C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.edSvc = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.edSvc != null)
				{
					ReportSourceTreeView reportSourceTreeView = new ReportSourceTreeView(context);
					reportSourceTreeView.ReportSourceChanged += this.ReportSourceChanged;
					reportSourceTreeView.AdjustSizeToFitNodes();
					this.edSvc.DropDownControl(reportSourceTreeView);
					if (reportSourceTreeView.SelectedNode != null)
					{
						value = reportSourceTreeView.SelectedNode.Tag;
					}
				}
			}
			return value;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000063AC File Offset: 0x000053AC
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			UITypeEditorEditStyle result;
			if (context != null && context.Instance != null)
			{
				result = UITypeEditorEditStyle.DropDown;
			}
			else
			{
				result = base.GetEditStyle(context);
			}
			return result;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000063E0 File Offset: 0x000053E0
		private void ReportSourceChanged(object sender, EventArgs e)
		{
			if (this.edSvc != null)
			{
				this.edSvc.CloseDropDown();
			}
		}

		// Token: 0x0400004C RID: 76
		private IWindowsFormsEditorService edSvc = null;
	}
}
