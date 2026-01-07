using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x02000090 RID: 144
	[ToolboxItem(false)]
	public class CollectionPage : UserControl, JNSF
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x00042075 File Offset: 0x00040275
		internal CollectionPage()
		{
			this.A();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00042097 File Offset: 0x00040297
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x000420B6 File Offset: 0x000402B6
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x000420BE File Offset: 0x000402BE
		object JNSF.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!(value is ICollection))
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = (ICollection)value;
					this.a();
				}
			}
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000420EC File Offset: 0x000402EC
		private void a()
		{
			if (this.a == null)
			{
				this.a = CollectionPage.CollectionType.None;
			}
			else if (this.a is TimeLineFieldCollection)
			{
				this.a = CollectionPage.CollectionType.Fields;
			}
			else if (this.a is TimeLineFormatConditionCollection)
			{
				this.a = CollectionPage.CollectionType.FormatConditions;
			}
			else if (this.a is TimeLineGroupCollection)
			{
				this.a = CollectionPage.CollectionType.Groups;
			}
			else if (this.a is TimeLineGroupHeaderTotalCollection)
			{
				this.a = CollectionPage.CollectionType.GroupHeaderTotals;
			}
			else if (this.a is TimeLineStoredFilterCollection)
			{
				this.a = CollectionPage.CollectionType.StoredFilters;
			}
			else if (this.a is TimeLineHourRangeCollection)
			{
				this.a = CollectionPage.CollectionType.HourRangeCollection;
			}
			else if (this.a is WorkingHourExceptionCollection)
			{
				this.a = CollectionPage.CollectionType.WorkingDaysException;
			}
			this.a = new ArrayList(this.a.Count);
			foreach (object value in this.a)
			{
				this.a.Add(value);
			}
			this.b();
			if (this.a.Items.Count > 0)
			{
				this.a.SelectedIndex = 0;
			}
			this.n();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00042238 File Offset: 0x00040438
		private void b()
		{
			this.a.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Items.Add(new ObjectName(this.a[i], this.a(i, this.a[i])));
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000422A0 File Offset: 0x000404A0
		private string a(int A_1, object A_2)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_2).Find(global::a.a("ᒴᓎᓢ"), true);
			string text = global::a.a("");
			if (propertyDescriptor != null)
			{
				text = (string)propertyDescriptor.GetValue(A_2);
			}
			if (text.Length > 0)
			{
				return string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					text,
					global::a.a("ᒐ")
				});
			}
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_1,
				global::a.a("ᓆᒉᒖᒉᓤ"),
				A_2.GetType().Name,
				global::a.a("ᓦ")
			});
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00042378 File Offset: 0x00040578
		bool JNSF.CommitChanges()
		{
			switch (this.a)
			{
			case CollectionPage.CollectionType.Fields:
				return this.k();
			case CollectionPage.CollectionType.FormatConditions:
				return this.d();
			case CollectionPage.CollectionType.Groups:
				return this.g();
			case CollectionPage.CollectionType.GroupHeaderTotals:
				return this.h();
			case CollectionPage.CollectionType.StoredFilters:
				return this.j();
			case CollectionPage.CollectionType.HourRangeCollection:
				return this.m();
			case CollectionPage.CollectionType.WorkingDaysException:
				return this.l();
			default:
				return true;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x000423E4 File Offset: 0x000405E4
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x000423EC File Offset: 0x000405EC
		Image JNSF.ItemImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				int num = (int)this.a.Font.GetHeight() + 2;
				if (this.a != null && this.a.Height + 2 > num)
				{
					num = this.a.Height + 2;
				}
				this.a.ItemHeight = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00042454 File Offset: 0x00040654
		private bool c()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)this.a[i];
				if (!timeLineFormatCondition.a(((TimeLineFormatConditionCollection)this.a).a))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᑶᒯᓒᓎᓕᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000424D0 File Offset: 0x000406D0
		private bool d()
		{
			if (!this.c())
			{
				return false;
			}
			TimeLineFormatConditionCollection timeLineFormatConditionCollection = (TimeLineFormatConditionCollection)this.a;
			((ISupportInitialize)timeLineFormatConditionCollection.a).BeginInit();
			timeLineFormatConditionCollection.Clear();
			TimeLineFormatCondition[] array = new TimeLineFormatCondition[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineFormatCondition timeLineFormatCondition in array)
			{
				timeLineFormatCondition.a(null);
			}
			timeLineFormatConditionCollection.AddRange(array);
			((ISupportInitialize)timeLineFormatConditionCollection.a).EndInit();
			return true;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00042554 File Offset: 0x00040754
		private bool e()
		{
			TimeLine a_ = ((TimeLineGroupCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				TimeLineGroup timeLineGroup = (TimeLineGroup)this.a[i];
				if (!timeLineGroup.a(a_))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᒰᓛᓘᓞᓙᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᑶᒯᓒᓎᓕᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓘᓋᓓᓎᓌᓝᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000425D0 File Offset: 0x000407D0
		private bool f()
		{
			TimeLine timeLine = ((TimeLineGroupHeaderTotalCollection)this.a).TimeLine;
			for (int i = 0; i < this.a.Count; i++)
			{
				TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = (TimeLineGroupHeaderTotal)this.a[i];
				if (!timeLineGroupHeaderTotal.a(timeLine))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᓐᓛᓘᓞᓙᒉᓝᓘᓝᓊᓕᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
				if (timeLineGroupHeaderTotal.Field != null && timeLine != timeLineGroupHeaderTotal.Field.TimeLine)
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᓐᓛᓘᓞᓙᒉᓝᓘᓝᓊᓕᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᒘᓗᒘᓛᒽᓑᓎᒉᓏᓒᓎᓕᓍᒉᓊᓜᓒᓐᓗᓎᓍᒉᓝᓘᒉᓊᒉᓐᓛᓘᓞᓙᒉᓑᓎᓊᓍᓎᓛᒉᓝᓘᓝᓊᓕᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᒽᓒᓖᓎᒵᓒᓗᓎᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00042694 File Offset: 0x00040894
		private bool g()
		{
			if (!this.e())
			{
				return false;
			}
			TimeLineGroupCollection timeLineGroupCollection = (TimeLineGroupCollection)this.a;
			((ISupportInitialize)timeLineGroupCollection.a()).BeginInit();
			timeLineGroupCollection.Clear();
			TimeLineGroup[] array = new TimeLineGroup[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineGroup timeLineGroup in array)
			{
				timeLineGroup.a(null);
			}
			timeLineGroupCollection.AddRange(array);
			((ISupportInitialize)timeLineGroupCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00042718 File Offset: 0x00040918
		private bool h()
		{
			if (!this.f())
			{
				return false;
			}
			TimeLineGroupHeaderTotalCollection timeLineGroupHeaderTotalCollection = (TimeLineGroupHeaderTotalCollection)this.a;
			((ISupportInitialize)timeLineGroupHeaderTotalCollection.TimeLine).BeginInit();
			timeLineGroupHeaderTotalCollection.Clear();
			TimeLineGroupHeaderTotal[] array = new TimeLineGroupHeaderTotal[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineGroupHeaderTotal timeLineGroupHeaderTotal in array)
			{
				timeLineGroupHeaderTotal.a(null);
			}
			timeLineGroupHeaderTotalCollection.AddRange(array);
			((ISupportInitialize)timeLineGroupHeaderTotalCollection.TimeLine).EndInit();
			return true;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0004279C File Offset: 0x0004099C
		private bool i()
		{
			TimeLine a_ = ((TimeLineStoredFilterCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				TimeLineStoredFilter timeLineStoredFilter = (TimeLineStoredFilter)this.a[i];
				if (timeLineStoredFilter.FilterCondition != null && !timeLineStoredFilter.FilterCondition.a(a_))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓊᓜᓜᓒᓐᓗᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓜᓝᓘᓛᓎᓍᒉᓏᓒᓕᓝᓎᓛᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00042824 File Offset: 0x00040A24
		private bool j()
		{
			if (!this.i())
			{
				return false;
			}
			TimeLineStoredFilterCollection timeLineStoredFilterCollection = (TimeLineStoredFilterCollection)this.a;
			TimeLineStoredFilter timeLineStoredFilter = null;
			if (timeLineStoredFilterCollection.a().FilterCondition is TimeLineStoredFilter)
			{
				timeLineStoredFilter = (TimeLineStoredFilter)timeLineStoredFilterCollection.a().FilterCondition;
			}
			((ISupportInitialize)timeLineStoredFilterCollection.a()).BeginInit();
			timeLineStoredFilterCollection.Clear();
			TimeLineStoredFilter[] array = new TimeLineStoredFilter[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineStoredFilter timeLineStoredFilter2 in array)
			{
				timeLineStoredFilter2.a(null);
			}
			timeLineStoredFilterCollection.AddRange(array);
			if (timeLineStoredFilter != null && timeLineStoredFilterCollection.a().FilterCondition == null && timeLineStoredFilter.a() == timeLineStoredFilterCollection)
			{
				timeLineStoredFilterCollection.a().FilterCondition = timeLineStoredFilter;
			}
			((ISupportInitialize)timeLineStoredFilterCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x000428F8 File Offset: 0x00040AF8
		private bool k()
		{
			TimeLineFieldCollection timeLineFieldCollection = (TimeLineFieldCollection)this.a;
			TimeLineField[] array = new TimeLineField[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineField timeLineField in array)
			{
				if (!timeLineFieldCollection.Contains(timeLineField))
				{
					timeLineField.a(null);
				}
			}
			timeLineFieldCollection.a(array);
			return true;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00042960 File Offset: 0x00040B60
		private bool l()
		{
			WorkingHourExceptionCollection workingHourExceptionCollection = (WorkingHourExceptionCollection)this.a;
			workingHourExceptionCollection.Clear();
			WorkingHourException[] array = new WorkingHourException[this.a.Count];
			this.a.CopyTo(array);
			foreach (WorkingHourException ex in array)
			{
				ex.a = null;
			}
			workingHourExceptionCollection.AddRange(array);
			return true;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x000429C4 File Offset: 0x00040BC4
		private bool m()
		{
			TimeLineHourRangeCollection timeLineHourRangeCollection = (TimeLineHourRangeCollection)this.a;
			timeLineHourRangeCollection.Clear();
			TimeLineHourRange[] array = new TimeLineHourRange[this.a.Count];
			this.a.CopyTo(array);
			foreach (TimeLineHourRange timeLineHourRange in array)
			{
				timeLineHourRange.a = null;
			}
			timeLineHourRangeCollection.AddRange(array);
			return true;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00042A28 File Offset: 0x00040C28
		void JNSF.SetSite(ISite site)
		{
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00042A2A File Offset: 0x00040C2A
		void JNSF.Unload()
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00042A2C File Offset: 0x00040C2C
		bool JNSF.Support(ToolbarOptions option)
		{
			bool flag = (option & this.a) != ToolbarOptions.None;
			if (flag)
			{
				switch (option)
				{
				case ToolbarOptions.Remove:
					if (this.a.SelectedIndex == -1)
					{
						flag = false;
					}
					break;
				case ToolbarOptions.Add | ToolbarOptions.Remove:
					break;
				case ToolbarOptions.Clear:
					if (this.a.Count == 0)
					{
						flag = false;
					}
					break;
				default:
					if (option != ToolbarOptions.MoveUp)
					{
						if (option == ToolbarOptions.MoveDown)
						{
							if (this.a.SelectedIndex == this.a.Items.Count - 1)
							{
								flag = false;
							}
						}
					}
					else if (this.a.SelectedIndex < 1)
					{
						flag = false;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00042AC4 File Offset: 0x00040CC4
		private void n()
		{
			if (this.a.SelectedObject == null)
			{
				this.c.Enabled = false;
				this.f.Enabled = false;
				this.e.Enabled = false;
				this.b.Enabled = false;
				return;
			}
			this.c.Enabled = (this.a.Count > 0);
			this.f.Enabled = (this.a.SelectedIndex < this.a.Items.Count - 1);
			this.e.Enabled = (this.a.SelectedIndex > 0);
			this.b.Enabled = (this.a.SelectedIndex != -1);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00042B88 File Offset: 0x00040D88
		private void o()
		{
			switch (this.a)
			{
			case CollectionPage.CollectionType.Fields:
				this.v();
				return;
			case CollectionPage.CollectionType.FormatConditions:
				this.y();
				return;
			case CollectionPage.CollectionType.Groups:
				this.z();
				return;
			case CollectionPage.CollectionType.GroupHeaderTotals:
				this.w();
				return;
			case CollectionPage.CollectionType.StoredFilters:
				this.x();
				return;
			case CollectionPage.CollectionType.HourRangeCollection:
				this.u();
				return;
			case CollectionPage.CollectionType.WorkingDaysException:
				this.t();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00042BF4 File Offset: 0x00040DF4
		private void p()
		{
			if (this.a.SelectedItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				this.a.Remove(((ObjectName)this.a.SelectedItem).Object);
				this.b();
				if (selectedIndex < this.a.Items.Count)
				{
					this.a.SelectedIndex = selectedIndex;
					return;
				}
				this.a.SelectedIndex = this.a.Items.Count - 1;
				if (this.a.SelectedIndex == -1)
				{
					this.a.SelectedObject = null;
					this.b(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00042CA5 File Offset: 0x00040EA5
		private void q()
		{
			this.a.Clear();
			this.b();
			this.a.SelectedObject = null;
			this.b(EventArgs.Empty);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00042CCF File Offset: 0x00040ECF
		private void r()
		{
			this.a(this.a.SelectedIndex);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00042CE2 File Offset: 0x00040EE2
		private void s()
		{
			this.b(this.a.SelectedIndex);
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000AE5 RID: 2789 RVA: 0x00042CF5 File Offset: 0x00040EF5
		// (remove) Token: 0x06000AE6 RID: 2790 RVA: 0x00042D08 File Offset: 0x00040F08
		event EventHandler JNSF.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(CollectionPage.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(CollectionPage.a, value);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000AE7 RID: 2791 RVA: 0x00042D1B File Offset: 0x00040F1B
		// (remove) Token: 0x06000AE8 RID: 2792 RVA: 0x00042D2E File Offset: 0x00040F2E
		event EventHandler JNSF.RefreshTree
		{
			add
			{
				base.Events.AddHandler(CollectionPage.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(CollectionPage.b, value);
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00042D44 File Offset: 0x00040F44
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[CollectionPage.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00042D74 File Offset: 0x00040F74
		private void b(EventArgs A_1)
		{
			this.n();
			EventHandler eventHandler = base.Events[CollectionPage.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00042DA8 File Offset: 0x00040FA8
		private void a(int A_1)
		{
			if (A_1 > 0)
			{
				object value = this.a[A_1];
				int num = A_1 - 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.b();
				this.a.SelectedIndex = num;
			}
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00042E04 File Offset: 0x00041004
		private void b(int A_1)
		{
			if (A_1 < this.a.Count - 1)
			{
				object value = this.a[A_1];
				int num = A_1 + 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.b();
				this.a.SelectedIndex = num;
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00042E6C File Offset: 0x0004106C
		private void a(object A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				if (this.a[i] == A_1)
				{
					this.a.SelectedIndex = i;
					return;
				}
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00042EAB File Offset: 0x000410AB
		private void b(object A_1)
		{
			this.a.Add(A_1);
			this.b();
			this.a(A_1);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00042EC8 File Offset: 0x000410C8
		private void t()
		{
			this.b(new WorkingHourException
			{
				a = (WorkingHourExceptionCollection)this.a,
				Key = this.a(typeof(WorkingHourException), global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒮᓡᓌᓎᓙᓝᓒᓘᓗ"), 1)
			});
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00042F14 File Offset: 0x00041114
		private void u()
		{
			this.b(new TimeLineHourRange
			{
				Key = this.a(typeof(TimeLineHourRange), global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ"), 1)
			});
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00042F50 File Offset: 0x00041150
		private void v()
		{
			TimeLineField timeLineField = new TimeLineField();
			timeLineField.a((TimeLineFieldCollection)this.a);
			timeLineField.Key = this.a(typeof(TimeLineField), global::a.a("ᒯᓒᓎᓕᓍ"), 1);
			this.b(timeLineField);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00042F9C File Offset: 0x0004119C
		private void w()
		{
			TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = new TimeLineGroupHeaderTotal();
			timeLineGroupHeaderTotal.a((TimeLineGroupHeaderTotalCollection)this.a);
			timeLineGroupHeaderTotal.Key = this.a(typeof(TimeLineGroupHeaderTotal), global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ"), 1);
			this.b(timeLineGroupHeaderTotal);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00042FE8 File Offset: 0x000411E8
		private void x()
		{
			TimeLineStoredFilter timeLineStoredFilter = new TimeLineStoredFilter();
			timeLineStoredFilter.Key = this.a(typeof(TimeLineStoredFilter), global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ"), 1);
			timeLineStoredFilter.a((TimeLineStoredFilterCollection)this.a);
			this.b(timeLineStoredFilter);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00043034 File Offset: 0x00041234
		private string a(Type A_1, string A_2, int A_3)
		{
			string text = global::a.a("");
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(global::a.a("ᒴᓎᓢ"), true);
			if (propertyDescriptor != null)
			{
				text = A_2 + A_3;
				foreach (object component in this.a)
				{
					if (string.Compare((string)propertyDescriptor.GetValue(component), text, true) == 0)
					{
						return this.a(A_1, A_2, A_3 + 1);
					}
				}
				return text;
			}
			return text;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000430E0 File Offset: 0x000412E0
		private void y()
		{
			TimeLineFormatCondition timeLineFormatCondition = new TimeLineFormatCondition();
			timeLineFormatCondition.a((TimeLineFormatConditionCollection)this.a);
			timeLineFormatCondition.Key = this.a(typeof(TimeLineFormatCondition), global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), 1);
			this.b(timeLineFormatCondition);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0004312C File Offset: 0x0004132C
		private void z()
		{
			TimeLineGroup timeLineGroup = new TimeLineGroup();
			timeLineGroup.a((TimeLineGroupCollection)this.a);
			this.b(timeLineGroup);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00043158 File Offset: 0x00041358
		private void A()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(CollectionPage));
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
			this.g = new ToolBarButton();
			this.a = new ImageList(this.a);
			this.a = new ListBox();
			this.a = new Splitter();
			this.a = new PropertyGrid();
			base.SuspendLayout();
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Buttons.AddRange(new ToolBarButton[]
			{
				this.a,
				this.b,
				this.c,
				this.d,
				this.e,
				this.f,
				this.g
			});
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Name = global::a.a("ᓝᓋᒸᓙᓎᓛᓊᓝᓒᓘᓗᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(496, 23);
			this.a.TabIndex = 3;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.a.ImageIndex = 0;
			this.a.Tag = global::a.a("ᒪᓍᓍ");
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.b.ImageIndex = 1;
			this.b.Tag = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.c.ImageIndex = 2;
			this.c.Tag = global::a.a("ᒬᓕᓎᓊᓛ");
			this.c.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.d.Style = ToolBarButtonStyle.Separator;
			this.e.ImageIndex = 3;
			this.e.Tag = global::a.a("ᒾᓙ");
			this.f.ImageIndex = 4;
			this.f.Tag = global::a.a("ᒭᓘᓠᓗ");
			this.g.Style = ToolBarButtonStyle.Separator;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Dock = DockStyle.Left;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.IntegralHeight = false;
			this.a.Location = new Point(0, 23);
			this.a.Name = global::a.a("ᓕᓒᓜᓝ");
			this.a.Size = new Size(168, 385);
			this.a.TabIndex = 4;
			this.a.Resize += this.b;
			this.a.DrawItem += this.a;
			this.a.SelectedIndexChanged += this.a;
			this.a.Location = new Point(168, 23);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 385);
			this.a.TabIndex = 6;
			this.a.TabStop = false;
			this.a.CommandsVisibleIfAvailable = true;
			this.a.Dock = DockStyle.Fill;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(176, 23);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(320, 385);
			this.a.TabIndex = 7;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.a.PropertyValueChanged += this.a;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a,
				this.a
			});
			base.Name = global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎ");
			base.Size = new Size(496, 408);
			base.ResumeLayout(false);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000436B0 File Offset: 0x000418B0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex == -1)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = ((ObjectName)this.a.SelectedItem).Object;
			}
			this.b(EventArgs.Empty);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00043704 File Offset: 0x00041904
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (A_2.ChangedItem.Label == global::a.a("ᒴᓎᓢ"))
			{
				int selectedIndex = this.a.SelectedIndex;
				this.b();
				this.a.SelectedIndex = selectedIndex;
				return;
			}
			if (A_2.ChangedItem.Label == global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"))
			{
				this.b(EventArgs.Empty);
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00043774 File Offset: 0x00041974
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string text;
			if (A_2.Button.Tag != null && (text = (string)A_2.Button.Tag) != null)
			{
				if (text == global::a.a("ᒪᓍᓍ"))
				{
					this.o();
					return;
				}
				if (text == global::a.a("ᒻᓎᓖᓘᓟᓎ"))
				{
					this.p();
					return;
				}
				if (text == global::a.a("ᒬᓕᓎᓊᓛ"))
				{
					this.q();
					return;
				}
				if (text == global::a.a("ᒾᓙ"))
				{
					this.r();
					return;
				}
				if (!(text == global::a.a("ᒭᓘᓠᓗ")))
				{
					return;
				}
				this.s();
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00043824 File Offset: 0x00041A24
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index > -1)
			{
				int num = A_2.Bounds.X + 2;
				if (this.a != null)
				{
					A_2.Graphics.DrawImageUnscaled(this.a, num, A_2.Bounds.Top + (A_2.Bounds.Height - this.a.Height) / 2);
					num += this.a.Width + 2;
				}
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags = StringFormatFlags.NoWrap;
				stringFormat.LineAlignment = StringAlignment.Center;
				Rectangle r = new Rectangle(num, A_2.Bounds.Y, A_2.Bounds.Right - num, A_2.Bounds.Height);
				Brush brush = new SolidBrush(A_2.ForeColor);
				A_2.Graphics.DrawString(((ObjectName)this.a.Items[A_2.Index]).Name, this.a.Font, brush, r, stringFormat);
				brush.Dispose();
				stringFormat.Dispose();
			}
			if ((A_2.State & DrawItemState.Focus) != DrawItemState.None)
			{
				A_2.DrawFocusRectangle();
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00043962 File Offset: 0x00041B62
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Refresh();
		}

		// Token: 0x040004F9 RID: 1273
		private IContainer a;

		// Token: 0x040004FA RID: 1274
		private ICollection a;

		// Token: 0x040004FB RID: 1275
		private CollectionPage.CollectionType a;

		// Token: 0x040004FC RID: 1276
		private ToolBar a;

		// Token: 0x040004FD RID: 1277
		private ToolBarButton a;

		// Token: 0x040004FE RID: 1278
		private ToolBarButton b;

		// Token: 0x040004FF RID: 1279
		private ToolBarButton c;

		// Token: 0x04000500 RID: 1280
		private ToolBarButton d;

		// Token: 0x04000501 RID: 1281
		private ToolBarButton e;

		// Token: 0x04000502 RID: 1282
		private ToolBarButton f;

		// Token: 0x04000503 RID: 1283
		private ToolBarButton g;

		// Token: 0x04000504 RID: 1284
		private ImageList a;

		// Token: 0x04000505 RID: 1285
		private ListBox a;

		// Token: 0x04000506 RID: 1286
		private Splitter a;

		// Token: 0x04000507 RID: 1287
		private PropertyGrid a;

		// Token: 0x04000508 RID: 1288
		private ArrayList a;

		// Token: 0x04000509 RID: 1289
		private Image a;

		// Token: 0x0400050A RID: 1290
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x0400050B RID: 1291
		private static object a = new object();

		// Token: 0x0400050C RID: 1292
		private static object b = new object();

		// Token: 0x020000C9 RID: 201
		private enum CollectionType
		{
			// Token: 0x040005C2 RID: 1474
			None,
			// Token: 0x040005C3 RID: 1475
			Fields,
			// Token: 0x040005C4 RID: 1476
			FormatConditions,
			// Token: 0x040005C5 RID: 1477
			Groups,
			// Token: 0x040005C6 RID: 1478
			GroupHeaderTotals,
			// Token: 0x040005C7 RID: 1479
			StoredFilters,
			// Token: 0x040005C8 RID: 1480
			HourRangeCollection,
			// Token: 0x040005C9 RID: 1481
			WorkingDaysException
		}
	}
}
