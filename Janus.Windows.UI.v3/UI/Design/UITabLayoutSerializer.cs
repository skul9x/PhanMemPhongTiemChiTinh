using System;
using Janus.Windows.Common.Design;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200014D RID: 333
	public class UITabLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x000B7E7D File Offset: 0x000B607D
		protected override Type LayoutType
		{
			get
			{
				return typeof(UITabLayout);
			}
		}
	}
}
