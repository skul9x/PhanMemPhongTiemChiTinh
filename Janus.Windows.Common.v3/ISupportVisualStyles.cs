using System;

namespace Janus.Windows.Common
{
	// Token: 0x02000022 RID: 34
	public interface ISupportVisualStyles
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000234 RID: 564
		// (set) Token: 0x06000235 RID: 565
		VisualStyleManager VisualStyleManager { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000236 RID: 566
		// (set) Token: 0x06000237 RID: 567
		string ColorScheme { get; set; }
	}
}
