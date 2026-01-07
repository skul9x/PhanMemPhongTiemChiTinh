using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000E6 RID: 230
	public class GridEXLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x0008C888 File Offset: 0x0008AA88
		protected override Type LayoutType
		{
			get
			{
				return typeof(GridEXLayout);
			}
		}
	}
}
