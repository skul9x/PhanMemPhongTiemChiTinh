using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000020 RID: 32
	public class DefaultDynamicBuilderMethodCreatorPolicy : IDynamicBuilderMethodCreatorPolicy, IBuilderPolicy
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00003078 File Offset: 0x00002078
		public DynamicMethod CreateBuilderMethod(Type typeToBuild, string methodName)
		{
			Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			Guard.ArgumentNotNullOrEmpty(methodName, "methodName");
			DynamicMethod result;
			try
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Demand();
				result = DefaultDynamicBuilderMethodCreatorPolicy.CreateMethodOnModule(typeToBuild.Module, methodName);
			}
			catch (SecurityException)
			{
				result = DefaultDynamicBuilderMethodCreatorPolicy.CreateMethodOnModule(base.GetType().Module, methodName);
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000030E0 File Offset: 0x000020E0
		private static DynamicMethod CreateMethodOnModule(Module module, string methodName)
		{
			return new DynamicMethod(methodName, typeof(void), new Type[]
			{
				typeof(IBuilderContext)
			}, module);
		}
	}
}
