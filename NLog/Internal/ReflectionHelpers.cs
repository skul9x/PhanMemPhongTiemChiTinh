using System;
using System.Collections.Generic;
using System.Reflection;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Reflection helpers.
	/// </summary>
	// Token: 0x02000080 RID: 128
	internal static class ReflectionHelpers
	{
		/// <summary>
		/// Gets all usable exported types from the given assembly.
		/// </summary>
		/// <param name="assembly">Assembly to scan.</param>
		/// <returns>Usable types from the given assembly.</returns>
		/// <remarks>Types which cannot be loaded are skipped.</remarks>
		// Token: 0x0600031A RID: 794 RVA: 0x0000A0B8 File Offset: 0x000082B8
		public static Type[] SafeGetTypes(this Assembly assembly)
		{
			Type[] result;
			try
			{
				result = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				foreach (Exception ex2 in ex.LoaderExceptions)
				{
					InternalLogger.Warn("Type load exception: {0}", new object[]
					{
						ex2
					});
				}
				List<Type> list = new List<Type>();
				foreach (Type type in ex.Types)
				{
					if (type != null)
					{
						list.Add(type);
					}
				}
				result = list.ToArray();
			}
			return result;
		}
	}
}
