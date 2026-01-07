using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000045 RID: 69
	public class WorkingHourExceptionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00047167 File Offset: 0x00045367
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x0004716A File Offset: 0x0004536A
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0004716D File Offset: 0x0004536D
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ");
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0004717C File Offset: 0x0004537C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num])
			{
				WorkingHourException ex = new WorkingHourException();
				base.InnerList.Add(ex);
				ex.a = this;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0004723C File Offset: 0x0004543C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				WorkingHourException value = (WorkingHourException)obj;
				info.AddValue(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000472AC File Offset: 0x000454AC
		internal WorkingHourExceptionCollection(JNSL owner)
		{
			this.a = owner;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x000472BB File Offset: 0x000454BB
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

		// Token: 0x060008F0 RID: 2288 RVA: 0x000472D4 File Offset: 0x000454D4
		public void AddRange(WorkingHourException[] exceptions)
		{
			int i = 0;
			while (i < exceptions.Length)
			{
				WorkingHourException ex = exceptions[i];
				if (ex == null)
				{
					throw new ArgumentNullException();
				}
				if (ex.a != null)
				{
					if (ex.Schedule != this.Schedule)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᓕᓘᓐᒉᓝᓘᒉᓘᓗᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎ"));
					}
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓘᓗᓌᓎ"));
				}
				else
				{
					base.InnerList.Add(ex);
					ex.a = this;
					i++;
				}
			}
			this.a();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0004734C File Offset: 0x0004554C
		public void Add(WorkingHourException exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException();
			}
			if (exception.a == null)
			{
				base.List.Add(exception);
				return;
			}
			if (exception.Schedule != this.Schedule)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᓕᓘᓐᒉᓝᓘᒉᓘᓗᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎ"));
			}
			throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓘᓗᓌᓎ"));
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000473A5 File Offset: 0x000455A5
		public bool Contains(WorkingHourException exception)
		{
			return base.List.Contains(exception);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000473B3 File Offset: 0x000455B3
		public void Remove(WorkingHourException exception)
		{
			base.List.Remove(exception);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000473C4 File Offset: 0x000455C4
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				WorkingHourException ex = this[i];
				base.InnerList.Remove(ex);
				ex.a = null;
				i--;
			}
			this.a();
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0004740C File Offset: 0x0004560C
		protected override void OnRemoveComplete(int index, object value)
		{
			WorkingHourException ex = (WorkingHourException)value;
			ex.a = null;
			this.a();
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00047430 File Offset: 0x00045630
		protected override void OnInsertComplete(int index, object value)
		{
			WorkingHourException ex = (WorkingHourException)value;
			ex.a = this;
			this.a();
		}

		// Token: 0x170001C2 RID: 450
		public WorkingHourException this[int index]
		{
			get
			{
				return (WorkingHourException)base.List[index];
			}
		}

		// Token: 0x170001C3 RID: 451
		public WorkingHourException this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WorkingHourException ex = (WorkingHourException)obj;
					if (ex.Key == key)
					{
						return ex;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000474EC File Offset: 0x000456EC
		internal void a()
		{
			if (this.Schedule != null)
			{
				this.Schedule.z = true;
				this.Schedule.@as();
				return;
			}
			if (this.a != null)
			{
				this.a.InvalidateHour();
			}
		}

		// Token: 0x040003DB RID: 987
		private JNSL a;
	}
}
