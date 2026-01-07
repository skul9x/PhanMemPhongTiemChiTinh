using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001B RID: 27
	public class NewArrayExpression : Expression
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002BD3 File Offset: 0x00001BD3
		public NewArrayExpression(int size, Type arrayType)
		{
			this.size = size;
			this.arrayType = arrayType;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002BE9 File Offset: 0x00001BE9
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldc_I4, this.size);
			gen.Emit(OpCodes.Newarr, this.arrayType);
		}

		// Token: 0x04000028 RID: 40
		private int size;

		// Token: 0x04000029 RID: 41
		private Type arrayType;
	}
}
