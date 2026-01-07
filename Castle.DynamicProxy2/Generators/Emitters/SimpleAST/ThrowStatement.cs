using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000024 RID: 36
	public class ThrowStatement : Statement
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002EE5 File Offset: 0x00001EE5
		public ThrowStatement(Type exceptionType, string errorMessage)
		{
			this.exceptionType = exceptionType;
			this.errorMessage = errorMessage;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002EFC File Offset: 0x00001EFC
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ConstructorInfo constructor = this.exceptionType.GetConstructor(new Type[]
			{
				typeof(string)
			});
			ConstReference constReference = new ConstReference(this.errorMessage);
			NewInstanceExpression newInstanceExpression = new NewInstanceExpression(constructor, new Expression[]
			{
				constReference.ToExpression()
			});
			newInstanceExpression.Emit(member, gen);
			gen.Emit(OpCodes.Throw);
		}

		// Token: 0x04000034 RID: 52
		private readonly Type exceptionType;

		// Token: 0x04000035 RID: 53
		private readonly string errorMessage;
	}
}
