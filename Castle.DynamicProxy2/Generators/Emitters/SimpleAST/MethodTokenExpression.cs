using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001A RID: 26
	public class MethodTokenExpression : Expression
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00002B49 File Offset: 0x00001B49
		public MethodTokenExpression(MethodInfo method)
		{
			this.method = method;
			this.declaringType = method.DeclaringType;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002B64 File Offset: 0x00001B64
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldtoken, this.method);
			if (this.declaringType == null)
			{
				throw new GeneratorException("declaringType can't be null for this situation");
			}
			gen.Emit(OpCodes.Ldtoken, this.declaringType);
			MethodInfo meth = Constants.GetMethodFromHandle1;
			meth = Constants.GetMethodFromHandle2;
			gen.Emit(OpCodes.Call, meth);
			gen.Emit(OpCodes.Castclass, typeof(MethodInfo));
		}

		// Token: 0x04000026 RID: 38
		private readonly MethodInfo method;

		// Token: 0x04000027 RID: 39
		private readonly Type declaringType;
	}
}
