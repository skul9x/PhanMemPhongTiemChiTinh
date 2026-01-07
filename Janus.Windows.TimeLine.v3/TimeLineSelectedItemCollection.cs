using System;
using System.Collections;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200009D RID: 157
	public class TimeLineSelectedItemCollection : ICollection, IEnumerable
	{
		// Token: 0x06000B4E RID: 2894 RVA: 0x000460A6 File Offset: 0x000442A6
		internal TimeLineSelectedItemCollection(TimeLine timeLine)
		{
			this.a = new ArrayList();
			this.a = timeLine;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000460C0 File Offset: 0x000442C0
		public bool Contains(ITimeLineObject item)
		{
			return this.a.Contains(item);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000460D0 File Offset: 0x000442D0
		public void Clear()
		{
			if (this.a.Count > 0)
			{
				foreach (object obj in this.a)
				{
					ITimeLineObject timeLineObject = (ITimeLineObject)obj;
					timeLineObject.Selected = false;
				}
				this.a.Clear();
				this.a();
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00046148 File Offset: 0x00044348
		private void a()
		{
			this.a.Invalidate();
			this.a.o();
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00046160 File Offset: 0x00044360
		public void Remove(ITimeLineObject item)
		{
			if (this.a.Contains(item))
			{
				item.Selected = false;
				this.a.Remove(item);
				this.a();
			}
		}

		// Token: 0x17000227 RID: 551
		public ITimeLineObject this[int index]
		{
			get
			{
				return (ITimeLineObject)this.a[index];
			}
		}

		// Token: 0x17000228 RID: 552
		public ITimeLineObject this[string key]
		{
			get
			{
				foreach (object obj in this.a)
				{
					TimeLineItem timeLineItem = (TimeLineItem)obj;
					if (timeLineItem.Key == key)
					{
						return timeLineItem;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00046224 File Offset: 0x00044424
		public void Add(ITimeLineObject item)
		{
			if (!this.a.Contains(item))
			{
				item.Selected = true;
				this.a.Add(item);
				this.a();
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0004624E File Offset: 0x0004444E
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0004625B File Offset: 0x0004445B
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00046268 File Offset: 0x00044468
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00046277 File Offset: 0x00044477
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00046284 File Offset: 0x00044484
		public bool IsReadOnly
		{
			get
			{
				return this.a.IsReadOnly;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00046291 File Offset: 0x00044491
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x04000557 RID: 1367
		private ArrayList a;

		// Token: 0x04000558 RID: 1368
		internal TimeLine a;
	}
}
