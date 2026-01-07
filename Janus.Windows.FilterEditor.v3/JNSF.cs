using System;
using Janus.Data;
using Janus.Windows.Common;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000012 RID: 18
	internal interface JNSF
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000CE RID: 206
		FilterEditor FilterEditor { get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000CF RID: 207
		BuiltInTextList BuiltInTextList { get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000D0 RID: 208
		IJanusCondition FilterCondition { get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D1 RID: 209
		int RowHeight { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D2 RID: 210
		VisualStyleManager VisualStyleManager { get; }

		// Token: 0x060000D3 RID: 211
		void OnChildConditionRemoved(JNSI fContainer);

		// Token: 0x060000D4 RID: 212
		void OnChildConditionAdded(IJanusCondition condition);

		// Token: 0x060000D5 RID: 213
		void InvalidateConditions();

		// Token: 0x060000D6 RID: 214
		void OnConditionChanged();
	}
}
