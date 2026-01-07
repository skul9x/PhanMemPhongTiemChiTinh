using System;
using System.Reflection;

namespace NLog.Internal
{
	/// <summary>
	/// Object construction helper.
	/// </summary>
	// Token: 0x02000059 RID: 89
	internal class FactoryHelper
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00007FF1 File Offset: 0x000061F1
		private FactoryHelper()
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00007FFC File Offset: 0x000061FC
		internal static object CreateInstance(Type t)
		{
			ConstructorInfo constructor = t.GetConstructor(FactoryHelper.emptyTypes);
			if (constructor != null)
			{
				return constructor.Invoke(FactoryHelper.emptyParams);
			}
			throw new NLogConfigurationException("Cannot access the constructor of type: " + t.FullName + ". Is the required permission granted?");
		}

		// Token: 0x040000A3 RID: 163
		private static Type[] emptyTypes = new Type[0];

		// Token: 0x040000A4 RID: 164
		private static object[] emptyParams = new object[0];
	}
}
