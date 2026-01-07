using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000017 RID: 23
	public class LoadRefArrayElementExpression : Expression
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000029DC File Offset: 0x000019DC
		public LoadRefArrayElementExpression(int index, Reference arrayReference) : this(new ConstReference(index), arrayReference)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000029F0 File Offset: 0x000019F0
		public LoadRefArrayElementExpression(ConstReference index, Reference arrayReference)
		{
			this.index = index;
			this.arrayReference = arrayReference;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002A06 File Offset: 0x00001A06
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.arrayReference, gen);
			ArgumentsUtil.EmitLoadOwnerAndReference(this.index, gen);
			gen.Emit(OpCodes.Ldelem_Ref);
		}

		// Token: 0x0400001F RID: 31
		private readonly ConstReference index;

		// Token: 0x04000020 RID: 32
		private readonly Reference arrayReference;
	}
}
