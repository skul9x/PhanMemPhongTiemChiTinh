using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000054 RID: 84
	public class Seq<T> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00005FAD File Offset: 0x00004FAD
		public Seq(IEnumerable<T> items)
		{
			this.items = items;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00005FBC File Offset: 0x00004FBC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00005FC4 File Offset: 0x00004FC4
		public IEnumerator<T> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00005FD1 File Offset: 0x00004FD1
		public List<T> ToList()
		{
			return new List<T>(this.items);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00005FDE File Offset: 0x00004FDE
		public T[] ToArray()
		{
			return this.ToList().ToArray();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00005FEB File Offset: 0x00004FEB
		public Seq<T> Where(Predicate<T> predicate)
		{
			return new Seq<T>(Sequence.Where<T>(this.items, predicate));
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00005FFE File Offset: 0x00004FFE
		public bool Exists(Predicate<T> predicate)
		{
			return Sequence.Exists<T>(this.items, predicate);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000600C File Offset: 0x0000500C
		public bool ForAll(Predicate<T> predicate)
		{
			return Sequence.ForAll<T>(this.items, predicate);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000601A File Offset: 0x0000501A
		public Seq<TOut> Map<TOut>(Converter<T, TOut> converter)
		{
			return new Seq<TOut>(Sequence.Map<T, TOut>(this.items, converter));
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000602D File Offset: 0x0000502D
		public TDest Reduce<TDest>(TDest initialValue, Sequence.Reducer<T, TDest> reducer)
		{
			return Sequence.Reduce<T, TDest>(this.items, initialValue, reducer);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000603C File Offset: 0x0000503C
		public string ToString(string separator, Converter<T, string> converter)
		{
			return Sequence.ToString<T>(this.items, separator, converter);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000605A File Offset: 0x0000505A
		public string ToString(string separator)
		{
			return Sequence.ToString<T>(this.items, separator, (T item) => item.ToString());
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00006085 File Offset: 0x00005085
		public T First()
		{
			return Sequence.First<T>(this.items);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00006092 File Offset: 0x00005092
		public void ForEach(Action<T> action)
		{
			Sequence.ForEach<T>(this.items, action);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000060A0 File Offset: 0x000050A0
		public Seq<T> Concat(params IEnumerable<T>[] sequences)
		{
			IEnumerable<T>[] array = new IEnumerable<!0>[sequences.Length + 1];
			array[0] = this.items;
			for (int i = 0; i < sequences.Length; i++)
			{
				array[i + 1] = sequences[i];
			}
			return new Seq<T>(Sequence.Concat<T>(array));
		}

		// Token: 0x04000046 RID: 70
		private readonly IEnumerable<T> items;

		// Token: 0x04000047 RID: 71
		[CompilerGenerated]
		private static Converter<T, string> <>9__CachedAnonymousMethodDelegate1;
	}
}
