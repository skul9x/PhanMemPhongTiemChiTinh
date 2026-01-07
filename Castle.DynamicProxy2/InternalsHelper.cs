using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Castle.DynamicProxy
{
	// Token: 0x02000053 RID: 83
	public class InternalsHelper
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x000094F8 File Offset: 0x000084F8
		public static bool IsInternalToDynamicProxy(Assembly asm)
		{
			InternalsHelper.internalsToDynProxyLock.AcquireReaderLock(-1);
			if (InternalsHelper.internalsToDynProxy.ContainsKey(asm))
			{
				InternalsHelper.internalsToDynProxyLock.ReleaseReaderLock();
				return InternalsHelper.internalsToDynProxy[asm];
			}
			InternalsHelper.internalsToDynProxyLock.UpgradeToWriterLock(-1);
			bool result;
			try
			{
				if (InternalsHelper.internalsToDynProxy.ContainsKey(asm))
				{
					result = InternalsHelper.internalsToDynProxy[asm];
				}
				else
				{
					InternalsVisibleToAttribute[] array = (InternalsVisibleToAttribute[])asm.GetCustomAttributes(typeof(InternalsVisibleToAttribute), false);
					bool flag = false;
					foreach (InternalsVisibleToAttribute internalsVisibleToAttribute in array)
					{
						if (internalsVisibleToAttribute.AssemblyName.Contains(ModuleScope.DEFAULT_ASSEMBLY_NAME))
						{
							flag = true;
							break;
						}
					}
					InternalsHelper.internalsToDynProxy.Add(asm, flag);
					result = flag;
				}
			}
			finally
			{
				InternalsHelper.internalsToDynProxyLock.ReleaseWriterLock();
			}
			return result;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000095D4 File Offset: 0x000085D4
		public static bool IsInternal(MethodInfo method)
		{
			return method.IsAssembly || (method.IsFamilyAndAssembly && !method.IsFamilyOrAssembly);
		}

		// Token: 0x0400009E RID: 158
		private static ReaderWriterLock internalsToDynProxyLock = new ReaderWriterLock();

		// Token: 0x0400009F RID: 159
		private static IDictionary<Assembly, bool> internalsToDynProxy = new Dictionary<Assembly, bool>();
	}
}
