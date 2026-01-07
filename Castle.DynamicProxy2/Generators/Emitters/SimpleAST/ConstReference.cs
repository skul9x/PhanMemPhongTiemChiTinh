using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000F RID: 15
	public class ConstReference : TypeReference
	{
		// Token: 0x06000032 RID: 50 RVA: 0x000024FD File Offset: 0x000014FD
		public ConstReference(object value) : base(value.GetType())
		{
			if (!value.GetType().IsPrimitive && !(value is string))
			{
				throw new ApplicationException("Invalid type to ConstReference");
			}
			this.value = value;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002532 File Offset: 0x00001532
		public override void Generate(ILGenerator gen)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002534 File Offset: 0x00001534
		public override void LoadReference(ILGenerator gen)
		{
			OpCodeUtil.EmitLoadOpCodeForConstantValue(gen, this.value);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002542 File Offset: 0x00001542
		public override void StoreReference(ILGenerator gen)
		{
			throw new NotImplementedException("ConstReference.StoreReference");
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000254E File Offset: 0x0000154E
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000012 RID: 18
		private readonly object value;
	}
}
