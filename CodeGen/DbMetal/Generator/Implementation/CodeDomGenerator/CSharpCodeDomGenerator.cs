using System;
using System.CodeDom.Compiler;
using System.IO;
using DbLinq.Schema.Dbml;
using Microsoft.CSharp;

namespace DbMetal.Generator.Implementation.CodeDomGenerator
{
	// Token: 0x0200002D RID: 45
	public class CSharpCodeDomGenerator : AbstractCodeDomGenerator
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000CF0C File Offset: 0x0000B10C
		public override string LanguageCode
		{
			get
			{
				return "C#2";
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000CF24 File Offset: 0x0000B124
		public override string Extension
		{
			get
			{
				return ".cs2";
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public override void Write(TextWriter textWriter, Database dbSchema, GenerationContext context)
		{
			new CSharpCodeProvider().CreateGenerator(textWriter).GenerateCodeFromNamespace(this.GenerateCodeDomModel(dbSchema), textWriter, new CodeGeneratorOptions
			{
				BracingStyle = "C"
			});
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000CF78 File Offset: 0x0000B178
		public override void Write(Database dbSchema, GenerationContext context)
		{
			new CSharpCodeProvider().CreateGenerator().GenerateCodeFromNamespace(this.GenerateCodeDomModel(dbSchema), null, new CodeGeneratorOptions
			{
				BracingStyle = "C"
			});
		}
	}
}
