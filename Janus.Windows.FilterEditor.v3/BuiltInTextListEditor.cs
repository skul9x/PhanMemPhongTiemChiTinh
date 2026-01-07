using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000018 RID: 24
	public class BuiltInTextListEditor : UITypeEditor
	{
		// Token: 0x06000130 RID: 304 RVA: 0x000085D0 File Offset: 0x000067D0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					BuiltInTextEditor dialog = new BuiltInTextEditor(((FilterEditor)context.Instance).BuiltInTextList);
					DialogResult dialogResult = this.a.ShowDialog(dialog);
					if (dialogResult == DialogResult.OK)
					{
						IComponentChangeService componentChangeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
						if (componentChangeService != null)
						{
							PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜᒭᓊᓝᓊ")];
							componentChangeService.OnComponentChanging(context.Instance, member);
							componentChangeService.OnComponentChanged(context.Instance, member, global::a.a(""), ((FilterEditor)context.Instance).BuiltInTextsData);
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000086A5 File Offset: 0x000068A5
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0400009F RID: 159
		private IWindowsFormsEditorService a;
	}
}
