using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x0200000E RID: 14
	public class ByRefReference : TypeReference
	{
		// Token: 0x0600002E RID: 46 RVA: 0x000024C5 File Offset: 0x000014C5
		public ByRefReference(LocalReference localReference) : base(localReference.Type)
		{
			this.localReference = localReference;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000024DA File Offset: 0x000014DA
		public override void LoadAddressOfReference(ILGenerator gen)
		{
			this.localReference.LoadAddressOfReference(gen);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000024E8 File Offset: 0x000014E8
		public override void LoadReference(ILGenerator gen)
		{
			this.localReference.LoadAddressOfReference(gen);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000024F6 File Offset: 0x000014F6
		public override void StoreReference(ILGenerator gen)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000011 RID: 17
		private readonly LocalReference localReference;
	}
}
