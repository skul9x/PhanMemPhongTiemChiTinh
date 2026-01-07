using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000032 RID: 50
	public class DropDownEditor : UITypeEditor
	{
		// Token: 0x06000396 RID: 918 RVA: 0x000134D8 File Offset: 0x000116D8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					DropDownDesigner dropDownDesigner = new DropDownDesigner();
					dropDownDesigner.Calendar = ((CalendarCombo)context.Instance).DropDownCalendar;
					this.a.ShowDialog(dropDownDesigner);
					IComponentChangeService componentChangeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛ")];
						componentChangeService.OnComponentChanging(context.Instance, member);
						componentChangeService.OnComponentChanged(context.Instance, member, null, ((CalendarCombo)context.Instance).DropDownCalendar);
					}
				}
			}
			return value;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000135A6 File Offset: 0x000117A6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0400019D RID: 413
		private IWindowsFormsEditorService a;
	}
}
