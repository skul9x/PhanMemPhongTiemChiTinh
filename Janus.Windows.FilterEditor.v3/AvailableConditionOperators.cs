using System;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000016 RID: 22
	[Flags]
	public enum AvailableConditionOperators
	{
		// Token: 0x04000089 RID: 137
		Default = 0,
		// Token: 0x0400008A RID: 138
		Equal = 1,
		// Token: 0x0400008B RID: 139
		NotEqual = 2,
		// Token: 0x0400008C RID: 140
		GreaterThan = 4,
		// Token: 0x0400008D RID: 141
		LessThan = 8,
		// Token: 0x0400008E RID: 142
		GreaterThanOrEqualTo = 16,
		// Token: 0x0400008F RID: 143
		LessThanOrEqualTo = 32,
		// Token: 0x04000090 RID: 144
		Between = 64,
		// Token: 0x04000091 RID: 145
		NotBetween = 128,
		// Token: 0x04000092 RID: 146
		Contains = 256,
		// Token: 0x04000093 RID: 147
		NotContains = 512,
		// Token: 0x04000094 RID: 148
		BeginsWith = 1024,
		// Token: 0x04000095 RID: 149
		EndsWith = 2048,
		// Token: 0x04000096 RID: 150
		IsNull = 4096,
		// Token: 0x04000097 RID: 151
		NotIsNull = 8192,
		// Token: 0x04000098 RID: 152
		IsEmpty = 16384,
		// Token: 0x04000099 RID: 153
		NotIsEmpty = 32768,
		// Token: 0x0400009A RID: 154
		AnyOf = 65536,
		// Token: 0x0400009B RID: 155
		NoneOf = 131072,
		// Token: 0x0400009C RID: 156
		All = 262143
	}
}
