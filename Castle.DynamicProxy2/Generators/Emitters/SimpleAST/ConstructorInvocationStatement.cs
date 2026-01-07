using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000010 RID: 16
	public class ConstructorInvocationStatement : Statement
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002555 File Offset: 0x00001555
		public ConstructorInvocationStatement(ConstructorInfo method, params Expression[] args)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			this.cmethod = method;
			this.args = args;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002588 File Offset: 0x00001588
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldarg_0);
			foreach (Expression expression in this.args)
			{
				expression.Emit(member, gen);
			}
			gen.Emit(OpCodes.Call, this.cmethod);
		}

		// Token: 0x04000013 RID: 19
		private readonly ConstructorInfo cmethod;

		// Token: 0x04000014 RID: 20
		private readonly Expression[] args;
	}
}
