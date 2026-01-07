using System;
using System.Collections;
using System.Collections.Generic;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000BF RID: 191
	public class RecurrenceExceptionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0006ACB2 File Offset: 0x00068EB2
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0006ACB5 File Offset: 0x00068EB5
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0006ACB8 File Offset: 0x00068EB8
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ");
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0006ACC4 File Offset: 0x00068EC4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			PropertyValue propertyValue = info[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num];
			List<RecurrenceException> list = new List<RecurrenceException>();
			using (IEnumerator enumerator = base.List.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					RecurrenceException item = (RecurrenceException)obj;
					list.Add(item);
				}
				goto IL_122;
			}
			IL_6A:
			RecurrenceException ex = new RecurrenceException();
			ex.a = this.a;
			ex.a = false;
			propertyValue.DeserializeObject(ex);
			if (this.a != null)
			{
				RecurrenceException ex2 = this[ex.OriginalDate];
				if (ex2 == null)
				{
					ex.a = true;
					propertyValue.DeserializeObject(ex);
					base.List.Add(ex);
				}
				else
				{
					list.Remove(ex2);
					propertyValue.DeserializeObject(ex2);
				}
			}
			else
			{
				ex.a = true;
				propertyValue.DeserializeObject(ex);
				base.List.Add(ex);
			}
			ex.a = true;
			num++;
			propertyValue = info[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num];
			IL_122:
			if (propertyValue == null)
			{
				foreach (RecurrenceException ex3 in list)
				{
					if (this.Contains(ex3))
					{
						base.List.Remove(ex3);
					}
				}
				return;
			}
			goto IL_6A;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0006AE58 File Offset: 0x00069058
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				RecurrenceException value = (RecurrenceException)obj;
				info.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0006AEC8 File Offset: 0x000690C8
		internal RecurrenceExceptionCollection(RecurrencePattern pattern)
		{
			this.a = pattern;
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0006AED7 File Offset: 0x000690D7
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Schedule;
				}
				return null;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0006AEEE File Offset: 0x000690EE
		public RecurrencePattern RecurrencePattern
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0006AEF6 File Offset: 0x000690F6
		internal void a(RecurrenceException A_1)
		{
			A_1.Appointment.a = RecurrenceState.Exception;
			base.List.Add(A_1);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0006AF11 File Offset: 0x00069111
		internal void b(RecurrenceException A_1)
		{
			if (base.List.Contains(A_1))
			{
				base.List.Remove(A_1);
			}
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0006AF2D File Offset: 0x0006912D
		public void Remove(ScheduleAppointment exception)
		{
			if (exception.a() != null && base.List.Contains(exception.a()))
			{
				base.List.Remove(exception.a());
			}
		}

		// Token: 0x17000286 RID: 646
		public RecurrenceException this[int index]
		{
			get
			{
				return (RecurrenceException)base.List[index];
			}
		}

		// Token: 0x17000287 RID: 647
		public RecurrenceException this[DateTime date]
		{
			get
			{
				foreach (object obj in base.List)
				{
					RecurrenceException ex = (RecurrenceException)obj;
					if (date == ex.OriginalDate)
					{
						return ex;
					}
				}
				return null;
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0006AFD8 File Offset: 0x000691D8
		internal RecurrenceExceptionCollection a(DateRange A_1)
		{
			RecurrenceExceptionCollection recurrenceExceptionCollection = new RecurrenceExceptionCollection(null);
			foreach (object obj in base.List)
			{
				RecurrenceException ex = (RecurrenceException)obj;
				ScheduleAppointment appointment = ex.Appointment;
				if (appointment.EndTime >= A_1.Start && appointment.StartTime <= A_1.End)
				{
					recurrenceExceptionCollection.List.Add(ex);
				}
			}
			return recurrenceExceptionCollection;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0006B074 File Offset: 0x00069274
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				base.RemoveAt(i);
				i--;
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0006B0A2 File Offset: 0x000692A2
		public bool Contains(RecurrenceException exception)
		{
			return base.List.Contains(exception);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0006B0B0 File Offset: 0x000692B0
		protected override void OnRemoveComplete(int index, object value)
		{
			RecurrenceException ex = (RecurrenceException)value;
			if (this.Schedule != null)
			{
				this.Schedule.s(ex.Appointment);
			}
		}

		// Token: 0x04000702 RID: 1794
		private RecurrencePattern a;
	}
}
