using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000091 RID: 145
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FilterConditionEditor : UITypeEditor
	{
		// Token: 0x06000D3D RID: 3389 RVA: 0x00061A64 File Offset: 0x0005FC64
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)value;
				if (scheduleFilterCondition != null)
				{
					scheduleFilterCondition = (ScheduleFilterCondition)scheduleFilterCondition.Clone();
				}
				JNSBB jnsbb = new JNSBB();
				jnsbb.a(scheduleFilterCondition);
				jnsbb.a((JNSP)context.Instance);
				jnsbb.Text = context.PropertyDescriptor.Name;
				jnsbb.ShowDialog();
				if (jnsbb.DialogResult == DialogResult.OK)
				{
					value = jnsbb.a();
				}
			}
			return value;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00061ADD File Offset: 0x0005FCDD
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}
	}
}
