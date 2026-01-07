using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200003A RID: 58
	[Flags]
	public enum TermVectorParameterOptions
	{
		// Token: 0x04000070 RID: 112
		Default = 0,
		// Token: 0x04000071 RID: 113
		TermFrequency = 1,
		// Token: 0x04000072 RID: 114
		DocumentFrequency = 2,
		// Token: 0x04000073 RID: 115
		Positions = 4,
		// Token: 0x04000074 RID: 116
		Offsets = 8,
		// Token: 0x04000075 RID: 117
		TermFrequency_InverseDocumentFrequency = 16,
		// Token: 0x04000076 RID: 118
		All = 31
	}
}
