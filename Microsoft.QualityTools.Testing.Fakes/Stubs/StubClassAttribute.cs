using System;
using System.Diagnostics.Contracts;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000ED RID: 237
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class StubClassAttribute : Attribute
	{
		// Token: 0x0600033B RID: 827 RVA: 0x0000831C File Offset: 0x0000651C
		public StubClassAttribute(Type targetType)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			if (!ReflectionContract.IsClassOrInterface(targetType))
			{
				throw new ArgumentException("must be a class or an interface", "targetType");
			}
			if (!ReflectionContract.IsTypeDefinition(targetType))
			{
				throw new ArgumentException("must be a type definition", "targetType");
			}
			this.targetType = targetType;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00008374 File Offset: 0x00006574
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x04000044 RID: 68
		private readonly Type targetType;
	}
}
