using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000011 RID: 17
	public class ConvertExpression : Expression
	{
		// Token: 0x06000039 RID: 57 RVA: 0x000025D2 File Offset: 0x000015D2
		public ConvertExpression(Type targetType, Expression right) : this(targetType, typeof(object), right)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000025E6 File Offset: 0x000015E6
		public ConvertExpression(Type targetType, Type fromType, Expression right)
		{
			this.target = targetType;
			this.fromType = fromType;
			this.right = right;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002604 File Offset: 0x00001604
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			this.right.Emit(member, gen);
			if (this.fromType == this.target)
			{
				return;
			}
			if (this.fromType.IsByRef)
			{
				this.fromType = this.fromType.GetElementType();
			}
			if (this.target.IsByRef)
			{
				this.target = this.target.GetElementType();
			}
			if (this.target.IsValueType)
			{
				if (this.fromType.IsValueType)
				{
					throw new NotImplementedException("Cannot convert between distinct value types");
				}
				gen.Emit(OpCodes.Unbox, this.target);
				OpCodeUtil.EmitLoadIndirectOpCodeForType(gen, this.target);
				return;
			}
			else
			{
				if (this.fromType.IsValueType)
				{
					gen.Emit(OpCodes.Box, this.fromType);
					ConvertExpression.EmitCastIfNeeded(typeof(object), this.target, gen);
					return;
				}
				ConvertExpression.EmitCastIfNeeded(this.fromType, this.target, gen);
				return;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000026F4 File Offset: 0x000016F4
		private static void EmitCastIfNeeded(Type from, Type target, ILGenerator gen)
		{
			if (target.IsGenericParameter)
			{
				gen.Emit(OpCodes.Unbox_Any, target);
				return;
			}
			if (from.IsGenericParameter)
			{
				gen.Emit(OpCodes.Box, from);
				return;
			}
			if (target.IsGenericType && target != from)
			{
				gen.Emit(OpCodes.Castclass, target);
				return;
			}
			if (target.IsSubclassOf(from))
			{
				gen.Emit(OpCodes.Castclass, target);
			}
		}

		// Token: 0x04000015 RID: 21
		private readonly Expression right;

		// Token: 0x04000016 RID: 22
		private Type fromType;

		// Token: 0x04000017 RID: 23
		private Type target;
	}
}
