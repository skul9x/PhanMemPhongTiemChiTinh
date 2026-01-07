using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200008F RID: 143
	[ToolboxItem(false)]
	internal class JNSAN : UserControl, JNSAM
	{
		// Token: 0x06000D04 RID: 3332 RVA: 0x00060200 File Offset: 0x0005E400
		internal JNSAN()
		{
			this.w();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00060222 File Offset: 0x0005E422
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00060241 File Offset: 0x0005E441
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00060249 File Offset: 0x0005E449
		object JNSAM.SelectedObject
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

		// Token: 0x06000D08 RID: 3336 RVA: 0x00060274 File Offset: 0x0005E474
		private void a()
		{
			if (this.a == null)
			{
				this.a = JNSAN.CollectionType.None;
			}
			else if (this.a is ScheduleFieldCollection)
			{
				this.a = JNSAN.CollectionType.Fields;
			}
			else if (this.a is ScheduleAppointmentOwnerCollection)
			{
				this.a = JNSAN.CollectionType.AppointmentOwners;
			}
			else if (this.a is ScheduleFormatConditionCollection)
			{
				this.a = JNSAN.CollectionType.FormatConditions;
			}
			else if (this.a is ScheduleStoredFilterCollection)
			{
				this.a = JNSAN.CollectionType.StoredFilters;
			}
			else if (this.a is ScheduleHourRangeCollection)
			{
				this.a = JNSAN.CollectionType.HourRangeCollection;
			}
			else if (this.a is WorkingHourExceptionCollection)
			{
				this.a = JNSAN.CollectionType.WorkingDaysException;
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
			this.k();
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x000603A8 File Offset: 0x0005E5A8
		private void b()
		{
			this.a.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Items.Add(new ON(this.a[i], this.a(i, this.a[i])));
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00060410 File Offset: 0x0005E610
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

		// Token: 0x06000D0B RID: 3339 RVA: 0x000604E8 File Offset: 0x0005E6E8
		bool JNSAM.CommitChanges()
		{
			switch (this.a)
			{
			case JNSAN.CollectionType.Fields:
				return this.g();
			case JNSAN.CollectionType.FormatConditions:
				return this.d();
			case JNSAN.CollectionType.AppointmentOwners:
				return this.j();
			case JNSAN.CollectionType.StoredFilters:
				return this.f();
			case JNSAN.CollectionType.HourRangeCollection:
				return this.i();
			case JNSAN.CollectionType.WorkingDaysException:
				return this.h();
			default:
				return true;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00060549 File Offset: 0x0005E749
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x00060554 File Offset: 0x0005E754
		Image JNSAM.ItemImage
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

		// Token: 0x06000D0E RID: 3342 RVA: 0x000605B9 File Offset: 0x0005E7B9
		void JNSAM.SetSite(ISite site)
		{
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000605BB File Offset: 0x0005E7BB
		void JNSAM.Unload()
		{
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x000605C0 File Offset: 0x0005E7C0
		private bool c()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)this.a[i];
				if (!scheduleFormatCondition.a(((ScheduleFormatConditionCollection)this.a).a))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᒯᓒᓎᓕᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0006063C File Offset: 0x0005E83C
		private bool d()
		{
			if (!this.c())
			{
				return false;
			}
			ScheduleFormatConditionCollection scheduleFormatConditionCollection = (ScheduleFormatConditionCollection)this.a;
			((ISupportInitialize)scheduleFormatConditionCollection.a).BeginInit();
			scheduleFormatConditionCollection.Clear();
			ScheduleFormatCondition[] array = new ScheduleFormatCondition[this.a.Count];
			this.a.CopyTo(array);
			foreach (ScheduleFormatCondition scheduleFormatCondition in array)
			{
				scheduleFormatCondition.a = null;
			}
			scheduleFormatConditionCollection.AddRange(array);
			((ISupportInitialize)scheduleFormatConditionCollection.a).EndInit();
			return true;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x000606C0 File Offset: 0x0005E8C0
		private bool e()
		{
			Schedule schedule = ((ScheduleStoredFilterCollection)this.a).Schedule;
			for (int i = 0; i < this.a.Count; i++)
			{
				ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)this.a[i];
				if (scheduleStoredFilter.FilterCondition != null && !scheduleStoredFilter.FilterCondition.a(schedule))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓖᓘᓛᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓊᓜᓜᓒᓐᓗᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓜᓝᓘᓛᓎᓍᒉᓏᓒᓕᓝᓎᓛᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00060748 File Offset: 0x0005E948
		private bool f()
		{
			if (!this.e())
			{
				return false;
			}
			ScheduleStoredFilterCollection scheduleStoredFilterCollection = (ScheduleStoredFilterCollection)this.a;
			ScheduleStoredFilter scheduleStoredFilter = null;
			if (scheduleStoredFilterCollection.Schedule.FilterCondition is ScheduleStoredFilter)
			{
				scheduleStoredFilter = (ScheduleStoredFilter)scheduleStoredFilterCollection.Schedule.FilterCondition;
			}
			((ISupportInitialize)scheduleStoredFilterCollection.Schedule).BeginInit();
			scheduleStoredFilterCollection.Clear();
			ScheduleStoredFilter[] array = new ScheduleStoredFilter[this.a.Count];
			this.a.CopyTo(array);
			foreach (ScheduleStoredFilter scheduleStoredFilter2 in array)
			{
				scheduleStoredFilter2.a(null);
			}
			scheduleStoredFilterCollection.AddRange(array);
			if (scheduleStoredFilter != null && scheduleStoredFilterCollection.Schedule.FilterCondition == null && scheduleStoredFilter.a() == scheduleStoredFilterCollection)
			{
				scheduleStoredFilterCollection.Schedule.FilterCondition = scheduleStoredFilter;
			}
			((ISupportInitialize)scheduleStoredFilterCollection.Schedule).EndInit();
			return true;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0006081C File Offset: 0x0005EA1C
		private bool g()
		{
			ScheduleFieldCollection scheduleFieldCollection = (ScheduleFieldCollection)this.a;
			((ISupportInitialize)scheduleFieldCollection.Schedule).BeginInit();
			scheduleFieldCollection.Clear();
			ScheduleField[] array = new ScheduleField[this.a.Count];
			this.a.CopyTo(array);
			foreach (ScheduleField scheduleField in array)
			{
				scheduleField.a = null;
			}
			scheduleFieldCollection.AddRange(array);
			((ISupportInitialize)scheduleFieldCollection.Schedule).EndInit();
			return true;
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00060898 File Offset: 0x0005EA98
		private bool h()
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

		// Token: 0x06000D16 RID: 3350 RVA: 0x000608FC File Offset: 0x0005EAFC
		private bool i()
		{
			ScheduleHourRangeCollection scheduleHourRangeCollection = (ScheduleHourRangeCollection)this.a;
			scheduleHourRangeCollection.Clear();
			ScheduleHourRange[] array = new ScheduleHourRange[this.a.Count];
			this.a.CopyTo(array);
			foreach (ScheduleHourRange scheduleHourRange in array)
			{
				scheduleHourRange.a(null);
			}
			scheduleHourRangeCollection.AddRange(array);
			return true;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00060960 File Offset: 0x0005EB60
		private bool j()
		{
			ScheduleAppointmentOwnerCollection scheduleAppointmentOwnerCollection = (ScheduleAppointmentOwnerCollection)this.a;
			scheduleAppointmentOwnerCollection.Clear();
			ScheduleAppointmentOwner[] array = new ScheduleAppointmentOwner[this.a.Count];
			this.a.CopyTo(array);
			foreach (ScheduleAppointmentOwner scheduleAppointmentOwner in array)
			{
				scheduleAppointmentOwner.a = null;
			}
			scheduleAppointmentOwnerCollection.AddRange(array);
			return true;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x000609C4 File Offset: 0x0005EBC4
		bool JNSAM.Support(ToolbarOptions option)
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

		// Token: 0x06000D19 RID: 3353 RVA: 0x00060A5C File Offset: 0x0005EC5C
		private void k()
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

		// Token: 0x06000D1A RID: 3354 RVA: 0x00060B20 File Offset: 0x0005ED20
		private void l()
		{
			switch (this.a)
			{
			case JNSAN.CollectionType.Fields:
				this.q();
				return;
			case JNSAN.CollectionType.FormatConditions:
				this.v();
				return;
			case JNSAN.CollectionType.AppointmentOwners:
				this.r();
				return;
			case JNSAN.CollectionType.StoredFilters:
				this.u();
				return;
			case JNSAN.CollectionType.HourRangeCollection:
				this.t();
				return;
			case JNSAN.CollectionType.WorkingDaysException:
				this.s();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00060B80 File Offset: 0x0005ED80
		private void m()
		{
			if (this.a.SelectedItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				this.a.Remove(((ON)this.a.SelectedItem).Object);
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

		// Token: 0x06000D1C RID: 3356 RVA: 0x00060C31 File Offset: 0x0005EE31
		private void n()
		{
			this.a.Clear();
			this.b();
			this.a.SelectedObject = null;
			this.b(EventArgs.Empty);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00060C5B File Offset: 0x0005EE5B
		private void o()
		{
			this.a(this.a.SelectedIndex);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00060C6E File Offset: 0x0005EE6E
		private void p()
		{
			this.b(this.a.SelectedIndex);
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000D1F RID: 3359 RVA: 0x00060C81 File Offset: 0x0005EE81
		// (remove) Token: 0x06000D20 RID: 3360 RVA: 0x00060C94 File Offset: 0x0005EE94
		event EventHandler JNSAM.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSAN.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAN.a, value);
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06000D21 RID: 3361 RVA: 0x00060CA7 File Offset: 0x0005EEA7
		// (remove) Token: 0x06000D22 RID: 3362 RVA: 0x00060CBA File Offset: 0x0005EEBA
		event EventHandler JNSAM.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSAN.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAN.b, value);
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00060CD0 File Offset: 0x0005EED0
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSAN.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00060D00 File Offset: 0x0005EF00
		private void b(EventArgs A_1)
		{
			this.k();
			EventHandler eventHandler = base.Events[JNSAN.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00060D34 File Offset: 0x0005EF34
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

		// Token: 0x06000D26 RID: 3366 RVA: 0x00060D90 File Offset: 0x0005EF90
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

		// Token: 0x06000D27 RID: 3367 RVA: 0x00060DF8 File Offset: 0x0005EFF8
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

		// Token: 0x06000D28 RID: 3368 RVA: 0x00060E37 File Offset: 0x0005F037
		private void b(object A_1)
		{
			this.a.Add(A_1);
			this.b();
			this.a(A_1);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00060E54 File Offset: 0x0005F054
		private void q()
		{
			this.b(new ScheduleField
			{
				a = (ScheduleFieldCollection)this.a,
				Key = this.a(typeof(ScheduleField), global::a.a("ᒯᓒᓎᓕᓍ"), 1)
			});
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00060EA0 File Offset: 0x0005F0A0
		private void r()
		{
			this.b(new ScheduleAppointmentOwner
			{
				a = (ScheduleAppointmentOwnerCollection)this.a,
				Key = this.a(typeof(ScheduleAppointmentOwner), global::a.a("ᒸᓠᓗᓎᓛ"), 1)
			});
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00060EEC File Offset: 0x0005F0EC
		private void s()
		{
			this.b(new WorkingHourException
			{
				a = (WorkingHourExceptionCollection)this.a,
				Key = this.a(typeof(WorkingHourException), global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒮᓡᓌᓎᓙᓝᓒᓘᓗ"), 1)
			});
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00060F38 File Offset: 0x0005F138
		private void t()
		{
			this.b(new ScheduleHourRange
			{
				Key = this.a(typeof(ScheduleHourRange), global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ"), 1)
			});
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00060F74 File Offset: 0x0005F174
		private void u()
		{
			ScheduleStoredFilter scheduleStoredFilter = new ScheduleStoredFilter();
			scheduleStoredFilter.Key = this.a(typeof(ScheduleStoredFilter), global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ"), 1);
			scheduleStoredFilter.a((ScheduleStoredFilterCollection)this.a);
			this.b(scheduleStoredFilter);
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00060FC0 File Offset: 0x0005F1C0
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

		// Token: 0x06000D2F RID: 3375 RVA: 0x0006106C File Offset: 0x0005F26C
		private void v()
		{
			this.b(new ScheduleFormatCondition
			{
				a = (ScheduleFormatConditionCollection)this.a,
				Key = this.a(typeof(ScheduleFormatCondition), global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), 1)
			});
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x000610B8 File Offset: 0x0005F2B8
		private void w()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSAN));
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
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
				this.f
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

		// Token: 0x06000D31 RID: 3377 RVA: 0x000615F0 File Offset: 0x0005F7F0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex == -1)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = ((ON)this.a.SelectedItem).Object;
			}
			this.b(EventArgs.Empty);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00061644 File Offset: 0x0005F844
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

		// Token: 0x06000D33 RID: 3379 RVA: 0x000616B4 File Offset: 0x0005F8B4
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string text;
			if (A_2.Button.Tag != null && (text = (string)A_2.Button.Tag) != null)
			{
				if (text == global::a.a("ᒪᓍᓍ"))
				{
					this.l();
					return;
				}
				if (text == global::a.a("ᒻᓎᓖᓘᓟᓎ"))
				{
					this.m();
					return;
				}
				if (text == global::a.a("ᒬᓕᓎᓊᓛ"))
				{
					this.n();
					return;
				}
				if (text == global::a.a("ᒾᓙ"))
				{
					this.o();
					return;
				}
				if (!(text == global::a.a("ᒭᓘᓠᓗ")))
				{
					return;
				}
				this.p();
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00061764 File Offset: 0x0005F964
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
				A_2.Graphics.DrawString(((ON)this.a.Items[A_2.Index]).Name, this.a.Font, brush, r, stringFormat);
				brush.Dispose();
				stringFormat.Dispose();
			}
			if ((A_2.State & DrawItemState.Focus) != DrawItemState.None)
			{
				A_2.DrawFocusRectangle();
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000618A2 File Offset: 0x0005FAA2
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Refresh();
		}

		// Token: 0x04000603 RID: 1539
		private IContainer a;

		// Token: 0x04000604 RID: 1540
		private ICollection a;

		// Token: 0x04000605 RID: 1541
		private JNSAN.CollectionType a;

		// Token: 0x04000606 RID: 1542
		private ToolBar a;

		// Token: 0x04000607 RID: 1543
		private ToolBarButton a;

		// Token: 0x04000608 RID: 1544
		private ToolBarButton b;

		// Token: 0x04000609 RID: 1545
		private ToolBarButton c;

		// Token: 0x0400060A RID: 1546
		private ToolBarButton d;

		// Token: 0x0400060B RID: 1547
		private ToolBarButton e;

		// Token: 0x0400060C RID: 1548
		private ToolBarButton f;

		// Token: 0x0400060D RID: 1549
		private ImageList a;

		// Token: 0x0400060E RID: 1550
		private ListBox a;

		// Token: 0x0400060F RID: 1551
		private Splitter a;

		// Token: 0x04000610 RID: 1552
		private PropertyGrid a;

		// Token: 0x04000611 RID: 1553
		private ArrayList a;

		// Token: 0x04000612 RID: 1554
		private Image a;

		// Token: 0x04000613 RID: 1555
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x04000614 RID: 1556
		private static object a = new object();

		// Token: 0x04000615 RID: 1557
		private static object b = new object();

		// Token: 0x020000E2 RID: 226
		private enum CollectionType
		{
			// Token: 0x04000741 RID: 1857
			None,
			// Token: 0x04000742 RID: 1858
			Fields,
			// Token: 0x04000743 RID: 1859
			FormatConditions,
			// Token: 0x04000744 RID: 1860
			AppointmentOwners,
			// Token: 0x04000745 RID: 1861
			StoredFilters,
			// Token: 0x04000746 RID: 1862
			HourRangeCollection,
			// Token: 0x04000747 RID: 1863
			WorkingDaysException
		}
	}
}
