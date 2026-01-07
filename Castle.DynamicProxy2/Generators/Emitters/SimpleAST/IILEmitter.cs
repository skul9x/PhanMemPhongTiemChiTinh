using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000005 RID: 5
	public interface IILEmitter
	{
		// Token: 0x0600000F RID: 15
		void Emit(IMemberEmitter member, ILGenerator gen);
	}
}
