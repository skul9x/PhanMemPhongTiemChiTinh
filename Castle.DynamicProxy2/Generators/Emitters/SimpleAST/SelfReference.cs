using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000023 RID: 35
	public class SelfReference : Reference
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002EAF File Offset: 0x00001EAF
		protected SelfReference() : base(null)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002EB8 File Offset: 0x00001EB8
		public override void LoadReference(ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldarg_0);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002EC5 File Offset: 0x00001EC5
		public override void StoreReference(ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldarg_0);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002ED2 File Offset: 0x00001ED2
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000033 RID: 51
		public static readonly SelfReference Self = new SelfReference();
	}
}
