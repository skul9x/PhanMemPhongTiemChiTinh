using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000183 RID: 387
	public class TabPagesEditor : UITypeEditor
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x000C30C8 File Offset: 0x000C12C8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
					JNSAU dialog = new JNSAU((UITab)context.Instance);
					if (this.a.ShowDialog(dialog) == DialogResult.OK)
					{
						context.OnComponentChanging();
						context.OnComponentChanged();
					}
				}
			}
			return value;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000C3154 File Offset: 0x000C1354
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000D86 RID: 3462
		private IWindowsFormsEditorService a;
	}
}
