using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000008 RID: 8
	public abstract class Reference
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000022CE File Offset: 0x000012CE
		public Reference()
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000022E1 File Offset: 0x000012E1
		public Reference(Reference owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000022FB File Offset: 0x000012FB
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002303 File Offset: 0x00001303
		public Reference OwnerReference
		{
			get
			{
				return this.owner;
			}
			set
			{
				this.owner = value;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000230C File Offset: 0x0000130C
		public virtual Expression ToExpression()
		{
			return new ReferenceExpression(this);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002314 File Offset: 0x00001314
		public virtual Expression ToAddressOfExpression()
		{
			return new AddressOfReferenceExpression(this);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000231C File Offset: 0x0000131C
		public virtual void Generate(ILGenerator gen)
		{
		}

		// Token: 0x0600001B RID: 27
		public abstract void LoadAddressOfReference(ILGenerator gen);

		// Token: 0x0600001C RID: 28
		public abstract void LoadReference(ILGenerator gen);

		// Token: 0x0600001D RID: 29
		public abstract void StoreReference(ILGenerator gen);

		// Token: 0x04000009 RID: 9
		protected Reference owner = SelfReference.Self;
	}
}
