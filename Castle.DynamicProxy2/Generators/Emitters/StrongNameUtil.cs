using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200003B RID: 59
	public static class StrongNameUtil
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00004D8C File Offset: 0x00003D8C
		public static bool IsAssemblySigned(Assembly assembly)
		{
			bool result;
			lock (StrongNameUtil.lockObject)
			{
				if (!StrongNameUtil.signedAssemblyCache.Contains(assembly))
				{
					bool flag = StrongNameUtil.ContainsPublicKey(assembly);
					StrongNameUtil.signedAssemblyCache.Add(assembly, flag);
				}
				result = (bool)StrongNameUtil.signedAssemblyCache[assembly];
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004DF8 File Offset: 0x00003DF8
		private static bool ContainsPublicKey(Assembly assembly)
		{
			byte[] publicKey = assembly.GetName().GetPublicKey();
			return publicKey != null && publicKey.Length != 0;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00004E20 File Offset: 0x00003E20
		public static bool IsAnyTypeFromUnsignedAssembly(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				if (!StrongNameUtil.IsAssemblySigned(type.Assembly))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004E78 File Offset: 0x00003E78
		public static bool IsAnyTypeFromUnsignedAssembly(Type baseType, Type[] interfaces)
		{
			return !StrongNameUtil.IsAssemblySigned(baseType.Assembly) || StrongNameUtil.IsAnyTypeFromUnsignedAssembly(interfaces);
		}

		// Token: 0x0400005A RID: 90
		private static readonly IDictionary signedAssemblyCache = new Hashtable();

		// Token: 0x0400005B RID: 91
		private static readonly object lockObject = new object();
	}
}
