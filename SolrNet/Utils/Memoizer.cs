using System;
using System.Collections.Generic;

namespace SolrNet.Utils
{
	// Token: 0x0200014C RID: 332
	public class Memoizer
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x0002256C File Offset: 0x0002076C
		public static Converter<TArg, TResult> Memoize<TArg, TResult>(Converter<TArg, TResult> function)
		{
			Dictionary<TArg, TResult> results = new Dictionary<TArg, TResult>();
			return delegate(TArg key)
			{
				Dictionary<TArg, TResult> results;
				TResult result;
				lock (results)
				{
					TResult tresult;
					if (results.TryGetValue(key, out tresult))
					{
						result = tresult;
					}
					else
					{
						tresult = function(key);
						results.Add(key, tresult);
						result = tresult;
					}
				}
				return result;
			};
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00022638 File Offset: 0x00020838
		public static Func<TArg1, TArg2, TResult> Memoize2<TArg1, TArg2, TResult>(Func<TArg1, TArg2, TResult> function)
		{
			Dictionary<Memoizer.Tuple2<TArg1, TArg2>, TResult> results = new Dictionary<Memoizer.Tuple2<TArg1, TArg2>, TResult>();
			return delegate(TArg1 k1, TArg2 k2)
			{
				Dictionary<Memoizer.Tuple2<TArg1, TArg2>, TResult> results;
				TResult result;
				lock (results)
				{
					Memoizer.Tuple2<TArg1, TArg2> key = new Memoizer.Tuple2<TArg1, TArg2>(k1, k2);
					TResult tresult;
					if (results.TryGetValue(key, out tresult))
					{
						result = tresult;
					}
					else
					{
						tresult = function(k1, k2);
						results.Add(key, tresult);
						result = tresult;
					}
				}
				return result;
			};
		}

		// Token: 0x0200014D RID: 333
		private struct Tuple2<A, B>
		{
			// Token: 0x06000787 RID: 1927 RVA: 0x00022676 File Offset: 0x00020876
			public Tuple2(A first, B second)
			{
				this.first = first;
				this.second = second;
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x00022688 File Offset: 0x00020888
			public bool Equals(Memoizer.Tuple2<A, B> other)
			{
				return object.Equals(other.first, this.first) && object.Equals(other.second, this.second);
			}

			// Token: 0x06000789 RID: 1929 RVA: 0x000226D8 File Offset: 0x000208D8
			public override bool Equals(object obj)
			{
				return !object.ReferenceEquals(null, obj) && !(obj.GetType() != typeof(Memoizer.Tuple2<A, B>)) && this.Equals((Memoizer.Tuple2<A, B>)obj);
			}

			// Token: 0x0600078A RID: 1930 RVA: 0x00022728 File Offset: 0x00020928
			public override int GetHashCode()
			{
				A a = this.first;
				int num = a.GetHashCode() * 397;
				B b = this.second;
				return num ^ b.GetHashCode();
			}

			// Token: 0x040002AD RID: 685
			private readonly A first;

			// Token: 0x040002AE RID: 686
			private readonly B second;
		}
	}
}
