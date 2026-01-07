using System;
using Janus.Windows.Common.Design;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200014C RID: 332
	public class UICommandBarsLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x000B7E69 File Offset: 0x000B6069
		protected override Type LayoutType
		{
			get
			{
				return typeof(UICommandBarsLayout);
			}
		}
	}
}
