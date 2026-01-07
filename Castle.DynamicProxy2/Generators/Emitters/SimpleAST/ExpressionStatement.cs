using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000012 RID: 18
	public class ExpressionStatement : Statement
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002759 File Offset: 0x00001759
		public ExpressionStatement(Expression expression)
		{
			this.expression = expression;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002768 File Offset: 0x00001768
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			this.expression.Emit(member, gen);
		}

		// Token: 0x04000018 RID: 24
		private Expression expression;
	}
}
