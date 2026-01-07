using System;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.EntityInterface
{
	// Token: 0x02000003 RID: 3
	public interface IImplementation
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2
		string InterfaceName { get; }

		// Token: 0x06000003 RID: 3
		void WriteHeader(CodeWriter writer, Table table, GenerationContext context);

		// Token: 0x06000004 RID: 4
		void WritePropertyBeforeSet(CodeWriter writer, Column property, GenerationContext context);

		// Token: 0x06000005 RID: 5
		void WritePropertyAfterSet(CodeWriter writer, Column property, GenerationContext context);
	}
}
