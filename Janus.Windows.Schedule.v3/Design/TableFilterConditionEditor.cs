using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000096 RID: 150
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class TableFilterConditionEditor : UITypeEditor
	{
		// Token: 0x06000D57 RID: 3415 RVA: 0x00062348 File Offset: 0x00060548
		private void a(Schedule A_1, IFilterCondition A_2, ListBox A_3)
		{
			A_3.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			A_3.Items.Add(new ON(new object(), global::a.a("ᒬᓞᓜᓝᓘᓖᒗᒗᒗ")));
			if (A_1.FilterCondition is ScheduleFilterCondition)
			{
				A_3.SelectedIndex = 1;
			}
			else if (A_1.FilterCondition == null)
			{
				A_3.SelectedIndex = 0;
			}
			foreach (object obj in A_1.StoredFilters)
			{
				ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)obj;
				A_3.Items.Add(new ON(scheduleStoredFilter, string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1.StoredFilters.IndexOf(scheduleStoredFilter),
					global::a.a("ᓆᒉᒖᒉᒐ"),
					scheduleStoredFilter.Key,
					global::a.a("ᒐ")
				})));
				if (A_1.FilterCondition == scheduleStoredFilter)
				{
					A_3.SelectedIndex = A_3.Items.Count - 1;
				}
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00062488 File Offset: 0x00060688
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					Schedule schedule = (Schedule)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(schedule, schedule.FilterCondition, listBox);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedIndex == 1)
					{
						JNSBB jnsbb = new JNSBB();
						jnsbb.Text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
						jnsbb.a(schedule);
						if (schedule.FilterCondition is ScheduleFilterCondition)
						{
							jnsbb.a((ScheduleFilterCondition)((ScheduleFilterCondition)schedule.FilterCondition).Clone());
						}
						else
						{
							jnsbb.a(new ScheduleFilterCondition());
						}
						if (this.a.ShowDialog(jnsbb) == DialogResult.OK)
						{
							value = jnsbb.a();
						}
					}
					else
					{
						value = ((ON)listBox.SelectedItem).Object;
					}
				}
			}
			return value;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00062597 File Offset: 0x00060797
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000625AD File Offset: 0x000607AD
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000620 RID: 1568
		private IWindowsFormsEditorService a;
	}
}
