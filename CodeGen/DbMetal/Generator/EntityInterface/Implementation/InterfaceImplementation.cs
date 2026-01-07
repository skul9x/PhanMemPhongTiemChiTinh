using System;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.EntityInterface.Implementation
{
	// Token: 0x02000004 RID: 4
	public abstract class InterfaceImplementation : IImplementation
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6
		public abstract string InterfaceName { get; }

		// Token: 0x06000007 RID: 7 RVA: 0x000020B8 File Offset: 0x000002B8
		public virtual void WriteHeader(CodeWriter writer, Table table, GenerationContext context)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020BB File Offset: 0x000002BB
		public virtual void WritePropertyBeforeSet(CodeWriter writer, Column property, GenerationContext context)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020BE File Offset: 0x000002BE
		public virtual void WritePropertyAfterSet(CodeWriter writer, Column property, GenerationContext context)
		{
		}
	}
}
