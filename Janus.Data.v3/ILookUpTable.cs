using System;

namespace Janus.Data
{
	// Token: 0x02000077 RID: 119
	public interface ILookUpTable
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000849 RID: 2121
		bool ReplaceValues { get; }

		// Token: 0x0600084A RID: 2122
		IJanusValueItem GetItemFromValue(object value);

		// Token: 0x0600084B RID: 2123
		IJanusValueItem GetItemFromText(string text);
	}
}
