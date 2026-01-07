using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000025 RID: 37
	public class TypeTokenExpression : Expression
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00002F64 File Offset: 0x00001F64
		public TypeTokenExpression(Type type)
		{
			this.type = type;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002F73 File Offset: 0x00001F73
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldtoken, this.type);
			gen.Emit(OpCodes.Call, typeof(Type).GetMethod("GetTypeFromHandle"));
		}

		// Token: 0x04000036 RID: 54
		private readonly Type type;
	}
}
