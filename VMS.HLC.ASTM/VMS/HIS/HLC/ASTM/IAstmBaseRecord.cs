using System;
using System.Collections.Generic;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000002 RID: 2
	public interface IAstmBaseRecord
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		// (set) Token: 0x06000002 RID: 2
		AstmCodingRules Rules { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3
		List<AstmField> AllAstmFields { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4
		// (set) Token: 0x06000005 RID: 5
		int RecordLength { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6
		// (set) Token: 0x06000007 RID: 7
		string DefaultValue { get; set; }

		// Token: 0x06000008 RID: 8
		void Parse(string baseRecord);

		// Token: 0x06000009 RID: 9
		string Create();
	}
}
