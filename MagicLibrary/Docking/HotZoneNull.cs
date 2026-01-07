using System;
using System.Drawing;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200005D RID: 93
	public class HotZoneNull : HotZone
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00019A7C File Offset: 0x00018A7C
		public HotZoneNull(Rectangle hotArea) : base(hotArea, hotArea)
		{
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00019A86 File Offset: 0x00018A86
		public override void DrawIndicator(Point mousePos)
		{
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00019A89 File Offset: 0x00018A89
		public override void RemoveIndicator(Point mousePos)
		{
		}
	}
}
