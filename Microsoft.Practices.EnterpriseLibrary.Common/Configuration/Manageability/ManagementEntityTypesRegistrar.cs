using System;
using System.Collections.Generic;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000071 RID: 113
	public static class ManagementEntityTypesRegistrar
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x000086F8 File Offset: 0x000076F8
		public static void SafelyRegisterTypes(params Type[] types)
		{
			lock (ManagementEntityTypesRegistrar.registeredTypesLock)
			{
				foreach (Type type in types)
				{
					if (!ManagementEntityTypesRegistrar.registeredTypes.ContainsKey(type))
					{
						ManagementEntityTypesRegistrar.DoRegisterType(type);
						ManagementEntityTypesRegistrar.registeredTypes.Add(type, type);
					}
				}
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00008760 File Offset: 0x00007760
		public static void SafelyUnregisterTypes(params Type[] types)
		{
			lock (ManagementEntityTypesRegistrar.registeredTypesLock)
			{
				foreach (Type type in types)
				{
					if (ManagementEntityTypesRegistrar.registeredTypes.ContainsKey(type))
					{
						ManagementEntityTypesRegistrar.DoUnregisterType(type);
						ManagementEntityTypesRegistrar.registeredTypes.Remove(type);
					}
				}
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000087C8 File Offset: 0x000077C8
		public static void UnregisterAll()
		{
			lock (ManagementEntityTypesRegistrar.registeredTypesLock)
			{
				foreach (Type type in ManagementEntityTypesRegistrar.registeredTypes.Keys)
				{
					ManagementEntityTypesRegistrar.DoUnregisterType(type);
				}
				ManagementEntityTypesRegistrar.registeredTypes.Clear();
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00008844 File Offset: 0x00007844
		private static void DoRegisterType(Type type)
		{
			try
			{
				InstrumentationManager.RegisterType(type);
			}
			catch (NullReferenceException)
			{
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000886C File Offset: 0x0000786C
		private static void DoUnregisterType(Type type)
		{
			try
			{
				InstrumentationManager.UnregisterType(type);
			}
			catch (NullReferenceException)
			{
			}
		}

		// Token: 0x040000D2 RID: 210
		private static IDictionary<Type, Type> registeredTypes = new Dictionary<Type, Type>();

		// Token: 0x040000D3 RID: 211
		private static object registeredTypesLock = new object();
	}
}
