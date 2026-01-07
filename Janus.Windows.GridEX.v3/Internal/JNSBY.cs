using System;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000A6 RID: 166
	internal interface JNSBY
	{
		// Token: 0x060012FF RID: 4863
		void AddListener(JNSQ listener);

		// Token: 0x06001300 RID: 4864
		void RemoveListener(JNSQ listener);

		// Token: 0x06001301 RID: 4865
		void StartDrag(JNSN item, int offsetX, int offsetY);
	}
}
