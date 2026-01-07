using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004E RID: 78
	public class GroupEditor : UITypeEditor
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00021004 File Offset: 0x0001F204
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					GroupsDesigner groupsDesigner = new GroupsDesigner();
					groupsDesigner.ExplorerBar = (ExplorerBar)context.Instance;
					this.a.ShowDialog(groupsDesigner);
					IComponentChangeService componentChangeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒰᓛᓘᓞᓙᓜ")];
						componentChangeService.OnComponentChanging(context.Instance, member);
						componentChangeService.OnComponentChanged(context.Instance, member, null, ((ExplorerBar)context.Instance).Groups);
					}
				}
			}
			return value;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000210CA File Offset: 0x0001F2CA
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x040002B4 RID: 692
		private IWindowsFormsEditorService a;
	}
}
