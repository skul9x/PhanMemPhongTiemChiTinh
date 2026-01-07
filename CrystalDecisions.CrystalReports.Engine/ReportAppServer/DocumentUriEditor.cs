using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared.Interop;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200007C RID: 124
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DocumentUriEditor : UITypeEditor
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x00018DCC File Offset: 0x00017DCC
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.openFileDialog == null)
					{
						this.openFileDialog = new CrystalOpenFileDialog();
						this.InitializeDialog(this.openFileDialog);
					}
					if (value is string)
					{
						this.openFileDialog.FileName = (string)value;
					}
					if (this.openFileDialog.ShowDialog() == DialogResult.OK)
					{
						value = this.openFileDialog.FileName;
					}
				}
			}
			return value;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00018E80 File Offset: 0x00017E80
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00018E94 File Offset: 0x00017E94
		protected virtual void InitializeDialog(CrystalOpenFileDialog openFileDialog)
		{
			openFileDialog.Filter = CREngineRes.GetString("IDS_DOCURIEDITOR_FILTER");
			openFileDialog.FilterIndex = 1;
			openFileDialog.Title = CREngineRes.GetString("IDS_OPENFILEDIALOG_TITLE");
			openFileDialog.CheckPathExists = false;
			openFileDialog.CheckFileExists = false;
			openFileDialog.ValidateNames = false;
		}

		// Token: 0x040003FE RID: 1022
		private CrystalOpenFileDialog openFileDialog;
	}
}
