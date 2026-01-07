using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000C9 RID: 201
	public class RibbonLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00063200 File Offset: 0x00061400
		protected override Type LayoutType
		{
			get
			{
				return typeof(RibbonLayout);
			}
		}
	}
}
