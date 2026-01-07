using System;
using System.Collections;
using System.Globalization;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200003C RID: 60
	public class TimeLineItemCollection : IList, ICollection, IEnumerable, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0002DA93 File Offset: 0x0002BC93
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0002DA96 File Offset: 0x0002BC96
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0002DA99 File Offset: 0x0002BC99
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002DAA8 File Offset: 0x0002BCA8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num])
			{
				TimeLineItem timeLineItem = new TimeLineItem();
				timeLineItem.a = this.a.ai().RootRow.NewRow;
				this.a.b(timeLineItem, propertyValue.GetLayoutReader());
				timeLineItem.a = this;
				propertyValue.DeserializeObject(timeLineItem);
				num++;
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002DB3C File Offset: 0x0002BD3C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			JanusRowCollection rows = this.a.ai().NonGroupedRootRow.Rows;
			int num = 0;
			foreach (object obj in ((IEnumerable)rows))
			{
				JanusRow a_ = (JanusRow)obj;
				TimeLineItem value = JNSL.a(a_);
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002DBD0 File Offset: 0x0002BDD0
		internal TimeLineItemCollection(TimeLine timeLine)
		{
			this.a = timeLine;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0002DBE0 File Offset: 0x0002BDE0
		public void Add(TimeLineItem item)
		{
			if (item.a != null)
			{
				string message = global::a.a("");
				if (item.a == this)
				{
					message = global::a.a("ᒽᓑᓒᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒲᓝᓎᓖᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				else
				{
					message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᒽᓒᓖᓎᒵᓒᓗᓎᒲᓝᓎᓖᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				throw new InvalidOperationException(message);
			}
			item.a = this.a.ai().RootRow.NewRow;
			item.a.BeginEdit();
			if (!this.a(item))
			{
				item.a.CancelEdit();
				item.a = null;
				return;
			}
			this.a.c(item);
			item.a = this;
			this.a(item);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0002DC84 File Offset: 0x0002BE84
		public int IndexOf(TimeLineItem item)
		{
			JanusRowManager nonGroupedRowManager = this.a.ai().NonGroupedRowManager;
			for (int i = 0; i < nonGroupedRowManager.Count; i++)
			{
				JanusDataRow janusDataRow = nonGroupedRowManager[i] as JanusDataRow;
				JNSG jnsg = (JNSG)janusDataRow.DataHolder.Tag;
				if (jnsg.a == item)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002DCE0 File Offset: 0x0002BEE0
		public void CopyTo(Array array, int index)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0002DD0E File Offset: 0x0002BF0E
		private IList a()
		{
			return this;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0002DD11 File Offset: 0x0002BF11
		private bool a(TimeLineItem A_1)
		{
			return this.a == null || this.a.a(A_1);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0002DD29 File Offset: 0x0002BF29
		private bool b(TimeLineItem A_1)
		{
			return this.a == null || this.a.e(A_1);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0002DD41 File Offset: 0x0002BF41
		private void a(TimeLineItem A_1)
		{
			if (this.a != null)
			{
				this.a.d(A_1);
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0002DD57 File Offset: 0x0002BF57
		private void b(TimeLineItem A_1)
		{
			if (this.a != null)
			{
				this.a.b(A_1);
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0002DD70 File Offset: 0x0002BF70
		internal ArrayList a(DateRange A_1)
		{
			if (!this.a.Created)
			{
				this.a.CreateControl();
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (timeLineItem.EndTime >= A_1.Start && timeLineItem.StartTime <= A_1.End)
				{
					arrayList.Add(timeLineItem);
				}
			}
			JNSAN comparer = new JNSAN();
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0002DE1C File Offset: 0x0002C01C
		public void Clear()
		{
			for (int i = 0; i < this.a().Count; i++)
			{
				TimeLineItem item = (TimeLineItem)this.a()[i];
				this.Remove(item);
				i--;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002DE5C File Offset: 0x0002C05C
		public void Remove(TimeLineItem item)
		{
			if (item.a == this && item.a != null && this.b(item))
			{
				item.a.Delete();
				this.b(item);
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002DE8A File Offset: 0x0002C08A
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002DE99 File Offset: 0x0002C099
		public bool Contains(TimeLineItem item)
		{
			return item.a == this;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0002DEA7 File Offset: 0x0002C0A7
		public TimeLine TimeLine
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000170 RID: 368
		public TimeLineItem this[int index]
		{
			get
			{
				return JNSL.a(this.a.ai().NonGroupedRowManager[index]);
			}
		}

		// Token: 0x17000171 RID: 369
		public TimeLineItem this[string key]
		{
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					TimeLineItem timeLineItem = this[i];
					if (string.Compare(timeLineItem.Key, key, true, CultureInfo.InvariantCulture) == 0)
					{
						return timeLineItem;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0002DF27 File Offset: 0x0002C127
		public int Count
		{
			get
			{
				return this.a.ai().NonGroupedRowManager.Count;
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002DF3E File Offset: 0x0002C13E
		int IList.Add(object item)
		{
			this.Add((TimeLineItem)item);
			return this.Count;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0002DF54 File Offset: 0x0002C154
		bool IList.Contains(object item)
		{
			foreach (object obj in ((IEnumerable)this.a.ai().NonGroupedRowManager))
			{
				JanusDataRow janusDataRow = (JanusDataRow)obj;
				JNSG jnsg = (JNSG)janusDataRow.DataHolder.Tag;
				if (jnsg.a == item)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0002DFD4 File Offset: 0x0002C1D4
		int IList.IndexOf(object item)
		{
			return this.IndexOf((TimeLineItem)item);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0002DFE2 File Offset: 0x0002C1E2
		void IList.Insert(int index, object item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0002DFEC File Offset: 0x0002C1EC
		void IList.Remove(object item)
		{
			TimeLineItem timeLineItem = item as TimeLineItem;
			if (timeLineItem != null)
			{
				this.Remove(timeLineItem);
			}
		}

		// Token: 0x17000173 RID: 371
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0002E01A File Offset: 0x0002C21A
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0002E01D File Offset: 0x0002C21D
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0002E020 File Offset: 0x0002C220
		object ICollection.SyncRoot
		{
			get
			{
				return ((ICollection)this.a.ai().NonGroupedRootRow).SyncRoot;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x0002E03C File Offset: 0x0002C23C
		bool ICollection.IsSynchronized
		{
			get
			{
				return ((ICollection)this.a.ai().NonGroupedRootRow).IsSynchronized;
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002E058 File Offset: 0x0002C258
		public IEnumerator GetEnumerator()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)this.a.ai().NonGroupedRowManager))
			{
				JanusDataRow janusDataRow = (JanusDataRow)obj;
				JNSG jnsg = (JNSG)janusDataRow.DataHolder.Tag;
				arrayList.Add(jnsg.a);
			}
			return arrayList.GetEnumerator();
		}

		// Token: 0x040002FD RID: 765
		private TimeLine a;
	}
}
