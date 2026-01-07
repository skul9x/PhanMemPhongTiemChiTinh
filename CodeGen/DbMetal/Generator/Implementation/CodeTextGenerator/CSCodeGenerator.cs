using System;
using System.IO;
using System.Text;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.Implementation.CodeTextGenerator
{
	// Token: 0x02000032 RID: 50
	public class CSCodeGenerator : CodeGenerator
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		public override string LanguageCode
		{
			get
			{
				return "C#";
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000E20C File Offset: 0x0000C40C
		public override string Extension
		{
			get
			{
				return ".cs";
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000E224 File Offset: 0x0000C424
		protected override CodeWriter CreateCodeWriter(TextWriter textWriter)
		{
			return new CSCodeWriter(textWriter, false);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000E23D File Offset: 0x0000C43D
		protected override void WriteDataContextTable(CodeWriter writer, Table table)
		{
			writer.WriteLine("public Table<{1}> {0} {{ get {{ return GetTable<{1}>(); }} }}", table.Member, table.Type.Name);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000E260 File Offset: 0x0000C460
		protected override string WriteProcedureBodyMethodCall(CodeWriter writer, Function procedure, GenerationContext context)
		{
			string text = "result";
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Parameter parameter in procedure.Parameters)
			{
				if (parameter.DirectionIn)
				{
					stringBuilder.AppendFormat(", {0}", parameter.Name);
				}
			}
			writer.WriteLine(string.Format("var {0} = ExecuteMethodCall(this, (MethodInfo)MethodBase.GetCurrentMethod(){1});", text, stringBuilder));
			return text;
		}
	}
}
