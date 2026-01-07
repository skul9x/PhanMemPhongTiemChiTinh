using System;
using System.Diagnostics.Contracts;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000F2 RID: 242
	public abstract class ShimBase
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0000837C File Offset: 0x0000657C
		protected ShimBase(Type targetType)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			if (!ReflectionContract.IsClassOrValueType(targetType))
			{
				throw new ArgumentException(FakesFrameworkResources.MustBeAClassOrAValuetype, "targetType");
			}
			this.targetType = targetType;
			ShimRuntime.EnsureContext();
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000083B6 File Offset: 0x000065B6
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x04000045 RID: 69
		private readonly Type targetType;
	}
}
