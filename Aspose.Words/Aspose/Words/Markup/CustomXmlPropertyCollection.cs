using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.Markup
{
	// Token: 0x02000071 RID: 113
	public class CustomXmlPropertyCollection : IEnumerable
	{
		// Token: 0x06000648 RID: 1608 RVA: 0x0000F0B8 File Offset: 0x0000D2B8
		internal CustomXmlPropertyCollection()
		{
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x1700026D RID: 621
		public CustomXmlProperty this[string name]
		{
			get
			{
				return (CustomXmlProperty)this.f0001e8[name];
			}
		}

		// Token: 0x1700026E RID: 622
		public CustomXmlProperty this[int index]
		{
			get
			{
				return (CustomXmlProperty)this.f0001e8.GetByIndex(index);
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0000F104 File Offset: 0x0000D304
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.Values.GetEnumerator();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0000F118 File Offset: 0x0000D318
		public void Add(CustomXmlProperty property)
		{
			this.f0001e8.Add(property.Name, property);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000F12C File Offset: 0x0000D32C
		internal void m000c2f(CustomXmlProperty p0)
		{
			this.f0001e8[p0.Name] = p0;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0000F140 File Offset: 0x0000D340
		public bool Contains(string name)
		{
			return this.f0001e8.Contains(name);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000F150 File Offset: 0x0000D350
		public int IndexOfKey(string name)
		{
			return this.f0001e8.IndexOfKey(name);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000F160 File Offset: 0x0000D360
		public void Remove(string name)
		{
			this.f0001e8.Remove(name);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000F170 File Offset: 0x0000D370
		public void RemoveAt(int index)
		{
			this.f0001e8.RemoveAt(index);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0000F180 File Offset: 0x0000D380
		public void Clear()
		{
			this.f0001e8.Clear();
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0000F190 File Offset: 0x0000D390
		internal CustomXmlPropertyCollection m0000f3()
		{
			CustomXmlPropertyCollection customXmlPropertyCollection = new CustomXmlPropertyCollection();
			foreach (object obj in this)
			{
				CustomXmlProperty property = (CustomXmlProperty)obj;
				customXmlPropertyCollection.Add(property);
			}
			return customXmlPropertyCollection;
		}

		// Token: 0x040003CB RID: 971
		private readonly c00028d f0001e8 = new c00028d();
	}
}
