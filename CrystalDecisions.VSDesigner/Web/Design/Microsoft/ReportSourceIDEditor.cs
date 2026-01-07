using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms.Design;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x0200002A RID: 42
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ReportSourceIDEditor : UITypeEditor
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0000C4D4 File Offset: 0x0000B4D4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object currentValue)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					ReportSourceIDListBox reportSourceIDListBox = new ReportSourceIDListBox(this, context, windowsFormsEditorService);
					reportSourceIDListBox.ReportSourceID = (string)currentValue;
					windowsFormsEditorService.DropDownControl(reportSourceIDListBox);
					currentValue = reportSourceIDListBox.ReportSourceID;
					reportSourceIDListBox.Dispose();
				}
			}
			return currentValue;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000C540 File Offset: 0x0000B540
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}
	}
}
