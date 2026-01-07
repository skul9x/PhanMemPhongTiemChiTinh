using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001D RID: 29
	public class NopStatement : Statement
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00002CB1 File Offset: 0x00001CB1
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Nop);
		}
	}
}
