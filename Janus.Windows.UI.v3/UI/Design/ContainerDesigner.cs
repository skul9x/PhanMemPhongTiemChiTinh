using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200011E RID: 286
	public class ContainerDesigner : ScrollableControlDesigner
	{
		// Token: 0x06001C2C RID: 7212 RVA: 0x000B3137 File Offset: 0x000B1337
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = true;
		}
	}
}
