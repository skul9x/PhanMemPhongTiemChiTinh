using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C6 RID: 454
	public class ObjectTypeEditor : UITypeEditor
	{
		// Token: 0x06001C99 RID: 7321 RVA: 0x000AACD4 File Offset: 0x000A8ED4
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

		// Token: 0x06001C9A RID: 7322 RVA: 0x000AAD37 File Offset: 0x000A8F37
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000C82 RID: 3202
		private IWindowsFormsEditorService a;
	}
}
