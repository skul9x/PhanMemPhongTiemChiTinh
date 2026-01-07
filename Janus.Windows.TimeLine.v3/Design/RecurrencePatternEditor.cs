using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000BF RID: 191
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class RecurrencePatternEditor : UITypeEditor
	{
		// Token: 0x06000C07 RID: 3079 RVA: 0x00048598 File Offset: 0x00046798
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				WorkingHourRecurrencePattern a_ = value as WorkingHourRecurrencePattern;
				RecurrenceForm recurrenceForm = new RecurrenceForm();
				recurrenceForm.b(a_);
				if (recurrenceForm.DialogResult == DialogResult.OK)
				{
					value = recurrenceForm.b();
				}
			}
			return value;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000485D9 File Offset: 0x000467D9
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
