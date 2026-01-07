using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000B RID: 11
	public abstract class Statement : IILEmitter
	{
		// Token: 0x06000028 RID: 40
		public abstract void Emit(IMemberEmitter member, ILGenerator gen);
	}
}
