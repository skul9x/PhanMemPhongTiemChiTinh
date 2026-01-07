using System;

namespace DbMetal.Generator
{
	// Token: 0x02000031 RID: 49
	public class ParameterDefinition
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000E1AC File Offset: 0x0000C3AC
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000E1C3 File Offset: 0x0000C3C3
		public string Name { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000E1CC File Offset: 0x0000C3CC
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000E1E3 File Offset: 0x0000C3E3
		public Type Type { get; set; }

		// Token: 0x04000087 RID: 135
		public AttributeDefinition Attribute;

		// Token: 0x04000088 RID: 136
		public SpecificationDefinition SpecificationDefinition;
	}
}
