using System;
using System.IO;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator
{
	// Token: 0x02000006 RID: 6
	public interface ICodeGenerator
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15
		string LanguageCode { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16
		string Extension { get; }

		// Token: 0x06000011 RID: 17
		void Write(TextWriter textWriter, Database dbSchema, GenerationContext context);

		// Token: 0x06000012 RID: 18
		void Write(Database dbSchema, GenerationContext context);
	}
}
