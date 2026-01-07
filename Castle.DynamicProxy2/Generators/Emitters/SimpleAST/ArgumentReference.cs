using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000A RID: 10
	public class ArgumentReference : TypeReference
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002340 File Offset: 0x00001340
		public ArgumentReference(Type argumentType) : base(argumentType)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002350 File Offset: 0x00001350
		public ArgumentReference(Type argumentType, int position) : base(argumentType)
		{
			this.Position = position;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002367 File Offset: 0x00001367
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000236F File Offset: 0x0000136F
		internal int Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002378 File Offset: 0x00001378
		public override void LoadReference(ILGenerator gen)
		{
			if (this.Position == -1)
			{
				throw new ApplicationException("ArgumentReference unitialized");
			}
			switch (this.Position)
			{
			case 0:
				gen.Emit(OpCodes.Ldarg_0);
				return;
			case 1:
				gen.Emit(OpCodes.Ldarg_1);
				return;
			case 2:
				gen.Emit(OpCodes.Ldarg_2);
				return;
			case 3:
				gen.Emit(OpCodes.Ldarg_3);
				return;
			default:
				gen.Emit(OpCodes.Ldarg, this.Position);
				return;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000023F9 File Offset: 0x000013F9
		public override void StoreReference(ILGenerator gen)
		{
			if (this.Position == -1)
			{
				throw new ApplicationException("ArgumentReference unitialized");
			}
			gen.Emit(OpCodes.Starg, this.Position);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002420 File Offset: 0x00001420
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400000B RID: 11
		private int position = -1;
	}
}
