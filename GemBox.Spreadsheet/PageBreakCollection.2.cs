using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200018B RID: 395
	public abstract class PageBreakCollection<T> : PageBreakCollection, IEnumerable<T> where T : PageBreak
	{
		// Token: 0x06000CCD RID: 3277 RVA: 0x00048D06 File Offset: 0x00047D06
		internal PageBreakCollection()
		{
			this.a = new List<T>();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00048D1C File Offset: 0x00047D1C
		internal PageBreakCollection(PageBreakCollection<T> A_0)
		{
			Converter<T, T> converter = null;
			base..ctor();
			List<T> list = A_0.a;
			if (converter == null)
			{
				converter = new Converter<T, T>(this.a);
			}
			this.a = list.ConvertAll<T>(converter);
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00048D53 File Offset: 0x00047D53
		protected sealed override IList ItemsCore
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CD0 RID: 3280
		protected abstract T CreateItem(int breakIndex, int firstLimit, int lastLimit);

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000CD1 RID: 3281
		protected abstract int MaxLastLimit { get; }

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00048D5B File Offset: 0x00047D5B
		protected void Add(int breakIndex)
		{
			this.a.Add(this.CreateItem(breakIndex, 0, this.MaxLastLimit));
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00048D76 File Offset: 0x00047D76
		protected void Add(int breakIndex, int firstLimit, int lastLimit)
		{
			this.a.Add(this.CreateItem(breakIndex, firstLimit, lastLimit));
		}

		// Token: 0x17000150 RID: 336
		protected T this[int index]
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

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00048DBC File Offset: 0x00047DBC
		internal void b(T A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("Item cannot be null.");
			}
			this.a.Add(A_0);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00048DE0 File Offset: 0x00047DE0
		internal object[] a()
		{
			List<object> list = new List<object>();
			foreach (T t in this.a)
			{
				list.Add((ushort)t.a);
				list.Add((ushort)t.b);
				list.Add((ushort)t.c);
			}
			return new object[]
			{
				(ushort)this.a.Count,
				list.ToArray()
			};
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00048E9C File Offset: 0x00047E9C
		internal void a(object[] A_0)
		{
			int num = (int)((ushort)A_0[0]);
			object[] array = (object[])A_0[1];
			for (int i = 0; i < num; i++)
			{
				ushort breakIndex = (ushort)array[i * 3];
				ushort firstLimit = (ushort)array[i * 3 + 1];
				ushort lastLimit = (ushort)array[i * 3 + 2];
				this.a.Add(this.CreateItem((int)breakIndex, (int)firstLimit, (int)lastLimit));
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00048F04 File Offset: 0x00047F04
		internal bool a(int A_0)
		{
			PageBreakCollection<T>.<>c__DisplayClass3 CS$<>8__locals1 = new PageBreakCollection<T>.<>c__DisplayClass3();
			CS$<>8__locals1.a = A_0;
			return this.a.FindIndex(new Predicate<T>(CS$<>8__locals1.a)) >= 0;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00048F3B File Offset: 0x00047F3B
		public new IEnumerator<T> GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00048F4D File Offset: 0x00047F4D
		[CompilerGenerated]
		private T a(T A_0)
		{
			return this.CreateItem(A_0.a, A_0.b, A_0.c);
		}

		// Token: 0x04000851 RID: 2129
		private readonly List<T> a;
	}
}
