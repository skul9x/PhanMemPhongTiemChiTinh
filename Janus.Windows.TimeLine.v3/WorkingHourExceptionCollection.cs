using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000070 RID: 112
	public class WorkingHourExceptionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x00035952 File Offset: 0x00033B52
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00035955 File Offset: 0x00033B55
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x00035958 File Offset: 0x00033B58
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗ");
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00035964 File Offset: 0x00033B64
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

		// Token: 0x0600096E RID: 2414 RVA: 0x00035A24 File Offset: 0x00033C24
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

		// Token: 0x0600096F RID: 2415 RVA: 0x00035A94 File Offset: 0x00033C94
		internal WorkingHourExceptionCollection(TimeLine timeLine)
		{
			this.a = timeLine;
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00035AA3 File Offset: 0x00033CA3
		public TimeLine TimeLine
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00035AAC File Offset: 0x00033CAC
		public void AddRange(WorkingHourException[] exceptions)
		{
			for (int i = 0; i < exceptions.Length; i++)
			{
				this.Add(exceptions[i]);
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00035AD0 File Offset: 0x00033CD0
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
			if (exception.TimeLine != this.a)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᓕᓘᓐᒉᓝᓘᒉᓘᓗᓎᒉᒽᓒᓖᓎᒵᓒᓗᓎ"));
			}
			throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓎᓡᓌᓎᓙᓝᓒᓘᓗᒉᓍᓊᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓘᓗᓌᓎ"));
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00035B29 File Offset: 0x00033D29
		public bool Contains(WorkingHourException exception)
		{
			return base.List.Contains(exception);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00035B37 File Offset: 0x00033D37
		public void Remove(WorkingHourException exception)
		{
			base.List.Remove(exception);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00035B48 File Offset: 0x00033D48
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				WorkingHourException exception = this[i];
				this.Remove(exception);
				i--;
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00035B80 File Offset: 0x00033D80
		protected override void OnRemoveComplete(int index, object value)
		{
			WorkingHourException ex = (WorkingHourException)value;
			ex.a = null;
			this.a();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00035BA4 File Offset: 0x00033DA4
		protected override void OnInsertComplete(int index, object value)
		{
			WorkingHourException ex = (WorkingHourException)value;
			ex.a = this;
			this.a();
		}

		// Token: 0x17000200 RID: 512
		public WorkingHourException this[int index]
		{
			get
			{
				return (WorkingHourException)base.List[index];
			}
		}

		// Token: 0x17000201 RID: 513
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

		// Token: 0x0600097A RID: 2426 RVA: 0x00035C60 File Offset: 0x00033E60
		internal void a()
		{
			if (this.a != null)
			{
				this.TimeLine.P();
			}
		}

		// Token: 0x040003ED RID: 1005
		private TimeLine a;
	}
}
