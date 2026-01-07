using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200001C RID: 28
	public class NewInstanceExpression : Expression
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00002C0D File Offset: 0x00001C0D
		public NewInstanceExpression(ConstructorInfo constructor, params Expression[] args)
		{
			this.constructor = constructor;
			this.arguments = args;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002C23 File Offset: 0x00001C23
		public NewInstanceExpression(Type target, Type[] constructor_args, params Expression[] args)
		{
			this.type = target;
			this.constructor_args = constructor_args;
			this.arguments = args;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002C40 File Offset: 0x00001C40
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			foreach (Expression expression in this.arguments)
			{
				expression.Emit(member, gen);
			}
			if (this.constructor == null)
			{
				this.constructor = this.type.GetConstructor(this.constructor_args);
			}
			if (this.constructor == null)
			{
				throw new ApplicationException("Could not find constructor matching specified arguments");
			}
			gen.Emit(OpCodes.Newobj, this.constructor);
		}

		// Token: 0x0400002A RID: 42
		private Type type;

		// Token: 0x0400002B RID: 43
		private Type[] constructor_args;

		// Token: 0x0400002C RID: 44
		private Expression[] arguments;

		// Token: 0x0400002D RID: 45
		private ConstructorInfo constructor;
	}
}
