using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000D5 RID: 213
	public class ControlsEditor : UITypeEditor
	{
		// Token: 0x06000F17 RID: 3863 RVA: 0x0006648C File Offset: 0x0006468C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					Ribbon ribbon = ((RibbonContextualTab)context.Instance).Ribbon;
					IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
					DesignerTransaction designerTransaction = null;
					if (designerHost != null)
					{
						designerTransaction = designerHost.CreateTransaction(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜ"));
					}
					JNSV dialog = new JNSV((RibbonContextualTab)context.Instance);
					if (this.a.ShowDialog(dialog) == DialogResult.OK)
					{
						if (designerTransaction != null)
						{
							designerTransaction.Commit();
						}
					}
					else if (designerTransaction != null)
					{
						designerTransaction.Cancel();
					}
				}
			}
			return value;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00066545 File Offset: 0x00064745
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000806 RID: 2054
		private IWindowsFormsEditorService a;
	}
}
