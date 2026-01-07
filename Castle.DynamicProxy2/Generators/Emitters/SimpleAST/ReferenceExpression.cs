using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001F RID: 31
	public class ReferenceExpression : Expression
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002CE7 File Offset: 0x00001CE7
		public ReferenceExpression(Reference reference)
		{
			this.reference = reference;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002CF6 File Offset: 0x00001CF6
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.reference, gen);
		}

		// Token: 0x0400002F RID: 47
		private readonly Reference reference;
	}
}
