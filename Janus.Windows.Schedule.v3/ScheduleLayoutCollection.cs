using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200008C RID: 140
	public class ScheduleLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0005F1D0 File Offset: 0x0005D3D0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0005F1D3 File Offset: 0x0005D3D3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0005F1D6 File Offset: 0x0005D3D6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				ScheduleLayout scheduleLayout = new ScheduleLayout();
				propertyValue.DeserializeObject(scheduleLayout);
				this.Add(scheduleLayout);
				num++;
			}
			foreach (object obj in this)
			{
				ScheduleLayout scheduleLayout2 = (ScheduleLayout)obj;
				if (scheduleLayout2.a)
				{
					this.Schedule.CurrentLayout = scheduleLayout2;
				}
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0005F2AC File Offset: 0x0005D4AC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleLayout value = (ScheduleLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0005F31C File Offset: 0x0005D51C
		internal ScheduleLayoutCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0005F32B File Offset: 0x0005D52B
		internal ScheduleLayoutCollection(ScheduleLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0005F33A File Offset: 0x0005D53A
		internal ScheduleLayout a()
		{
			return this.a;
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0005F342 File Offset: 0x0005D542
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0005F34A File Offset: 0x0005D54A
		internal Schedule a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.b();
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0005F366 File Offset: 0x0005D566
		public void Add(ScheduleLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0005F378 File Offset: 0x0005D578
		public void AddRange(ScheduleLayout[] layouts)
		{
			foreach (ScheduleLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0005F3A0 File Offset: 0x0005D5A0
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(ScheduleLayout))
			{
				throw new InvalidCastException();
			}
			ScheduleLayout scheduleLayout = (ScheduleLayout)value;
			if (scheduleLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !scheduleLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0005F404 File Offset: 0x0005D604
		protected override void OnInsertComplete(int index, object value)
		{
			ScheduleLayout scheduleLayout = (ScheduleLayout)value;
			scheduleLayout.a(this);
			scheduleLayout.a();
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0005F425 File Offset: 0x0005D625
		public void Remove(ScheduleLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0005F434 File Offset: 0x0005D634
		protected override void OnRemoveComplete(int index, object value)
		{
			Schedule schedule = this.a();
			if (schedule != null && schedule.CurrentLayout == (ScheduleLayout)value)
			{
				schedule.CurrentLayout = null;
			}
			((ScheduleLayout)value).a(null);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0005F46C File Offset: 0x0005D66C
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				scheduleLayout.a(null);
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0005F4C0 File Offset: 0x0005D6C0
		public int IndexOf(ScheduleLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x17000266 RID: 614
		public ScheduleLayout this[int index]
		{
			get
			{
				return (ScheduleLayout)base.List[index];
			}
		}

		// Token: 0x17000267 RID: 615
		public ScheduleLayout this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
					if (string.Compare(scheduleLayout.Key, key, true) == 0)
					{
						return scheduleLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0005F54C File Offset: 0x0005D74C
		public bool Contains(ScheduleLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0005F55C File Offset: 0x0005D75C
		public bool Contains(string layoutKey)
		{
			foreach (object obj in this)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				if (string.Compare(scheduleLayout.Key, layoutKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0005F5C0 File Offset: 0x0005D7C0
		internal ScheduleLayout b()
		{
			foreach (object obj in this)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				ScheduleLayout scheduleLayout2 = scheduleLayout.b();
				if (scheduleLayout2 != null)
				{
					return scheduleLayout2;
				}
			}
			return null;
		}

		// Token: 0x040005F8 RID: 1528
		private ScheduleLayout a;

		// Token: 0x040005F9 RID: 1529
		private Schedule a;
	}
}
