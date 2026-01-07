using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000097 RID: 151
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class RecurrencePatternEditor : UITypeEditor
	{
		// Token: 0x06000D5C RID: 3420 RVA: 0x000625CC File Offset: 0x000607CC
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

		// Token: 0x06000D5D RID: 3421 RVA: 0x0006260D File Offset: 0x0006080D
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
