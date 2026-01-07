using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000018 RID: 24
	public class LocalReference : TypeReference
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002A2B File Offset: 0x00001A2B
		public LocalReference(Type type) : base(type)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002A34 File Offset: 0x00001A34
		public override void Generate(ILGenerator gen)
		{
			this.localbuilder = gen.DeclareLocal(base.Type);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002A48 File Offset: 0x00001A48
		public override void LoadReference(ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldloc, this.localbuilder);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002A5B File Offset: 0x00001A5B
		public override void StoreReference(ILGenerator gen)
		{
			gen.Emit(OpCodes.Stloc, this.localbuilder);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002A6E File Offset: 0x00001A6E
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			gen.Emit(OpCodes.Ldloca, this.localbuilder);
		}

		// Token: 0x04000021 RID: 33
		private LocalBuilder localbuilder;
	}
}
