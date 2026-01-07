using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200001F RID: 31
	public class TimeLineFormatConditionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00024404 File Offset: 0x00022604
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00024407 File Offset: 0x00022607
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0002440A File Offset: 0x0002260A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00024418 File Offset: 0x00022618
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				TimeLineFormatCondition timeLineFormatCondition = new TimeLineFormatCondition();
				base.InnerList.Add(timeLineFormatCondition);
				timeLineFormatCondition.a(this);
				timeLineFormatCondition.b = num;
				num++;
				propertyValue.DeserializeObject(timeLineFormatCondition);
			}
			this.a();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00024498 File Offset: 0x00022698
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineFormatCondition value = (TimeLineFormatCondition)obj;
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00024508 File Offset: 0x00022708
		internal TimeLineFormatConditionCollection(TimeLine timeLine)
		{
			this.a = timeLine;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00024518 File Offset: 0x00022718
		public void Add(TimeLineFormatCondition condition)
		{
			if (condition == null)
			{
				throw new ArgumentNullException();
			}
			if (condition.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (!condition.a(this.a))
			{
				throw new ArgumentException();
			}
			condition.b = base.List.Count;
			base.InnerList.Add(condition);
			condition.a(this);
			this.a();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0002457C File Offset: 0x0002277C
		public void AddRange(TimeLineFormatCondition[] conditions)
		{
			for (int i = 0; i < conditions.Length; i++)
			{
				if (conditions[i] != null)
				{
					base.InnerList.Add(conditions[i]);
					conditions[i].b = base.Count - 1;
					conditions[i].a(this);
				}
			}
			this.a();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000245CA File Offset: 0x000227CA
		internal void a()
		{
			this.a.Invalidate();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000245D8 File Offset: 0x000227D8
		public new void RemoveAt(int index)
		{
			TimeLineFormatCondition condition = this[index];
			this.Remove(condition);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000245F4 File Offset: 0x000227F4
		public void Remove(TimeLineFormatCondition condition)
		{
			if (condition == null)
			{
				throw new ArgumentNullException();
			}
			base.InnerList.Remove(condition);
			condition.a(null);
			this.b();
			this.a();
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00024620 File Offset: 0x00022820
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].b = i;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0002464C File Offset: 0x0002284C
		protected override void OnClear()
		{
			base.OnClear();
			foreach (object obj in this)
			{
				TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
				timeLineFormatCondition.a(null);
				timeLineFormatCondition.b = -1;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000246B0 File Offset: 0x000228B0
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x1700010C RID: 268
		public TimeLineFormatCondition this[int index]
		{
			get
			{
				return (TimeLineFormatCondition)base.InnerList[index];
			}
		}

		// Token: 0x1700010D RID: 269
		public TimeLineFormatCondition this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
					if (string.Compare(timeLineFormatCondition.Key, key, true) == 0)
					{
						return timeLineFormatCondition;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x0400020E RID: 526
		internal TimeLine a;
	}
}
