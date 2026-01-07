using System;
using System.Collections;

namespace Aspose.Words.Reporting
{
	// Token: 0x0200064D RID: 1613
	public class MappedDataFieldCollection : IEnumerable
	{
		// Token: 0x06003DF9 RID: 15865 RVA: 0x001445FC File Offset: 0x001427FC
		internal MappedDataFieldCollection()
		{
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x00144610 File Offset: 0x00142810
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x17000E87 RID: 3719
		public string this[string documentFieldName]
		{
			get
			{
				return (string)this.f0001e8[documentFieldName];
			}
			set
			{
				this.f0001e8[documentFieldName] = value;
			}
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x00144644 File Offset: 0x00142844
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.GetEnumerator();
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x00144654 File Offset: 0x00142854
		public void Add(string documentFieldName, string dataSourceFieldName)
		{
			this.f0001e8.Add(documentFieldName, dataSourceFieldName);
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x00144664 File Offset: 0x00142864
		public bool ContainsKey(string documentFieldName)
		{
			return this.f0001e8.ContainsKey(documentFieldName);
		}

		// Token: 0x06003E00 RID: 15872 RVA: 0x00144674 File Offset: 0x00142874
		public bool ContainsValue(string dataSourceFieldName)
		{
			return this.f0001e8.ContainsValue(dataSourceFieldName);
		}

		// Token: 0x06003E01 RID: 15873 RVA: 0x00144684 File Offset: 0x00142884
		public void Remove(string documentFieldName)
		{
			this.f0001e8.Remove(documentFieldName);
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x00144694 File Offset: 0x00142894
		public void Clear()
		{
			this.f0001e8.Clear();
		}

		// Token: 0x04002C7C RID: 11388
		private readonly Hashtable f0001e8 = new Hashtable();
	}
}
