using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000005 RID: 5
	public class ScheduleAppointmentCollection : IList, ICollection, IEnumerable, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00025DC5 File Offset: 0x00023FC5
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00025DC8 File Offset: 0x00023FC8
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00025DCC File Offset: 0x00023FCC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = new ArrayList();
			this.b = new ArrayList();
			int num = 0;
			PropertyValue propertyValue = info[global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ") + num];
			while (propertyValue != null)
			{
				ScheduleAppointment scheduleAppointment;
				if (this.Schedule == null)
				{
					scheduleAppointment = new ScheduleAppointment();
				}
				else
				{
					scheduleAppointment = this.Schedule.a(DateTime.Today, DateTime.Today, global::a.a(""));
				}
				scheduleAppointment.a = this;
				scheduleAppointment.f = this.a.Count;
				this.a.Add(scheduleAppointment);
				num++;
				this.a.a(this, scheduleAppointment, EditType.Add);
				propertyValue.DeserializeObject(scheduleAppointment);
				this.a.a(scheduleAppointment, propertyValue.GetLayoutReader());
				this.b.Insert(this.a(scheduleAppointment, 0, this.b.Count - 1, this.a, 0), scheduleAppointment);
				propertyValue = info[global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ") + num];
				AppointmentEventArgs a_ = new AppointmentEventArgs(scheduleAppointment);
				this.a.a(a_);
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00025EF1 File Offset: 0x000240F1
		int IList.IndexOf(object obj)
		{
			return this.a.IndexOf(obj);
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00025EFF File Offset: 0x000240FF
		bool IList.IsFixedSize
		{
			get
			{
				return this.a.IsFixedSize;
			}
		}

		// Token: 0x170000C4 RID: 196
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00025F21 File Offset: 0x00024121
		void IList.Remove(object obj)
		{
			if (this.a.Contains(obj))
			{
				this.a.Remove(obj);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00025F3D File Offset: 0x0002413D
		void IList.Insert(int index, object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException();
			}
			if (obj.GetType() != typeof(ScheduleAppointment))
			{
				throw new InvalidCastException();
			}
			this.Insert(index, (ScheduleAppointment)obj);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00025F70 File Offset: 0x00024170
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.a != RecurrenceState.Exception)
				{
					info.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ") + num, scheduleAppointment);
					num++;
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00025FF0 File Offset: 0x000241F0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ");
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00025FFC File Offset: 0x000241FC
		internal ScheduleAppointmentCollection(Schedule schedule, int minutes, bool isPublic)
		{
			this.a = new ArrayList();
			this.b = new ArrayList();
			this.a = new TimeSpan(0, minutes, 0);
			this.a = schedule;
			this.a.AppointmentChanged += this.a;
			this.a = isPublic;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00026078 File Offset: 0x00024278
		internal void a(ScheduleAppointment A_1)
		{
			if (this.a.Contains(A_1))
			{
				int num = A_1.g;
				if (!this.a)
				{
					num = A_1.f;
				}
				for (int i = num + 1; i < this.a.Count; i++)
				{
					if (this.a)
					{
						((ScheduleAppointment)this.a[i]).g--;
					}
					else
					{
						((ScheduleAppointment)this.a[i]).f--;
					}
				}
				A_1.a = null;
				A_1.a = null;
				this.a.Remove(A_1);
				this.b.Remove(A_1);
				if (this.a)
				{
					A_1.g = -1;
					return;
				}
				A_1.f = -1;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00026148 File Offset: 0x00024348
		internal void a()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)this.a[i];
				scheduleAppointment.a = null;
				scheduleAppointment.a = null;
				if (this.a)
				{
					scheduleAppointment.g = -1;
				}
				else
				{
					scheduleAppointment.f = -1;
				}
				this.a.Remove(scheduleAppointment);
				i--;
			}
			this.b.Clear();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000261C0 File Offset: 0x000243C0
		public bool Contains(string key)
		{
			foreach (object obj in this)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (string.Compare(scheduleAppointment.Key, key, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00026224 File Offset: 0x00024424
		public bool Contains(ScheduleAppointment appointment)
		{
			return this.a.Contains(appointment);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00026232 File Offset: 0x00024432
		bool IList.Contains(object obj)
		{
			return this.a.Contains(obj);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00026240 File Offset: 0x00024440
		public void Remove(ScheduleAppointment appointment)
		{
			if (!this.a || (this.a.B(appointment) && this.a.Contains(appointment)))
			{
				int num = appointment.g;
				if (!this.a)
				{
					num = appointment.f;
				}
				for (int i = num + 1; i < this.a.Count; i++)
				{
					if (this.a)
					{
						((ScheduleAppointment)this.a[i]).g--;
					}
					else
					{
						((ScheduleAppointment)this.a[i]).f--;
					}
				}
				this.a.Remove(appointment);
				this.b.Remove(appointment);
				appointment.a = null;
				appointment.a = null;
				if (this.a)
				{
					appointment.g = -1;
				}
				this.c();
				this.a(appointment, EditType.Remove);
				if (this.a)
				{
					this.a.x(appointment);
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00026344 File Offset: 0x00024544
		public void RemoveAt(int index)
		{
			ScheduleAppointment appointment = (ScheduleAppointment)this.a[index];
			this.Remove(appointment);
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0002636A File Offset: 0x0002456A
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00026372 File Offset: 0x00024572
		public TimeSpan DefaultDuration
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0002637B File Offset: 0x0002457B
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00026383 File Offset: 0x00024583
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00026390 File Offset: 0x00024590
		public void Insert(int index, ScheduleAppointment appointment)
		{
			if (this.a.y(appointment))
			{
				appointment.a = this;
				for (int i = index; i < this.a.Count; i++)
				{
					if (this.a)
					{
						((ScheduleAppointment)this.a[i]).g++;
					}
					else
					{
						((ScheduleAppointment)this.a[i]).f++;
					}
				}
				if (appointment.Duration == TimeSpan.Zero)
				{
					appointment.Duration = this.a;
				}
				this.a.Insert(index, appointment);
				if (this.a)
				{
					appointment.g = index;
				}
				else
				{
					appointment.f = index;
				}
				JNSY a_ = new JNSY();
				this.b.Insert(this.a(appointment, 0, this.b.Count - 1, a_, 0), appointment);
				this.c();
				this.a(appointment, EditType.Add);
				if (this.a)
				{
					this.a.w(appointment);
				}
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000264A0 File Offset: 0x000246A0
		internal void a(int A_1, ScheduleAppointment A_2)
		{
			A_2.a = this;
			for (int i = A_1; i < this.a.Count; i++)
			{
				if (this.a)
				{
					((ScheduleAppointment)this.a[i]).g++;
				}
				else
				{
					((ScheduleAppointment)this.a[i]).f++;
				}
			}
			this.a.Insert(A_1, A_2);
			if (this.a)
			{
				A_2.g = A_1;
			}
			else
			{
				A_2.f = A_1;
			}
			JNSY a_ = new JNSY();
			this.b.Insert(this.a(A_2, 0, this.b.Count - 1, a_, 0), A_2);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00026560 File Offset: 0x00024760
		internal void a(int A_1, int A_2)
		{
			ScheduleAppointment value = (ScheduleAppointment)this.a[A_1];
			this.a.RemoveAt(A_1);
			this.a.Insert(A_2, value);
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00026598 File Offset: 0x00024798
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000265A5 File Offset: 0x000247A5
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000265B4 File Offset: 0x000247B4
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000265C1 File Offset: 0x000247C1
		public bool IsReadOnly
		{
			get
			{
				return this.a.IsReadOnly;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000265CE File Offset: 0x000247CE
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000265DC File Offset: 0x000247DC
		internal ArrayList a(DateRange A_1, bool A_2)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.Visible && scheduleAppointment.StartTime.Date <= A_1.End && (scheduleAppointment.EndTime > A_1.Start || (scheduleAppointment.EndTime == A_1.Start && scheduleAppointment.Duration == TimeSpan.Zero)))
				{
					if (this.a.p)
					{
						ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment.Owner);
						if (scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible)
						{
							arrayList.Add(scheduleAppointment);
						}
					}
					else
					{
						arrayList.Add(scheduleAppointment);
					}
				}
			}
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(new DateRange(A_1.Start, A_1.End.AddDays(1.0)));
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (scheduleAppointment3.EndTime >= A_1.Start && scheduleAppointment3.StartTime <= A_1.End)
						{
							if (this.a.p)
							{
								ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment3.Owner);
								if ((scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible) && this.Schedule.j(scheduleAppointment3))
								{
									arrayList.Add(scheduleAppointment3);
								}
							}
							else if (this.a != null && this.Schedule.j(scheduleAppointment3))
							{
								arrayList.Add(scheduleAppointment3);
							}
						}
					}
				}
			}
			if (A_2)
			{
				JNST comparer = new JNST();
				arrayList.Sort(comparer);
			}
			else
			{
				JNSY comparer2 = new JNSY();
				arrayList.Sort(comparer2);
			}
			return arrayList;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00026880 File Offset: 0x00024A80
		internal ArrayList a(DateRange A_1, bool A_2, ScheduleAppointmentOwner A_3)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.Visible && scheduleAppointment.StartTime.Date <= A_1.End && (scheduleAppointment.EndTime > A_1.Start || (scheduleAppointment.EndTime == A_1.Start && scheduleAppointment.Duration == TimeSpan.Zero)) && (scheduleAppointment.Owner == A_3.Value || (A_3.Value != null && A_3.Value.Equals(scheduleAppointment.Owner))))
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(new DateRange(A_1.Start, A_1.End.AddDays(1.0)));
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (scheduleAppointment3.EndTime >= A_1.Start && scheduleAppointment3.StartTime <= A_1.End.AddDays(1.0) && (scheduleAppointment3.Owner == A_3.Value || (A_3.Value != null && A_3.Value.Equals(scheduleAppointment3.Owner))) && this.a != null && this.Schedule.j(scheduleAppointment3))
						{
							arrayList.Add(scheduleAppointment3);
						}
					}
				}
			}
			if (A_2)
			{
				JNST comparer = new JNST();
				arrayList.Sort(comparer);
			}
			else
			{
				JNSY comparer2 = new JNSY();
				arrayList.Sort(comparer2);
			}
			return arrayList;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00026B0C File Offset: 0x00024D0C
		internal ArrayList a(ScheduleAppointment A_1, ScheduleAppointment A_2)
		{
			ArrayList arrayList = new ArrayList();
			if (A_1 == A_2)
			{
				arrayList.Add(A_1);
				return arrayList;
			}
			int num = 0;
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (num >= 2)
				{
					break;
				}
				if (A_1 == scheduleAppointment || A_2 == scheduleAppointment)
				{
					num++;
				}
				if (num > 0)
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			return arrayList;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00026B94 File Offset: 0x00024D94
		internal ArrayList a(ScheduleAppointment A_1, ScheduleAppointment A_2, object A_3)
		{
			ArrayList arrayList = new ArrayList();
			int num = 0;
			if (A_1 == A_2)
			{
				arrayList.Add(A_1);
				return arrayList;
			}
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (num >= 2)
				{
					break;
				}
				if (A_1 == scheduleAppointment || A_2 == scheduleAppointment)
				{
					num++;
				}
				if (num > 0 && (scheduleAppointment.Owner == A_3 || (scheduleAppointment.Owner != null && scheduleAppointment.Owner.Equals(A_3))))
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			return arrayList;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00026C3C File Offset: 0x00024E3C
		internal ArrayList a(DateRange A_1, object A_2)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.EndTime >= A_1.Start && scheduleAppointment.StartTime <= A_1.End)
				{
					ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment.Owner);
					if (scheduleAppointmentOwner != null && scheduleAppointmentOwner.a(A_2))
					{
						arrayList.Add(scheduleAppointment);
					}
				}
			}
			bool flag = false;
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(A_1);
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (this.a.p && scheduleAppointment3.EndTime >= A_1.Start && scheduleAppointment3.StartTime <= A_1.End)
						{
							ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment3.Owner);
							if (scheduleAppointmentOwner != null && scheduleAppointmentOwner.a(A_2))
							{
								flag = true;
								if (this.a != null && this.Schedule.j(scheduleAppointment3))
								{
									arrayList.Add(scheduleAppointment3);
								}
							}
						}
					}
				}
			}
			if (flag)
			{
				if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
				{
					JNSY comparer = new JNSY();
					arrayList.Sort(comparer);
				}
				else
				{
					JNST comparer2 = new JNST();
					arrayList.Sort(comparer2);
				}
			}
			return arrayList;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00026E54 File Offset: 0x00025054
		internal ArrayList a(DateRange A_1)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.EndTime >= A_1.Start && scheduleAppointment.StartTime <= A_1.End)
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			bool flag = false;
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(A_1);
				if (occurrences != null)
				{
					flag = true;
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (scheduleAppointment3.EndTime >= A_1.Start && scheduleAppointment3.StartTime <= A_1.End && this.a != null && this.Schedule.j(scheduleAppointment3))
						{
							arrayList.Add(scheduleAppointment3);
						}
					}
				}
			}
			if (flag)
			{
				if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
				{
					JNSY comparer = new JNSY();
					arrayList.Sort(comparer);
				}
				else
				{
					JNST comparer2 = new JNST();
					arrayList.Sort(comparer2);
				}
			}
			return arrayList;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00027014 File Offset: 0x00025214
		internal ArrayList b(DateRange A_1)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.Visible && scheduleAppointment.EndTime >= A_1.Start && scheduleAppointment.StartTime.Date <= A_1.End)
				{
					if (this.a.p)
					{
						ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment.Owner);
						if (scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible)
						{
							arrayList.Add(scheduleAppointment);
						}
					}
					else
					{
						arrayList.Add(scheduleAppointment);
					}
				}
			}
			bool flag = false;
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(new DateRange(A_1.Start, A_1.End.AddDays(1.0)));
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (scheduleAppointment3.EndTime >= A_1.Start && scheduleAppointment3.StartTime.Date <= A_1.End && this.a.p)
						{
							ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment3.Owner);
							if (scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible)
							{
								flag = true;
								if (this.Schedule.j(scheduleAppointment3))
								{
									arrayList.Add(scheduleAppointment3);
								}
							}
						}
						else
						{
							flag = true;
							if (this.a != null && this.Schedule.j(scheduleAppointment3))
							{
								arrayList.Add(scheduleAppointment3);
							}
						}
					}
				}
			}
			if (flag)
			{
				if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
				{
					JNSY comparer = new JNSY();
					arrayList.Sort(comparer);
				}
				else
				{
					JNST comparer2 = new JNST();
					arrayList.Sort(comparer2);
				}
			}
			return arrayList;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000272B8 File Offset: 0x000254B8
		private void a(object A_1, AppointmentChangeEventArgs A_2)
		{
			if (this.b.Contains(A_2.Appointment))
			{
				this.b.Remove(A_2.Appointment);
				JNSY a_ = new JNSY();
				this.b.Insert(this.a(A_2.Appointment, 0, this.b.Count - 1, a_, 0), A_2.Appointment);
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0002731C File Offset: 0x0002551C
		internal ScheduleAppointment a(DateTime A_1, DateTime A_2, object A_3)
		{
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.IsRecurring)
				{
					ScheduleAppointment[] occurrences = scheduleAppointment.RecurrencePattern.GetOccurrences(new DateRange(A_1, A_2));
					if (occurrences != null)
					{
						foreach (ScheduleAppointment scheduleAppointment2 in occurrences)
						{
							if (scheduleAppointment2.EndTime > A_1 && scheduleAppointment2.StartTime <= A_2 && (A_3 == null || (scheduleAppointment2.Owner != null && (scheduleAppointment2.Owner == A_3 || scheduleAppointment2.Owner.Equals(A_3)))) && this.a != null && this.Schedule.j(scheduleAppointment2))
							{
								return scheduleAppointment2;
							}
						}
					}
				}
				else if (scheduleAppointment.EndTime > A_1 && scheduleAppointment.StartTime <= A_2 && (A_3 == null || (scheduleAppointment.Owner != null && (scheduleAppointment.Owner == A_3 || scheduleAppointment.Owner.Equals(A_3)))))
				{
					return scheduleAppointment;
				}
			}
			return null;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0002745C File Offset: 0x0002565C
		internal ArrayList a(DateTime A_1, object A_2)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.Visible && scheduleAppointment.StartTime.Date <= A_1 && scheduleAppointment.EndTime >= A_1 && (scheduleAppointment.Owner == A_2 || (scheduleAppointment.Owner != null && scheduleAppointment.Owner.Equals(A_2))) && (!(scheduleAppointment.c == A_1) || !(scheduleAppointment.EndTime != scheduleAppointment.d)))
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			DateRange range = new DateRange(A_1.Date, A_1.Date.AddDays(1.0));
			foreach (object obj2 in this.a.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(range);
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if ((!(scheduleAppointment3.StartTime.Date <= A_1) || !(scheduleAppointment3.EndTime >= A_1) || !(scheduleAppointment3.c == A_1) || !(scheduleAppointment3.EndTime != scheduleAppointment3.d)) && (scheduleAppointment3.Owner == A_2 || (scheduleAppointment3.Owner != null && scheduleAppointment3.Owner.Equals(A_2))) && (!(scheduleAppointment3.c == A_1) || !(scheduleAppointment3.EndTime != scheduleAppointment3.d)) && this.a != null && this.a.j(scheduleAppointment3))
						{
							arrayList.Add(scheduleAppointment3);
						}
					}
				}
			}
			JNSY comparer = new JNSY();
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000276E4 File Offset: 0x000258E4
		internal ScheduleAppointment a(DateTime A_1)
		{
			return this.b(A_1, 0, this.b.Count - 1, null);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000276FC File Offset: 0x000258FC
		internal ScheduleAppointment b(DateTime A_1)
		{
			return this.a(A_1, 0, this.b.Count - 1, null);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00027714 File Offset: 0x00025914
		private ScheduleAppointment a(DateTime A_1, int A_2, int A_3, ScheduleAppointment A_4)
		{
			if (A_2 > A_3)
			{
				if (A_2 < this.b.Count)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)this.b[A_2];
					if ((A_4 == null || scheduleAppointment.StartTime > A_4.StartTime) && scheduleAppointment.StartTime.Date < A_1)
					{
						return scheduleAppointment;
					}
				}
				return A_4;
			}
			int num = (A_3 + A_2) / 2;
			ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)this.b[num];
			if (scheduleAppointment2.StartTime < A_1 && (A_4 == null || scheduleAppointment2.StartTime > A_4.StartTime))
			{
				A_4 = scheduleAppointment2;
			}
			if (scheduleAppointment2.StartTime == A_1)
			{
				if (num < this.b.Count)
				{
					return (ScheduleAppointment)this.b[num];
				}
				return null;
			}
			else
			{
				if (scheduleAppointment2.StartTime > A_1)
				{
					return this.a(A_1, A_2, num - 1, A_4);
				}
				return this.a(A_1, num + 1, A_3, A_4);
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00027814 File Offset: 0x00025A14
		private ScheduleAppointment b(DateTime A_1, int A_2, int A_3, ScheduleAppointment A_4)
		{
			if (A_2 > A_3)
			{
				if (A_2 < this.b.Count)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)this.b[A_2];
					if ((A_4 == null || scheduleAppointment.StartTime < A_4.StartTime) && scheduleAppointment.StartTime.Date > A_1)
					{
						return scheduleAppointment;
					}
				}
				return A_4;
			}
			int num = (A_3 + A_2) / 2;
			ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)this.b[num];
			if (scheduleAppointment2.StartTime > A_1 && (A_4 == null || scheduleAppointment2.StartTime < A_4.StartTime))
			{
				A_4 = scheduleAppointment2;
			}
			if (scheduleAppointment2.StartTime.Date == A_1)
			{
				if (num < this.b.Count)
				{
					return (ScheduleAppointment)this.b[num];
				}
				return null;
			}
			else
			{
				if (scheduleAppointment2.StartTime > A_1)
				{
					return this.b(A_1, A_2, num - 1, A_4);
				}
				return this.b(A_1, num + 1, A_3, A_4);
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0002791C File Offset: 0x00025B1C
		internal ArrayList a(DateTime A_1)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.Visible && scheduleAppointment.StartTime.Date <= A_1 && scheduleAppointment.EndTime >= A_1 && (!(scheduleAppointment.c == A_1) || !(scheduleAppointment.EndTime != scheduleAppointment.d)))
				{
					if (this.a.p)
					{
						ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment.Owner);
						if (scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible)
						{
							arrayList.Add(scheduleAppointment);
						}
					}
					else
					{
						arrayList.Add(scheduleAppointment);
					}
				}
			}
			DateRange range = new DateRange(A_1.Date, A_1.Date.AddDays(1.0));
			foreach (object obj2 in this.Schedule.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(range);
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (!(scheduleAppointment3.StartTime.Date <= A_1) || !(scheduleAppointment3.EndTime >= A_1) || !(scheduleAppointment3.c == A_1) || !(scheduleAppointment3.EndTime != scheduleAppointment3.d))
						{
							if (this.a.p)
							{
								ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment3.Owner);
								if ((scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible) && this.Schedule.j(scheduleAppointment3))
								{
									arrayList.Add(scheduleAppointment3);
								}
							}
							else if (this.a != null && this.a.j(scheduleAppointment3))
							{
								arrayList.Add(scheduleAppointment3);
							}
						}
					}
				}
			}
			JNSY comparer = new JNSY();
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00027BC0 File Offset: 0x00025DC0
		internal ArrayList b(DateTime A_1)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (!scheduleAppointment.IsRecurring && scheduleAppointment.StartTime.Date <= A_1 && scheduleAppointment.EndTime >= A_1 && (!(scheduleAppointment.c == A_1) || !(scheduleAppointment.EndTime != scheduleAppointment.d)))
				{
					if (this.a.p)
					{
						ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment.Owner);
						if (scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible)
						{
							arrayList.Add(scheduleAppointment);
						}
					}
					else
					{
						arrayList.Add(scheduleAppointment);
					}
				}
			}
			DateRange range = new DateRange(A_1.Date, A_1.Date.AddDays(1.0));
			foreach (object obj2 in this.Schedule.RecurrenceAppointments)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				ScheduleAppointment[] occurrences = scheduleAppointment2.RecurrencePattern.GetOccurrences(range);
				if (occurrences != null)
				{
					foreach (ScheduleAppointment scheduleAppointment3 in occurrences)
					{
						if (!(scheduleAppointment3.StartTime.Date <= A_1) || !(scheduleAppointment3.EndTime >= A_1) || !(scheduleAppointment3.c == A_1) || !(scheduleAppointment3.EndTime != scheduleAppointment3.d))
						{
							if (this.a.p)
							{
								ScheduleAppointmentOwner scheduleAppointmentOwner = this.a.a(scheduleAppointment3.Owner);
								if ((scheduleAppointmentOwner == null || scheduleAppointmentOwner.Visible) && this.Schedule.j(scheduleAppointment3))
								{
									arrayList.Add(scheduleAppointment3);
								}
							}
							else if (this.a != null && this.a.j(scheduleAppointment3))
							{
								arrayList.Add(scheduleAppointment3);
							}
						}
					}
				}
			}
			JNSY comparer = new JNSY();
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00027E5C File Offset: 0x0002605C
		internal void a(ScheduleAppointment A_1, EditType A_2)
		{
			this.a.a(this, A_1, A_2);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00027E6C File Offset: 0x0002606C
		internal void b()
		{
			this.a.m();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00027E79 File Offset: 0x00026079
		internal void b(ScheduleAppointment A_1)
		{
			this.a.v(A_1);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00027E88 File Offset: 0x00026088
		public void Clear()
		{
			this.a.P = false;
			for (int i = 0; i < this.a.Count; i++)
			{
				this.RemoveAt(i);
				i--;
			}
			this.a.P = true;
			this.a.at();
			this.b.Clear();
			this.c();
			this.a(null, EditType.Clear);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00027EF4 File Offset: 0x000260F4
		internal void c(ScheduleAppointment A_1)
		{
			if (!this.a || this.a.y(A_1))
			{
				A_1.a = this;
				if (this.a)
				{
					A_1.g = this.a.Count;
				}
				else if (A_1.f < 0)
				{
					A_1.f = this.a.Count;
				}
				JNSY a_ = new JNSY();
				this.a.Add(A_1);
				if (this.a)
				{
					this.a.w(A_1);
				}
				this.b.Insert(this.a(A_1, 0, this.b.Count - 1, a_, 0), A_1);
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00027FA0 File Offset: 0x000261A0
		internal void d(ScheduleAppointment A_1)
		{
			A_1.a = this;
			if (this.a)
			{
				A_1.g = this.a.Count;
			}
			else if (A_1.f < 0)
			{
				A_1.f = this.a.Count;
			}
			this.a.Add(A_1);
			JNSY a_ = new JNSY();
			this.b.Insert(this.a(A_1, 0, this.b.Count - 1, a_, 0), A_1);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00028020 File Offset: 0x00026220
		private int a(ScheduleAppointment A_1, int A_2, int A_3, JNSY A_4, int A_5)
		{
			if (A_2 > A_3)
			{
				return A_2;
			}
			A_5 = (A_3 + A_2) / 2;
			ScheduleAppointment x = (ScheduleAppointment)this.b[A_5];
			int num = A_4.Compare(x, A_1);
			if (num == 0)
			{
				return A_5;
			}
			if (num > 0)
			{
				return this.a(A_1, A_2, A_5 - 1, A_4, A_5);
			}
			return this.a(A_1, A_5 + 1, A_3, A_4, A_5);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00028084 File Offset: 0x00026284
		public void Add(DateTime appointmentStart)
		{
			ScheduleAppointment appointment = new ScheduleAppointment(appointmentStart);
			this.Add(appointment);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000280A0 File Offset: 0x000262A0
		public void Add(DateTime appointmentStart, DateTime appointmentEnd)
		{
			ScheduleAppointment appointment = new ScheduleAppointment(appointmentStart, appointmentEnd);
			this.Add(appointment);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000280BC File Offset: 0x000262BC
		public void Add(DateTime appointmentStart, DateTime appointmentEnd, string text)
		{
			ScheduleAppointment appointment = new ScheduleAppointment(appointmentStart, appointmentEnd, text);
			this.Add(appointment);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000280DC File Offset: 0x000262DC
		public void Add(DateTime appointmentStart, string text)
		{
			ScheduleAppointment appointment = new ScheduleAppointment(appointmentStart, text);
			this.Add(appointment);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000280F8 File Offset: 0x000262F8
		public void Add(ScheduleAppointment appointment)
		{
			if (appointment.a != null)
			{
				string message = global::a.a("");
				if (appointment.a == this)
				{
					message = global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				else
				{
					message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				throw new InvalidOperationException(message);
			}
			if (!this.a || this.a.y(appointment))
			{
				if (appointment.b())
				{
					if (appointment.DataRow is IEditableObject)
					{
						((IEditableObject)appointment.DataRow).EndEdit();
					}
					appointment.a.G = true;
					appointment.a(false);
					appointment.a = null;
					appointment.a = null;
				}
				if (appointment.Duration == TimeSpan.Zero && appointment.EndTime == DateTime.MinValue)
				{
					appointment.Duration = this.a;
				}
				appointment.a = this;
				if (this.a)
				{
					appointment.g = this.a.Count;
				}
				else
				{
					appointment.f = this.a.Count;
				}
				JNSY a_ = new JNSY();
				this.a.Add(appointment);
				this.b.Insert(this.a(appointment, 0, this.b.Count - 1, a_, 0), appointment);
				this.c();
				this.a(appointment, EditType.Add);
				if (this.a)
				{
					this.a.w(appointment);
					return;
				}
			}
			else if (appointment.b())
			{
				if (appointment.DataRow is IEditableObject)
				{
					((IEditableObject)appointment.DataRow).CancelEdit();
				}
				appointment.a.G = true;
				appointment.a(false);
				appointment.a = null;
				appointment.a = null;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000282A1 File Offset: 0x000264A1
		internal void c()
		{
			this.a.n = true;
			this.a.Invalidate();
		}

		// Token: 0x170000CC RID: 204
		public ScheduleAppointment this[int index]
		{
			get
			{
				return (ScheduleAppointment)this.a[index];
			}
		}

		// Token: 0x170000CD RID: 205
		public ScheduleAppointment this[string key]
		{
			get
			{
				foreach (object obj in this.a)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					if (string.Compare(scheduleAppointment.Key, key, true) == 0)
					{
						return scheduleAppointment;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00028358 File Offset: 0x00026558
		int IList.Add(object obj)
		{
			if (!(obj is ScheduleAppointment))
			{
				throw new ArgumentException();
			}
			this.Add((ScheduleAppointment)obj);
			return this.Count - 1;
		}

		// Token: 0x04000180 RID: 384
		private ArrayList a;

		// Token: 0x04000181 RID: 385
		internal ArrayList b = new ArrayList();

		// Token: 0x04000182 RID: 386
		private JNSY a = new JNSY();

		// Token: 0x04000183 RID: 387
		private TimeSpan a;

		// Token: 0x04000184 RID: 388
		private Schedule a;

		// Token: 0x04000185 RID: 389
		internal bool a = true;
	}
}
