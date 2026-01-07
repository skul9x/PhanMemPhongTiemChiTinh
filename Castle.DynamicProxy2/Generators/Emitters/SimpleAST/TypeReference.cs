using System;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000009 RID: 9
	public abstract class TypeReference : Reference
	{
		// Token: 0x0600001E RID: 30 RVA: 0x0000231E File Offset: 0x0000131E
		public TypeReference(Type argumentType) : this(null, argumentType)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002328 File Offset: 0x00001328
		public TypeReference(Reference owner, Type type) : base(owner)
		{
			this.type = type;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002338 File Offset: 0x00001338
		public Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x0400000A RID: 10
		private readonly Type type;
	}
}
