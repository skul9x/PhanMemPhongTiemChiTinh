using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000032 RID: 50
	public class ButtonBarLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001CB25 File Offset: 0x0001AD25
		protected override Type LayoutType
		{
			get
			{
				return typeof(ButtonBarLayout);
			}
		}
	}
}
