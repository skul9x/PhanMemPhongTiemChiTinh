using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS025;

namespace Aspose.Words.Properties
{
	// Token: 0x0200063B RID: 1595
	public abstract class DocumentPropertyCollection : IEnumerable
	{
		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06003D80 RID: 15744 RVA: 0x001433B8 File Offset: 0x001415B8
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x17000E62 RID: 3682
		public virtual DocumentProperty this[string name]
		{
			get
			{
				c0001c3.m000651(name, "name");
				return (DocumentProperty)this.f0001e8[name];
			}
		}

		// Token: 0x17000E63 RID: 3683
		public DocumentProperty this[int index]
		{
			get
			{
				return (DocumentProperty)this.f0001e8.GetByIndex(index);
			}
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x001433FC File Offset: 0x001415FC
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.Values.GetEnumerator();
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x00143410 File Offset: 0x00141610
		internal DocumentProperty m000063(enum0000a5 p0, int p1, string p2, object p3)
		{
			DocumentProperty documentProperty = new DocumentProperty(p0, p1, p2, p3);
			this.f0001e8.Add(p2, documentProperty);
			return documentProperty;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x00143438 File Offset: 0x00141638
		public bool Contains(string name)
		{
			return this.f0001e8.Contains(name);
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x00143448 File Offset: 0x00141648
		public int IndexOf(string name)
		{
			return this.f0001e8.IndexOfKey(name);
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x00143458 File Offset: 0x00141658
		public void Remove(string name)
		{
			c0001c3.m000651(name, "name");
			this.f0001e8.Remove(name);
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x00143474 File Offset: 0x00141674
		public void RemoveAt(int index)
		{
			this.f0001e8.RemoveAt(index);
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x00143484 File Offset: 0x00141684
		public void Clear()
		{
			this.f0001e8.Clear();
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x00143494 File Offset: 0x00141694
		internal virtual DocumentPropertyCollection m0000f3()
		{
			DocumentPropertyCollection documentPropertyCollection = (DocumentPropertyCollection)base.MemberwiseClone();
			documentPropertyCollection.f0001e8 = new c00028d(false);
			for (int i = 0; i < this.f0001e8.Count; i++)
			{
				DocumentProperty documentProperty = (DocumentProperty)this.f0001e8.GetByIndex(i);
				documentPropertyCollection.f0001e8.Add(this.f0001e8.GetKey(i), documentProperty.m0000f3());
			}
			return documentPropertyCollection;
		}

		// Token: 0x04002C2E RID: 11310
		private c00028d f0001e8 = new c00028d(false);
	}
}
