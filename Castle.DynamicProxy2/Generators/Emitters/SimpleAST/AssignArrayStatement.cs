using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000C RID: 12
	public class AssignArrayStatement : Statement
	{
		// Token: 0x0600002A RID: 42 RVA: 0x0000242F File Offset: 0x0000142F
		public AssignArrayStatement(Reference targetArray, int targetPosition, Expression value)
		{
			this.targetArray = targetArray;
			this.targetPosition = targetPosition;
			this.value = value;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000244C File Offset: 0x0000144C
		public override void Emit(IMemberEmitter member, ILGenerator il)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.targetArray, il);
			il.Emit(OpCodes.Ldc_I4, this.targetPosition);
			this.value.Emit(member, il);
			il.Emit(OpCodes.Stelem_Ref);
		}

		// Token: 0x0400000C RID: 12
		private Reference targetArray;

		// Token: 0x0400000D RID: 13
		private int targetPosition;

		// Token: 0x0400000E RID: 14
		private Expression value;
	}
}
