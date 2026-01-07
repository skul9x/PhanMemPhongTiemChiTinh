using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000041 RID: 65
	public class TimeLineLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0002ED70 File Offset: 0x0002CF70
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0002ED73 File Offset: 0x0002CF73
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0002ED76 File Offset: 0x0002CF76
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002ED84 File Offset: 0x0002CF84
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				TimeLineLayout timeLineLayout = new TimeLineLayout();
				this.Add(timeLineLayout);
				propertyValue.DeserializeObject(timeLineLayout);
				num++;
			}
			foreach (object obj in this)
			{
				TimeLineLayout timeLineLayout2 = (TimeLineLayout)obj;
				if (timeLineLayout2.a)
				{
					this.b().CurrentLayout = timeLineLayout2;
				}
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002EE4C File Offset: 0x0002D04C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineLayout value = (TimeLineLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002EEBC File Offset: 0x0002D0BC
		internal TimeLineLayoutCollection(TimeLine timeLine)
		{
			this.a = timeLine;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002EECB File Offset: 0x0002D0CB
		internal TimeLineLayoutCollection(TimeLineLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002EEDA File Offset: 0x0002D0DA
		internal TimeLineLayout a()
		{
			return this.a;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002EEE2 File Offset: 0x0002D0E2
		internal TimeLine a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.a();
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002EEFE File Offset: 0x0002D0FE
		internal TimeLine b()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002EF24 File Offset: 0x0002D124
		public void Add(TimeLineLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002EF34 File Offset: 0x0002D134
		public void AddRange(TimeLineLayout[] layouts)
		{
			foreach (TimeLineLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002EF5C File Offset: 0x0002D15C
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(TimeLineLayout))
			{
				throw new ArgumentException();
			}
			TimeLineLayout timeLineLayout = (TimeLineLayout)value;
			if (timeLineLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !timeLineLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002EFBF File Offset: 0x0002D1BF
		protected override void OnInsertComplete(int index, object value)
		{
			((TimeLineLayout)value).a(this);
			((TimeLineLayout)value).a();
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002EFD8 File Offset: 0x0002D1D8
		public void Remove(TimeLineLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002EFE8 File Offset: 0x0002D1E8
		protected override void OnRemoveComplete(int index, object value)
		{
			TimeLine timeLine = this.a();
			if (timeLine != null && timeLine.CurrentLayout == (TimeLineLayout)value)
			{
				timeLine.CurrentLayout = null;
			}
			((TimeLineLayout)value).a(null);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0002F020 File Offset: 0x0002D220
		internal TimeLineLayout b()
		{
			foreach (object obj in this)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				TimeLineLayout timeLineLayout2 = timeLineLayout.b();
				if (timeLineLayout2 != null)
				{
					return timeLineLayout2;
				}
			}
			return null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002F084 File Offset: 0x0002D284
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				timeLineLayout.a(null);
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002F0D8 File Offset: 0x0002D2D8
		public int IndexOf(TimeLineLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x1700018B RID: 395
		public TimeLineLayout this[int index]
		{
			get
			{
				return (TimeLineLayout)base.List[index];
			}
		}

		// Token: 0x1700018C RID: 396
		public TimeLineLayout this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
					if (string.Compare(timeLineLayout.Key, key, true) == 0)
					{
						return timeLineLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0002F164 File Offset: 0x0002D364
		public bool Contains(TimeLineLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0002F174 File Offset: 0x0002D374
		public bool Contains(string layoutKey)
		{
			foreach (object obj in this)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				if (string.Compare(timeLineLayout.Key, layoutKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000339 RID: 825
		private TimeLineLayout a;

		// Token: 0x0400033A RID: 826
		private TimeLine a;
	}
}
