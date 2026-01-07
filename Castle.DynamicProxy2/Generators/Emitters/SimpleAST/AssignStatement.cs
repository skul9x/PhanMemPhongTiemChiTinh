using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000D RID: 13
	public class AssignStatement : Statement
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002483 File Offset: 0x00001483
		public AssignStatement(Reference target, Expression expression)
		{
			this.target = target;
			this.expression = expression;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002499 File Offset: 0x00001499
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.target.OwnerReference, gen);
			this.expression.Emit(member, gen);
			this.target.StoreReference(gen);
		}

		// Token: 0x0400000F RID: 15
		private readonly Reference target;

		// Token: 0x04000010 RID: 16
		private readonly Expression expression;
	}
}
