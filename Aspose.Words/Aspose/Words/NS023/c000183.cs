using System;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;
using Aspose.Words.NS037;

namespace Aspose.Words.NS023
{
	// Token: 0x020002AA RID: 682
	internal class c000183
	{
		// Token: 0x06001766 RID: 5990 RVA: 0x00066580 File Offset: 0x00064780
		private c000183()
		{
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0006659C File Offset: 0x0006479C
		internal static Color m0004eb(string p0)
		{
			Match match = c000183.f000760.Match(p0);
			string value = match.Groups["action"].Value;
			string value2 = match.Groups["name"].Value;
			string value3 = match.Groups["code"].Value;
			string value4 = match.Groups["shortcode"].Value;
			if (c0001c3.m00064e(value))
			{
				int alpha = 239;
				string value5;
				if ((value5 = match.Groups["action1"].Value) != null)
				{
					int red;
					if (!(value5 == "fill"))
					{
						if (!(value5 == "lineOrFill"))
						{
							if (!(value5 == "shadow"))
							{
								goto IL_D8;
							}
							red = 243;
						}
						else
						{
							red = 241;
						}
					}
					else
					{
						red = 240;
					}
					string value6;
					if ((value6 = match.Groups["action2"].Value) != null)
					{
						int green;
						if (!(value6 == "darken"))
						{
							if (!(value6 == "lighten"))
							{
								if (!(value6 == "add"))
								{
									goto IL_139;
								}
								green = 3;
							}
							else
							{
								green = 2;
							}
						}
						else
						{
							green = 1;
						}
						int blue = c000239.m00076c(match.Groups["actioncode"].Value);
						return Color.FromArgb(alpha, red, green, blue);
					}
					IL_139:
					throw new InvalidOperationException(c000183.m0004ee(p0));
				}
				IL_D8:
				throw new InvalidOperationException(c000183.m0004ee(p0));
			}
			if (c0001c3.m00064e(value2))
			{
				if (value2 == "window")
				{
					return Color.FromArgb(239, 17, 0, 0);
				}
				if (value2 == "windowText")
				{
					return Color.Black;
				}
				if (value2 == "this")
				{
					return Color.FromArgb(0);
				}
				return Color.FromArgb(c000184.m0004f2(value2));
			}
			else
			{
				if (c0001c3.m00064e(value3))
				{
					return c0001b6.m0005fa(value3);
				}
				if (c0001c3.m00064e(value4))
				{
					StringBuilder stringBuilder = new StringBuilder(6);
					foreach (char value7 in value4)
					{
						stringBuilder.Append(value7);
						stringBuilder.Append(value7);
					}
					return c0001b6.m0005fa(stringBuilder.ToString());
				}
				throw new InvalidOperationException(c000183.m0004ee(p0));
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000667E0 File Offset: 0x000649E0
		internal static string m0004ec(Color p0)
		{
			return c000183.m0004ec(p0, true, false);
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000667EC File Offset: 0x000649EC
		internal static string m0004ec(Color p0, bool p1, bool p2)
		{
			if (p0.ToArgb() == 0)
			{
				return "this";
			}
			if (p0.A == 239)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (p0.R >= 240)
				{
					switch (p0.R)
					{
					case 240:
						stringBuilder.Append("fill ");
						goto IL_A7;
					case 241:
						stringBuilder.Append("lineOrFill ");
						goto IL_A7;
					case 243:
						stringBuilder.Append("shadow ");
						goto IL_A7;
					case 244:
						return null;
					case 247:
						return null;
					}
					throw new InvalidOperationException(c000183.m0004ed(p0));
					IL_A7:
					switch (p0.G)
					{
					case 1:
						stringBuilder.Append("darken");
						break;
					case 2:
						stringBuilder.Append("lighten");
						break;
					case 3:
						stringBuilder.Append("add");
						break;
					default:
						throw new InvalidOperationException(c000183.m0004ed(p0));
					}
					stringBuilder.AppendFormat("({0})", p0.B);
				}
				else
				{
					byte r = p0.R;
					if (r != 17)
					{
						throw new InvalidOperationException(c000183.m0004ed(p0));
					}
					stringBuilder.Append("window");
				}
				return stringBuilder.ToString();
			}
			string text = c000184.m0004f3(p0.ToArgb());
			if (text != "")
			{
				return text;
			}
			if (p1 && p0.A == 255 && c000183.m0004f1(p0.R) && c000183.m0004f1(p0.G) && c000183.m0004f1(p0.B))
			{
				return string.Format("#{0}{1}{2}", c000183.m0004f0(p0.R), c000183.m0004f0(p0.G), c000183.m0004f0(p0.B));
			}
			string text2 = string.Format("#{0}{1}{2}", c000183.m0004ef(p0.R), c000183.m0004ef(p0.G), c000183.m0004ef(p0.B));
			if (p2)
			{
				return text2.ToUpper();
			}
			return text2;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x00066A04 File Offset: 0x00064C04
		private static string m0004ed(Color p0)
		{
			return string.Format(string.Intern("Unknown color type encountered during WordML export - {0}."), p0.ToString());
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x00066A24 File Offset: 0x00064C24
		private static string m0004ee(string p0)
		{
			return string.Format(string.Intern("Unknown color type encountered during WordML import - {0}."), p0);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x00066A38 File Offset: 0x00064C38
		private static string m0004ef(byte p0)
		{
			return p0.ToString("x2");
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00066A48 File Offset: 0x00064C48
		private static string m0004f0(byte p0)
		{
			return (p0 % 16).ToString("x");
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00066A68 File Offset: 0x00064C68
		private static bool m0004f1(byte p0)
		{
			return p0 / 16 == p0 % 16;
		}

		// Token: 0x04001694 RID: 5780
		private static readonly Regex f000760 = new Regex("^((?<action>(?<action1>[a-z]+) (?<action2>[a-z]+)\\((?<actioncode>\\d+)\\))|(?<code>[0-9a-f]{6})|((?<name>[a-z]+).*)|(#(?<code>[0-9a-f]{6}).*)|(#(?<shortcode>[0-9a-f]{3}).*))$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
