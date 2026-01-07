using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200003B RID: 59
	public class TermVectorParameters
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003A58 File Offset: 0x00001C58
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00003A6F File Offset: 0x00001C6F
		public IEnumerable<string> Fields { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003A78 File Offset: 0x00001C78
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00003A8F File Offset: 0x00001C8F
		public TermVectorParameterOptions Options { get; set; }
	}
}
