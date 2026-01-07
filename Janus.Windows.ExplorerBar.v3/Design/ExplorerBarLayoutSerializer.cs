using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200005D RID: 93
	public class ExplorerBarLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x000232DD File Offset: 0x000214DD
		protected override Type LayoutType
		{
			get
			{
				return typeof(ExplorerBarLayout);
			}
		}
	}
}
