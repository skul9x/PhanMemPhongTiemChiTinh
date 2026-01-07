using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000150 RID: 336
	public sealed class DefinedNameCollection : IEnumerable<DefinedName>
	{
		// Token: 0x06000B06 RID: 2822 RVA: 0x000439FE File Offset: 0x000429FE
		internal DefinedNameCollection()
		{
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00043A11 File Offset: 0x00042A11
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00043A1E File Offset: 0x00042A1E
		public int AddDefinedName(string name, string value, int localSheetIndex)
		{
			this.a.Add(new DefinedName(name, value, localSheetIndex));
			return this.a.Count - 1;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00043A40 File Offset: 0x00042A40
		public void RemoveDefinedName(string definedName)
		{
			DefinedNameCollection.b b = new DefinedNameCollection.b();
			b.a = definedName;
			this.a.RemoveAll(new Predicate<DefinedName>(b.a));
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00043A72 File Offset: 0x00042A72
		public void RemoveDefinedNameAt(int index)
		{
			this.a.RemoveAt(index);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00043A80 File Offset: 0x00042A80
		public void Clear()
		{
			this.a.Clear();
		}

		// Token: 0x170000D7 RID: 215
		public DefinedName this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Value cannot be null.");
				}
				this.a[index] = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		public DefinedName this[string definedName]
		{
			get
			{
				DefinedNameCollection.a a = new DefinedNameCollection.a();
				a.a = definedName;
				return this.a.Find(new Predicate<DefinedName>(a.a));
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00043AE9 File Offset: 0x00042AE9
		public IEnumerator<DefinedName> GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00043AFB File Offset: 0x00042AFB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000790 RID: 1936
		private readonly List<DefinedName> a = new List<DefinedName>();

		// Token: 0x02000151 RID: 337
		[CompilerGenerated]
		private sealed class b
		{
			// Token: 0x06000B12 RID: 2834 RVA: 0x00043B0B File Offset: 0x00042B0B
			public bool a(DefinedName A_0)
			{
				return string.Equals(A_0.Name, this.a, StringComparison.Ordinal);
			}

			// Token: 0x04000791 RID: 1937
			public string a;
		}

		// Token: 0x02000152 RID: 338
		[CompilerGenerated]
		private sealed class a
		{
			// Token: 0x06000B14 RID: 2836 RVA: 0x00043B27 File Offset: 0x00042B27
			public bool a(DefinedName A_0)
			{
				return string.Equals(A_0.Name, this.a, StringComparison.Ordinal);
			}

			// Token: 0x04000792 RID: 1938
			public string a;
		}
	}
}
