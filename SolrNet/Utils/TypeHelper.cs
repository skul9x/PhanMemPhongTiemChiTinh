using System;
using System.ComponentModel;

namespace SolrNet.Utils
{
	// Token: 0x0200014E RID: 334
	public static class TypeHelper
	{
		// Token: 0x0600078B RID: 1931 RVA: 0x0002276C File Offset: 0x0002096C
		public static Type GetUnderlyingNullableType(Type t)
		{
			Type result;
			if (!TypeHelper.IsNullableType(t))
			{
				result = t;
			}
			else
			{
				NullableConverter nullableConverter = new NullableConverter(t);
				result = nullableConverter.UnderlyingType;
			}
			return result;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0002279C File Offset: 0x0002099C
		public static bool IsNullableType(Type theType)
		{
			return theType.IsGenericType && theType.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000227D0 File Offset: 0x000209D0
		public static bool IsGenericAssignableFrom(Type t, Type other)
		{
			bool result;
			if (other.GetGenericArguments().Length != t.GetGenericArguments().Length)
			{
				result = false;
			}
			else
			{
				Type type = t.MakeGenericType(other.GetGenericArguments());
				result = type.IsAssignableFrom(other);
			}
			return result;
		}
	}
}
