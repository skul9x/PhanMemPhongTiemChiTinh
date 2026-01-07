using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000007 RID: 7
	public class AddressOfReferenceExpression : Expression
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000022A0 File Offset: 0x000012A0
		public AddressOfReferenceExpression(Reference reference)
		{
			this.reference = reference;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000022AF File Offset: 0x000012AF
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.reference.OwnerReference, gen);
			this.reference.LoadAddressOfReference(gen);
		}

		// Token: 0x04000008 RID: 8
		private readonly Reference reference;
	}
}
