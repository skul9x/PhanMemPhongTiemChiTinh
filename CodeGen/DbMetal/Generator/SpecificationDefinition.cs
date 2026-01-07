using System;

namespace DbMetal.Generator
{
	// Token: 0x02000012 RID: 18
	[Flags]
	public enum SpecificationDefinition
	{
		// Token: 0x04000022 RID: 34
		ProtectionClass = 15,
		// Token: 0x04000023 RID: 35
		Public = 0,
		// Token: 0x04000024 RID: 36
		Protected = 1,
		// Token: 0x04000025 RID: 37
		Private = 2,
		// Token: 0x04000026 RID: 38
		Internal = 4,
		// Token: 0x04000027 RID: 39
		InheritanceClass = 65280,
		// Token: 0x04000028 RID: 40
		Abstract = 256,
		// Token: 0x04000029 RID: 41
		Virtual = 512,
		// Token: 0x0400002A RID: 42
		Override = 1024,
		// Token: 0x0400002B RID: 43
		Static = 2048,
		// Token: 0x0400002C RID: 44
		Sealed = 4096,
		// Token: 0x0400002D RID: 45
		New = 8192,
		// Token: 0x0400002E RID: 46
		DomainClass = 983040,
		// Token: 0x0400002F RID: 47
		Partial = 65536,
		// Token: 0x04000030 RID: 48
		DirectionClass = 240,
		// Token: 0x04000031 RID: 49
		In = 16,
		// Token: 0x04000032 RID: 50
		Out = 32,
		// Token: 0x04000033 RID: 51
		Ref = 48,
		// Token: 0x04000034 RID: 52
		Event = 1048576
	}
}
