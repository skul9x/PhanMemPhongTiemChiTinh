using System;
using System.Drawing;

namespace Crownwood.Magic.Common
{
	// Token: 0x02000011 RID: 17
	public class ColorHelper
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00003828 File Offset: 0x00002828
		public static Color TabBackgroundFromBaseColor(Color backColor)
		{
			Color result;
			if (backColor.R == 212 && backColor.G == 208 && backColor.B == 200)
			{
				result = Color.FromArgb(247, 243, 233);
			}
			else if (backColor.R == 236 && backColor.G == 233 && backColor.B == 216)
			{
				result = Color.FromArgb(255, 251, 233);
			}
			else
			{
				int red = (int)(byte.MaxValue - (byte.MaxValue - backColor.R) / 2);
				int green = (int)(byte.MaxValue - (byte.MaxValue - backColor.G) / 2);
				int blue = (int)(byte.MaxValue - (byte.MaxValue - backColor.B) / 2);
				result = Color.FromArgb(red, green, blue);
			}
			return result;
		}
	}
}
