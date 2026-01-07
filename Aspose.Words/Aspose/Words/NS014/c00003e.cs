using System;
using System.Collections;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS014
{
	// Token: 0x020001D3 RID: 467
	internal class c00003e : IComparer
	{
		// Token: 0x060011C0 RID: 4544 RVA: 0x00041EBC File Offset: 0x000400BC
		public int Compare(object x, object y)
		{
			ShapeBase shapeBase = (ShapeBase)x;
			ShapeBase shapeBase2 = (ShapeBase)y;
			int num = shapeBase.ZOrder.CompareTo(shapeBase2.ZOrder);
			if (num == 0)
			{
				num = shapeBase.p0000a6.CompareTo(shapeBase2.p0000a6);
			}
			return num;
		}
	}
}
