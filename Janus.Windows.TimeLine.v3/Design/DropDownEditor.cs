using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000CF RID: 207
	public class DropDownEditor : UITypeEditor
	{
		// Token: 0x06000C48 RID: 3144 RVA: 0x000499CC File Offset: 0x00047BCC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					DropDownDesigner dropDownDesigner = new DropDownDesigner();
					dropDownDesigner.Calendar = ((TimeLine)context.Instance).DropDownCalendar;
					this.a.ShowDialog(dropDownDesigner);
					IComponentChangeService componentChangeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛ")];
						componentChangeService.OnComponentChanging(context.Instance, member);
						componentChangeService.OnComponentChanged(context.Instance, member, null, ((TimeLine)context.Instance).DropDownCalendar);
					}
				}
			}
			return value;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00049A9A File Offset: 0x00047C9A
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x040005CE RID: 1486
		private IWindowsFormsEditorService a;
	}
}
