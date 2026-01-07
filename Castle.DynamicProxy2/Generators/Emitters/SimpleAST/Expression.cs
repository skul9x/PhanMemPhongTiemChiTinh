using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000006 RID: 6
	public abstract class Expression : IILEmitter
	{
		// Token: 0x06000010 RID: 16
		public abstract void Emit(IMemberEmitter member, ILGenerator gen);
	}
}
