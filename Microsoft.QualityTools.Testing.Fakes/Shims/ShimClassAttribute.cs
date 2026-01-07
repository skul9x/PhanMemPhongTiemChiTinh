using System;
using System.Diagnostics.Contracts;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000F4 RID: 244
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class ShimClassAttribute : Attribute
	{
		// Token: 0x0600034F RID: 847 RVA: 0x00008698 File Offset: 0x00006898
		public ShimClassAttribute(Type targetType)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			if (!ReflectionContract.IsClassOrValueType(targetType))
			{
				throw new ArgumentException("must be a class or a valuetype", "targetType");
			}
			if (!ReflectionContract.IsTypeDefinition(targetType))
			{
				throw new ArgumentException("must be a type definition", "targetType");
			}
			this.targetType = targetType;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000086F0 File Offset: 0x000068F0
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x04000049 RID: 73
		private readonly Type targetType;
	}
}
