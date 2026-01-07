using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020000E6 RID: 230
	internal static class ReflectionContract
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00007B50 File Offset: 0x00005D50
		[Pure]
		public static bool TryGetIsInterface(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.IsInterface;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00007B84 File Offset: 0x00005D84
		[Pure]
		public static bool TryGetIsClass(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.IsClass;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00007BB8 File Offset: 0x00005DB8
		[Pure]
		public static bool TryGetIsValueType(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.IsValueType;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00007BEC File Offset: 0x00005DEC
		public static bool IsGenericType(Type type)
		{
			bool flag;
			return ReflectionContract.TryGetIsGenericType(type, out flag) && flag;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00007C08 File Offset: 0x00005E08
		public static bool TryGetIsGenericType(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.IsGenericType;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00007C3C File Offset: 0x00005E3C
		[Pure]
		public static bool TryGetIsGenericTypeDefinition(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.IsGenericTypeDefinition;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00007C70 File Offset: 0x00005E70
		[Pure]
		public static bool IsGenericTypeDefinition(Type type)
		{
			bool flag;
			return ReflectionContract.TryGetIsGenericTypeDefinition(type, out flag) && flag;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00007C8C File Offset: 0x00005E8C
		[Pure]
		public static bool TryGetContainsGenericParameters(Type type, out bool result)
		{
			bool result2;
			try
			{
				result = type.ContainsGenericParameters;
				result2 = true;
			}
			catch (NotSupportedException)
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00007CC0 File Offset: 0x00005EC0
		[Pure]
		public static bool ContainsGenericParameters(Type type)
		{
			bool flag;
			return ReflectionContract.TryGetContainsGenericParameters(type, out flag) && flag;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00007CDC File Offset: 0x00005EDC
		[Pure]
		public static bool IsClassOrValueType(Type type)
		{
			bool flag;
			bool flag2;
			return ReflectionContract.TryGetIsClass(type, out flag) && ReflectionContract.TryGetIsValueType(type, out flag2) && (flag2 || flag);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00007D08 File Offset: 0x00005F08
		[Pure]
		public static bool IsInterface(Type type)
		{
			bool flag;
			return ReflectionContract.TryGetIsInterface(type, out flag) && flag;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00007D24 File Offset: 0x00005F24
		[Pure]
		public static bool IsClassOrInterface(Type type)
		{
			bool flag;
			bool flag2;
			return ReflectionContract.TryGetIsClass(type, out flag) && ReflectionContract.TryGetIsInterface(type, out flag2) && (flag2 || flag);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00007D50 File Offset: 0x00005F50
		[Pure]
		public static bool IsClassOrInterfaceOrValueType(Type type)
		{
			bool flag;
			bool flag2;
			bool flag3;
			return ReflectionContract.TryGetIsClass(type, out flag) && ReflectionContract.TryGetIsInterface(type, out flag2) && ReflectionContract.TryGetIsValueType(type, out flag3) && (flag3 || flag || flag2);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00007D89 File Offset: 0x00005F89
		[Pure]
		public static bool IsTypeDefinition(Type type)
		{
			return ReflectionContract.IsGenericTypeDefinition(type) || !ReflectionContract.ContainsGenericParameters(type);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00007D9E File Offset: 0x00005F9E
		[Pure]
		public static bool IsDelegate(Type type)
		{
			return type.BaseType == typeof(Delegate) || type.BaseType == typeof(MulticastDelegate);
		}
	}
}
