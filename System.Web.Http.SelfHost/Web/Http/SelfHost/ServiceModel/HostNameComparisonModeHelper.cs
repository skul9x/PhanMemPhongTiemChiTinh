using System;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.ServiceModel
{
	// Token: 0x02000031 RID: 49
	internal static class HostNameComparisonModeHelper
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x00007CCB File Offset: 0x00005ECB
		public static bool IsDefined(HostNameComparisonMode value)
		{
			return value == HostNameComparisonMode.StrongWildcard || value == HostNameComparisonMode.Exact || value == HostNameComparisonMode.WeakWildcard;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00007CDA File Offset: 0x00005EDA
		public static void Validate(HostNameComparisonMode value)
		{
			if (!HostNameComparisonModeHelper.IsDefined(value))
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(HostNameComparisonMode));
			}
		}
	}
}
