using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000022 RID: 34
	public class ReturnStatement : Statement
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00002E26 File Offset: 0x00001E26
		public ReturnStatement()
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002E2E File Offset: 0x00001E2E
		public ReturnStatement(Reference reference)
		{
			this.reference = reference;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002E3D File Offset: 0x00001E3D
		public ReturnStatement(Expression expression)
		{
			this.expression = expression;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002E4C File Offset: 0x00001E4C
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			if (this.reference != null)
			{
				ArgumentsUtil.EmitLoadOwnerAndReference(this.reference, gen);
			}
			else if (this.expression != null)
			{
				this.expression.Emit(member, gen);
			}
			else if (member.ReturnType != typeof(void))
			{
				OpCodeUtil.EmitLoadOpCodeForDefaultValueOfType(gen, member.ReturnType);
			}
			gen.Emit(OpCodes.Ret);
		}

		// Token: 0x04000031 RID: 49
		private Reference reference;

		// Token: 0x04000032 RID: 50
		private Expression expression;
	}
}
