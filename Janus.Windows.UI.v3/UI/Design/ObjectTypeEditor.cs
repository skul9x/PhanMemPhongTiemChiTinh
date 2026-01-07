using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200012E RID: 302
	public class ObjectTypeEditor : UITypeEditor
	{
		// Token: 0x06001C8E RID: 7310 RVA: 0x000B58FC File Offset: 0x000B3AFC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ObjectTypeDialog objectTypeDialog = new ObjectTypeDialog();
					objectTypeDialog.Value = value;
					if (this.a.ShowDialog(objectTypeDialog) == DialogResult.OK)
					{
						value = objectTypeDialog.Value;
					}
				}
			}
			return value;
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000B595F File Offset: 0x000B3B5F
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000BF3 RID: 3059
		private IWindowsFormsEditorService a;
	}
}
