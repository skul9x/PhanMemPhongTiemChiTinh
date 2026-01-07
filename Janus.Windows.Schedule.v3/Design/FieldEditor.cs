using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000095 RID: 149
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FieldEditor : UITypeEditor
	{
		// Token: 0x06000D52 RID: 3410 RVA: 0x00062124 File Offset: 0x00060324
		private void a(Schedule A_1, ScheduleField A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			foreach (object obj in A_1.Fields)
			{
				ScheduleField scheduleField = (ScheduleField)obj;
				A_3.Items.Add(new ON(scheduleField, string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					scheduleField.a,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					scheduleField.Key,
					global::a.a("ᒐ")
				})));
				if (scheduleField == A_2)
				{
					num = A_3.Items.Count - 1;
				}
			}
			if (A_4)
			{
				A_3.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			}
			if (num == -1)
			{
				if (A_4)
				{
					A_3.SelectedIndex = A_3.Items.Count - 1;
				}
			}
			else
			{
				A_3.SelectedIndex = num;
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00062238 File Offset: 0x00060438
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					bool a_ = false;
					if (!(context.Instance is ScheduleFormatCondition))
					{
						return value;
					}
					if (context.PropertyDescriptor.Name == global::a.a("ᒽᓊᓛᓐᓎᓝᒯᓒᓎᓕᓍ"))
					{
						a_ = true;
					}
					Schedule schedule = ((ScheduleFormatCondition)context.Instance).Schedule;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(schedule, (ScheduleField)value, listBox, a_);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedItem != null)
					{
						return ((ON)listBox.SelectedItem).Object;
					}
					return null;
				}
			}
			return value;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00062315 File Offset: 0x00060515
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0006232B File Offset: 0x0006052B
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400061F RID: 1567
		private IWindowsFormsEditorService a;
	}
}
