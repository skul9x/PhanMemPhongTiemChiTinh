using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000054 RID: 84
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FilterConditionEditor : UITypeEditor
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x000313EC File Offset: 0x0002F5EC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)value;
				if (timeLineFilterCondition != null)
				{
					timeLineFilterCondition = (TimeLineFilterCondition)timeLineFilterCondition.Clone();
				}
				JNSAD jnsad = new JNSAD();
				jnsad.a(timeLineFilterCondition);
				if (context.Instance is TimeLineStoredFilter)
				{
					jnsad.a(((TimeLineStoredFilter)context.Instance).TimeLine.ar());
				}
				else if (context.Instance is TimeLineGroupHeaderTotal)
				{
					jnsad.a(((TimeLineGroupHeaderTotal)context.Instance).TimeLine.ar());
				}
				else if (context.Instance is TimeLineFormatCondition)
				{
					jnsad.a(((TimeLineFormatCondition)context.Instance).TimeLine.ar());
				}
				else
				{
					jnsad.a(((TimeLine)context.Instance).ar());
				}
				jnsad.Text = context.PropertyDescriptor.Name;
				jnsad.ShowDialog();
				if (jnsad.DialogResult == DialogResult.OK)
				{
					value = jnsad.a();
				}
			}
			return value;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x000314F1 File Offset: 0x0002F6F1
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
