using System;
using System.CodeDom.Compiler;
using System.IO;
using DbLinq.Schema.Dbml;
using Microsoft.VisualBasic;

namespace DbMetal.Generator.Implementation.CodeDomGenerator
{
	// Token: 0x0200001C RID: 28
	public class VisualBasicCodeDomGenerator : AbstractCodeDomGenerator
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		public override string LanguageCode
		{
			get
			{
				return "VB";
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0000BB08 File Offset: 0x00009D08
		public override string Extension
		{
			get
			{
				return ".vb";
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000BB20 File Offset: 0x00009D20
		public override void Write(TextWriter textWriter, Database dbSchema, GenerationContext context)
		{
			new VBCodeProvider().CreateGenerator(textWriter).GenerateCodeFromNamespace(this.GenerateCodeDomModel(dbSchema), textWriter, new CodeGeneratorOptions
			{
				BracingStyle = "C"
			});
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000BB5C File Offset: 0x00009D5C
		public override void Write(Database dbSchema, GenerationContext context)
		{
			new VBCodeProvider().CreateGenerator().GenerateCodeFromNamespace(this.GenerateCodeDomModel(dbSchema), null, new CodeGeneratorOptions
			{
				BracingStyle = "C"
			});
		}
	}
}
