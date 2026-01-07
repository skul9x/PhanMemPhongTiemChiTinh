using System;

namespace SolrNet.Utils
{
	// Token: 0x02000150 RID: 336
	public static class F
	{
		// Token: 0x0600078F RID: 1935 RVA: 0x00022818 File Offset: 0x00020A18
		public static void DoNothing<T>(T a)
		{
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00022844 File Offset: 0x00020A44
		public static Func<T, Unit> ToFunc<T>(this Action<T> action)
		{
			return delegate(T x)
			{
				action(x);
				return null;
			};
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0002289C File Offset: 0x00020A9C
		public static Func<A, B, Unit> ToFunc<A, B>(this Action<A, B> action)
		{
			return delegate(A a, B b)
			{
				action(a, b);
				return null;
			};
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000228E0 File Offset: 0x00020AE0
		public static Action<A, B> ToAction<A, B>(this Func<A, B, Unit> f)
		{
			return delegate(A a, B b)
			{
				f(a, b);
			};
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002290C File Offset: 0x00020B0C
		public static Func<T> Func<T>(Func<T> f)
		{
			return f;
		}
	}
}
