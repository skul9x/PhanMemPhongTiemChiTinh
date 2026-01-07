using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000016 RID: 22
	public class LoadArrayElementExpression : Expression
	{
		// Token: 0x0600004C RID: 76 RVA: 0x0000297F File Offset: 0x0000197F
		public LoadArrayElementExpression(int index, Reference arrayReference, Type returnType) : this(new ConstReference(index), arrayReference, returnType)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002994 File Offset: 0x00001994
		public LoadArrayElementExpression(ConstReference index, Reference arrayReference, Type returnType)
		{
			this.index = index;
			this.arrayReference = arrayReference;
			this.returnType = returnType;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000029B1 File Offset: 0x000019B1
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.arrayReference, gen);
			ArgumentsUtil.EmitLoadOwnerAndReference(this.index, gen);
			gen.Emit(OpCodes.Ldelem, this.returnType);
		}

		// Token: 0x0400001C RID: 28
		private readonly ConstReference index;

		// Token: 0x0400001D RID: 29
		private readonly Reference arrayReference;

		// Token: 0x0400001E RID: 30
		private readonly Type returnType;
	}
}
