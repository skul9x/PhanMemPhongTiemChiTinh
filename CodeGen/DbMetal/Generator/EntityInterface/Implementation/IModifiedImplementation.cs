using System;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.EntityInterface.Implementation
{
	// Token: 0x02000025 RID: 37
	public class IModifiedImplementation : InterfaceImplementation
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		public override string InterfaceName
		{
			get
			{
				return "IModified";
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000C0EF File Offset: 0x0000A2EF
		public override void WriteHeader(CodeWriter writer, Table table, GenerationContext context)
		{
			writer.WriteCommentLine("IModified backing field");
			writer.WritePropertyWithBackingField(SpecificationDefinition.Public, "IsModified", writer.GetLiteralType(typeof(bool)));
			writer.WriteLine();
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000C122 File Offset: 0x0000A322
		public override void WritePropertyAfterSet(CodeWriter writer, Column property, GenerationContext context)
		{
			writer.WriteLine(writer.GetStatement(writer.GetAssignmentExpression("IsModified", writer.GetLiteralValue(true))));
		}

		// Token: 0x04000070 RID: 112
		private const string ModifiedName = "IsModified";
	}
}
