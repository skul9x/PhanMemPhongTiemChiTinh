using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000679 RID: 1657
	public class VariableCollection : IEnumerable
	{
		// Token: 0x06004024 RID: 16420 RVA: 0x001483F4 File Offset: 0x001465F4
		internal VariableCollection()
		{
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x00148408 File Offset: 0x00146608
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x17000F53 RID: 3923
		public string this[string name]
		{
			get
			{
				c0001c3.m000651(name, "name");
				return (string)this.f0001e8[name];
			}
			set
			{
				c0001c3.m000651(name, "name");
				this.f0001e8[name] = value;
			}
		}

		// Token: 0x17000F54 RID: 3924
		public string this[int index]
		{
			get
			{
				return (string)this.f0001e8.GetByIndex(index);
			}
			set
			{
				this.f0001e8.SetByIndex(index, value);
			}
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x00148478 File Offset: 0x00146678
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.GetEnumerator();
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x00148488 File Offset: 0x00146688
		public void Add(string name, string value)
		{
			this.f0001e8.Add(name, value);
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x00148498 File Offset: 0x00146698
		public bool Contains(string name)
		{
			return this.f0001e8.Contains(name);
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x001484A8 File Offset: 0x001466A8
		public int IndexOfKey(string name)
		{
			return this.f0001e8.IndexOfKey(name);
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x001484B8 File Offset: 0x001466B8
		public void Remove(string name)
		{
			this.f0001e8.Remove(name);
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x001484C8 File Offset: 0x001466C8
		public void RemoveAt(int index)
		{
			this.f0001e8.RemoveAt(index);
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x001484D8 File Offset: 0x001466D8
		public void Clear()
		{
			this.f0001e8.Clear();
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x001484E8 File Offset: 0x001466E8
		internal VariableCollection m0000f3()
		{
			VariableCollection variableCollection = new VariableCollection();
			foreach (object obj in this)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				variableCollection.Add((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
			return variableCollection;
		}

		// Token: 0x04002EB1 RID: 11953
		private readonly c00028d f0001e8 = new c00028d(false);
	}
}
