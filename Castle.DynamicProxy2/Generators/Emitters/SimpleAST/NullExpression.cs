using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001E RID: 30
	public class NullExpression : Expression
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00002CC6 File Offset: 0x00001CC6
		protected NullExpression()
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002CCE File Offset: 0x00001CCE
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldnull);
		}

		// Token: 0x0400002E RID: 46
		public static readonly NullExpression Instance = new NullExpression();
	}
}
