using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000021 RID: 33
	public class ReturnReferenceExpression : TypeReference
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00002E12 File Offset: 0x00001E12
		public ReturnReferenceExpression(Type argumentType) : base(argumentType)
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002E1B File Offset: 0x00001E1B
		public override void LoadReference(ILGenerator gen)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002E1D File Offset: 0x00001E1D
		public override void StoreReference(ILGenerator gen)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002E1F File Offset: 0x00001E1F
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			throw new NotSupportedException();
		}
	}
}
