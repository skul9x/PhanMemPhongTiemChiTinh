using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000063 RID: 99
	public class GroupEditor : UITypeEditor
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x00023794 File Offset: 0x00021994
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					GroupsDesigner groupsDesigner = new GroupsDesigner();
					groupsDesigner.ButtonBar = (ButtonBar)context.Instance;
					this.a.ShowDialog(groupsDesigner);
					IComponentChangeService componentChangeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒰᓛᓘᓞᓙᓜ")];
						componentChangeService.OnComponentChanging(context.Instance, member);
						componentChangeService.OnComponentChanged(context.Instance, member, null, ((ButtonBar)context.Instance).Groups);
					}
				}
			}
			return value;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0002385A File Offset: 0x00021A5A
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x040002EB RID: 747
		private IWindowsFormsEditorService a;
	}
}
