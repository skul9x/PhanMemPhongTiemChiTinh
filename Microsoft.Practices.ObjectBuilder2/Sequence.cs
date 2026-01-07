using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000051 RID: 81
	public static class Sequence
	{
		// Token: 0x0600018F RID: 399 RVA: 0x000055DF File Offset: 0x000045DF
		public static List<T> ToList<T>(IEnumerable<T> seq)
		{
			return new List<T>(seq);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000579C File Offset: 0x0000479C
		public static IEnumerable<TResult> OfType<TResult>(IEnumerable source)
		{
			Sequence.<OfType>d__0<TResult> <OfType>d__ = new Sequence.<OfType>d__0<TResult>(-2);
			<OfType>d__.<>3__source = source;
			return <OfType>d__;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000057B9 File Offset: 0x000047B9
		public static T[] Collect<T>(params T[] arguments)
		{
			return arguments;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000057BC File Offset: 0x000047BC
		public static T[] ToArray<T>(IEnumerable<T> sequence)
		{
			List<T> list = new List<T>(sequence);
			return list.ToArray();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00005978 File Offset: 0x00004978
		public static IEnumerable<T> Where<T>(IEnumerable<T> sequence, Predicate<T> pred)
		{
			Sequence.<Where>d__6<T> <Where>d__ = new Sequence.<Where>d__6<T>(-2);
			<Where>d__.<>3__sequence = sequence;
			<Where>d__.<>3__pred = pred;
			return <Where>d__;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000599C File Offset: 0x0000499C
		public static bool Exists<T>(IEnumerable<T> sequence, Predicate<T> pred)
		{
			foreach (T obj in sequence)
			{
				if (pred(obj))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000059F0 File Offset: 0x000049F0
		public static bool ForAll<T>(IEnumerable<T> sequence, Predicate<T> pred)
		{
			foreach (T obj in sequence)
			{
				if (!pred(obj))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00005BDC File Offset: 0x00004BDC
		public static IEnumerable<TOut> Map<TIn, TOut>(IEnumerable<TIn> input, Converter<TIn, TOut> converter)
		{
			Sequence.<Map>d__b<TIn, TOut> <Map>d__b = new Sequence.<Map>d__b<TIn, TOut>(-2);
			<Map>d__b.<>3__input = input;
			<Map>d__b.<>3__converter = converter;
			return <Map>d__b;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00005C00 File Offset: 0x00004C00
		public static TDest Reduce<TSource, TDest>(IEnumerable<TSource> sequence, TDest initialValue, Sequence.Reducer<TSource, TDest> reducer)
		{
			TDest tdest = initialValue;
			foreach (TSource currentItem in sequence)
			{
				tdest = reducer(currentItem, tdest);
			}
			return tdest;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00005C84 File Offset: 0x00004C84
		public static string ToString<T>(IEnumerable<T> sequence, string separator, Converter<T, string> converter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Sequence.Reduce<T, StringBuilder>(sequence, stringBuilder, delegate(T item, StringBuilder accumulator)
			{
				if (accumulator.Length > 0)
				{
					accumulator.Append(separator);
				}
				accumulator.Append(converter(item));
				return accumulator;
			});
			return stringBuilder.ToString();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00005CD4 File Offset: 0x00004CD4
		public static string ToString<T>(IEnumerable<T> sequence, string separator)
		{
			return Sequence.ToString<T>(sequence, separator, (T item) => item.ToString());
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00005CEC File Offset: 0x00004CEC
		public static T First<T>(IEnumerable<T> sequence)
		{
			using (IEnumerator<T> enumerator = sequence.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			throw new InvalidOperationException("Sequence has no items");
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00005D40 File Offset: 0x00004D40
		public static void ForEach<TItem>(IEnumerable<TItem> sequence, Action<TItem> action)
		{
			foreach (TItem obj in sequence)
			{
				action(obj);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00005F80 File Offset: 0x00004F80
		public static IEnumerable<TItem> Concat<TItem>(params IEnumerable<TItem>[] sequences)
		{
			Sequence.<Concat>d__14<TItem> <Concat>d__ = new Sequence.<Concat>d__14<TItem>(-2);
			<Concat>d__.<>3__sequences = sequences;
			return <Concat>d__;
		}

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600019F RID: 415
		public delegate TDest Reducer<TSource, TDest>(TSource currentItem, TDest accumulator);
	}
}
