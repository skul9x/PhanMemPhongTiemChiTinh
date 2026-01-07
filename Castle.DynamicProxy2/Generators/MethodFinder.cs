using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000049 RID: 73
	public class MethodFinder
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00008A40 File Offset: 0x00007A40
		public static MethodInfo[] GetAllInstanceMethods(Type type, BindingFlags flags)
		{
			if ((flags & ~(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) != BindingFlags.Default)
			{
				throw new ArgumentException("MethodFinder only supports the Public, NonPublic, and Instance binding flags.", "flags");
			}
			MethodInfo[] methodsInCache;
			lock (MethodFinder._lockObject)
			{
				if (!MethodFinder._cachedMethodInfosByType.ContainsKey(type))
				{
					MethodFinder._cachedMethodInfosByType.Add(type, MethodFinder.RemoveDuplicates(type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)));
				}
				methodsInCache = (MethodInfo[])MethodFinder._cachedMethodInfosByType[type];
			}
			return MethodFinder.MakeFilteredCopy(methodsInCache, flags & (BindingFlags.Public | BindingFlags.NonPublic));
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008AC8 File Offset: 0x00007AC8
		private static object RemoveDuplicates(MethodInfo[] infos)
		{
			Dictionary<MethodInfo, object> dictionary = new Dictionary<MethodInfo, object>(MethodSignatureComparer.Instance);
			foreach (MethodInfo key in infos)
			{
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, null);
				}
			}
			MethodInfo[] array = new MethodInfo[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008B24 File Offset: 0x00007B24
		private static MethodInfo[] MakeFilteredCopy(MethodInfo[] methodsInCache, BindingFlags visibilityFlags)
		{
			if ((visibilityFlags & ~(BindingFlags.Public | BindingFlags.NonPublic)) != BindingFlags.Default)
			{
				throw new ArgumentException("Only supports BindingFlags.Public and NonPublic.", "visibilityFlags");
			}
			bool flag = (visibilityFlags & BindingFlags.Public) == BindingFlags.Public;
			bool flag2 = (visibilityFlags & BindingFlags.NonPublic) == BindingFlags.NonPublic;
			List<MethodInfo> list = new List<MethodInfo>(methodsInCache.Length);
			foreach (MethodInfo methodInfo in methodsInCache)
			{
				if ((methodInfo.IsPublic && flag) || (!methodInfo.IsPublic && flag2))
				{
					list.Add(methodInfo);
				}
			}
			return list.ToArray();
		}

		// Token: 0x04000082 RID: 130
		private static Hashtable _cachedMethodInfosByType = new Hashtable();

		// Token: 0x04000083 RID: 131
		private static object _lockObject = new object();
	}
}
