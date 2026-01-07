using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000020 RID: 32
	public class ReferencesToObjectArrayExpression : Expression
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00002D04 File Offset: 0x00001D04
		public ReferencesToObjectArrayExpression(params TypeReference[] args)
		{
			this.args = args;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002D14 File Offset: 0x00001D14
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			LocalBuilder local = gen.DeclareLocal(typeof(object[]));
			gen.Emit(OpCodes.Ldc_I4, this.args.Length);
			gen.Emit(OpCodes.Newarr, typeof(object));
			gen.Emit(OpCodes.Stloc, local);
			for (int i = 0; i < this.args.Length; i++)
			{
				gen.Emit(OpCodes.Ldloc, local);
				gen.Emit(OpCodes.Ldc_I4, i);
				TypeReference typeReference = this.args[i];
				ArgumentsUtil.EmitLoadOwnerAndReference(typeReference, gen);
				if (typeReference.Type.IsByRef)
				{
					throw new NotSupportedException();
				}
				if (typeReference.Type.IsValueType)
				{
					gen.Emit(OpCodes.Box, typeReference.Type.UnderlyingSystemType);
				}
				if (typeReference.Type.IsGenericParameter)
				{
					gen.Emit(OpCodes.Box, typeReference.Type);
				}
				gen.Emit(OpCodes.Stelem_Ref);
			}
			gen.Emit(OpCodes.Ldloc, local);
		}

		// Token: 0x04000030 RID: 48
		private readonly TypeReference[] args;
	}
}
