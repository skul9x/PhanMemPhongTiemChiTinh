using System;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x02000040 RID: 64
	public class ParameterReflectionHelper : ReflectionHelper
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00005B90 File Offset: 0x00004B90
		public ParameterReflectionHelper(ParameterInfo parameter) : base(ParameterReflectionHelper.TypeFromParameterInfo(parameter))
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00005B9E File Offset: 0x00004B9E
		private static Type TypeFromParameterInfo(ParameterInfo parameter)
		{
			Guard.ArgumentNotNull(parameter, "parameter");
			return parameter.ParameterType;
		}
	}
}
