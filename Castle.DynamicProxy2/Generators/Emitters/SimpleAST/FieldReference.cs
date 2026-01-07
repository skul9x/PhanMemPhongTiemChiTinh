using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000013 RID: 19
	public class FieldReference : Reference
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002777 File Offset: 0x00001777
		public FieldReference(FieldBuilder fieldbuilder)
		{
			this.fieldbuilder = fieldbuilder;
			if ((fieldbuilder.Attributes & FieldAttributes.Static) != FieldAttributes.PrivateScope)
			{
				this.isStatic = true;
				this.owner = null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000279F File Offset: 0x0000179F
		public FieldBuilder Reference
		{
			get
			{
				return this.fieldbuilder;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000027A7 File Offset: 0x000017A7
		public override void LoadReference(ILGenerator gen)
		{
			if (this.isStatic)
			{
				gen.Emit(OpCodes.Ldsfld, this.Reference);
				return;
			}
			gen.Emit(OpCodes.Ldfld, this.Reference);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000027D4 File Offset: 0x000017D4
		public override void StoreReference(ILGenerator gen)
		{
			if (this.isStatic)
			{
				gen.Emit(OpCodes.Stsfld, this.Reference);
				return;
			}
			gen.Emit(OpCodes.Stfld, this.Reference);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002801 File Offset: 0x00001801
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000019 RID: 25
		private readonly FieldBuilder fieldbuilder;

		// Token: 0x0400001A RID: 26
		private readonly bool isStatic;
	}
}
