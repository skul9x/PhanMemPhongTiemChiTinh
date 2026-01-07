using System;
using System.Collections.Generic;
using DbLinq.Logging;
using DbLinq.Schema.Dbml;
using DbLinq.Vendor;

namespace DbMetal.Generator
{
	// Token: 0x0200000B RID: 11
	public interface IProcessor
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600006E RID: 110
		// (set) Token: 0x0600006F RID: 111
		ILogger Logger { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000070 RID: 112
		// (set) Token: 0x06000071 RID: 113
		ISchemaLoaderFactory SchemaLoaderFactory { get; set; }

		// Token: 0x06000072 RID: 114
		void Process(string[] args);

		// Token: 0x06000073 RID: 115
		void GenerateCode(Parameters parameters, Database dbSchema, ISchemaLoader schemaLoader, string filename);

		// Token: 0x06000074 RID: 116
		Database ReadSchema(Parameters parameters, out ISchemaLoader schemaLoader);

		// Token: 0x06000075 RID: 117
		Database ReadSchema(Parameters parameters, string filename);

		// Token: 0x06000076 RID: 118
		IEnumerable<ICodeGenerator> EnumerateCodeGenerators();

		// Token: 0x06000077 RID: 119
		ICodeGenerator FindCodeGenerator(Parameters parameters, string filename);
	}
}
