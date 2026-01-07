using System;
using Janus.Windows.Common.Design;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200014E RID: 334
	public class UIPanelLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000B7E91 File Offset: 0x000B6091
		protected override Type LayoutType
		{
			get
			{
				return typeof(UIPanelLayout);
			}
		}
	}
}
