using System;
using System.IO;
using System.Text;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000032 RID: 50
	internal class \u0080\u008F\u0004
	{
		// Token: 0x06000227 RID: 551 RVA: 0x000103C0 File Offset: 0x0000CBC0
		internal \u0080\u008F\u0004(int row, int col, string link)
		{
			this.\u0003 = row;
			this.\u0001 = row;
			this.\u0004 = col;
			this.\u0002 = col;
			this.\u0005 = link;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000103FC File Offset: 0x0000CBFC
		internal \u0080\u008F\u0004(int row, int col, int rows, int cols, string link)
		{
			this.\u0001 = row;
			this.\u0003 = row + Math.Max(1, rows) - 1;
			this.\u0002 = col;
			this.\u0004 = col + Math.Max(1, cols) - 1;
			this.\u0005 = link;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00010448 File Offset: 0x0000CC48
		internal \u0080\u008F\u0004(\u009F\u008E\u0004 br)
		{
			this.Load(br);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00010458 File Offset: 0x0000CC58
		public string Link
		{
			get
			{
				return this.\u0005;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00010460 File Offset: 0x0000CC60
		internal void Load(\u009F\u008E\u0004 br)
		{
			this.\u0001 = (int)br.\u0002\u0098\u0004();
			this.\u0003 = (int)br.\u0002\u0098\u0004();
			this.\u0002 = (int)br.\u0002\u0098\u0004();
			this.\u0004 = (int)br.\u0002\u0098\u0004();
			this.\u0005 = \u0080\u008F\u0004.\u0080\u009A\u0004(br, out this.\u0006, out this.\u0007);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000104B8 File Offset: 0x0000CCB8
		internal static string \u0080\u009A\u0004(\u009F\u008E\u0004 br)
		{
			string text;
			string text2;
			return \u0080\u008F\u0004.\u0080\u009A\u0004(br, out text, out text2);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000104D0 File Offset: 0x0000CCD0
		private static string \u0080\u009A\u0004(\u009F\u008E\u0004 br, out string description, out string targetFrame)
		{
			string text = string.Empty;
			string text2;
			targetFrame = (text2 = null);
			description = text2;
			byte[] g = br.\u001D\u001E\u0004(\u0080\u008F\u0004.\u0008.Length);
			br.\u0001\u0098\u0004();
			\u0080\u008F\u0004.\u0081\u008F\u0004 u0081_u008F_u = (\u0080\u008F\u0004.\u0081\u008F\u0004)br.\u0001\u0098\u0004();
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0003) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0003)
			{
				description = \u0080\u008F\u0004.\u0006\u0098\u0004(br, br.\u0001\u0098\u0004(), true);
			}
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0005) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0005)
			{
				targetFrame = \u0080\u008F\u0004.\u0006\u0098\u0004(br, br.\u0001\u0098\u0004(), true);
			}
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0006) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0006)
			{
				text = \u0080\u008F\u0004.\u0006\u0098\u0004(br, br.\u0001\u0098\u0004(), true);
			}
			else if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0001) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0001)
			{
				g = br.\u001D\u001E\u0004(16);
				if (\u0080\u008F\u0004.\u0082\u009A\u0004(g, \u0080\u008F\u0004.\u000F))
				{
					br.\u009F\u0097\u0004();
					int count = br.\u0001\u0098\u0004();
					byte[] bytes = br.\u001D\u001E\u0004(count);
					br.\u001D\u001E\u0004(24);
					int num = br.\u0001\u0098\u0004();
					if (num > 0)
					{
						int num2 = br.\u0001\u0098\u0004();
						br.\u009F\u0097\u0004();
						text = "file:///" + \u0080\u008F\u0004.\u0006\u0098\u0004(br, num2 / 2, false);
					}
					else
					{
						text = "file:///" + Encoding.ASCII.GetString(bytes);
					}
				}
				else if (\u0080\u008F\u0004.\u0082\u009A\u0004(g, \u0080\u008F\u0004.\u000E))
				{
					text = \u0080\u008F\u0004.\u0006\u0098\u0004(br, br.\u0001\u0098\u0004() / 2, true);
					string text3 = text;
					char[] separator = new char[1];
					text = text3.Split(separator)[0];
				}
			}
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0004) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0004)
			{
				text = text + "#" + \u0080\u008F\u0004.\u0006\u0098\u0004(br, br.\u0001\u0098\u0004(), true);
			}
			return text;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0001063C File Offset: 0x0000CE3C
		internal void Save(\u0001\u008F\u0004 bw)
		{
			bw.Write((ushort)this.\u0001);
			bw.Write((ushort)this.\u0003);
			bw.Write((ushort)this.\u0002);
			bw.Write((ushort)this.\u0004);
			bw.Write(\u0080\u008F\u0004.\u0081\u009A\u0004(this.\u0005, this.\u0006, this.\u0007));
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001069C File Offset: 0x0000CE9C
		internal static byte[] \u0081\u009A\u0004(string link)
		{
			return \u0080\u008F\u0004.\u0081\u009A\u0004(link, null, null);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000106A8 File Offset: 0x0000CEA8
		internal static byte[] \u0081\u009A\u0004(string link, string description, string targetFrame)
		{
			\u0001\u008F\u0004 u0001_u008F_u = new \u0001\u008F\u0004(null);
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001E);
			u0001_u008F_u.Write(\u0080\u008F\u0004.\u0008);
			u0001_u008F_u.Write(2);
			\u0080\u008F\u0004.\u0081\u008F\u0004 u0081_u008F_u = \u0080\u008F\u0004.\u0084\u009A\u0004(link, description, targetFrame);
			u0001_u008F_u.Write((int)u0081_u008F_u);
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0003) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0003)
			{
				u0001_u008F_u.Write(description.Length + 1);
				\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, description, true);
			}
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0005) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0005)
			{
				u0001_u008F_u.Write(targetFrame.Length + 1);
				\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, targetFrame, true);
			}
			string text = (link != null) ? link : string.Empty;
			string text2 = string.Empty;
			int num = text.LastIndexOf('#');
			if (num > -1)
			{
				text2 = text.Substring(num);
				text = text.Substring(0, num);
			}
			if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0006) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0006)
			{
				u0001_u008F_u.Write(text.Length + 1);
				\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, text, true);
			}
			else if ((u0081_u008F_u & \u0080\u008F\u0004.\u0081\u008F\u0004.\u0001) == \u0080\u008F\u0004.\u0081\u008F\u0004.\u0001)
			{
				if (\u0080\u008F\u0004.\u0083\u009A\u0004(text))
				{
					u0001_u008F_u.Write(\u0080\u008F\u0004.\u000E);
					u0001_u008F_u.Write(2 * (text.Length + 1));
					\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, text, true);
				}
				else if (text.Length > 0)
				{
					u0001_u008F_u.Write(\u0080\u008F\u0004.\u000F);
					text = text.Replace('/', '\\');
					int num2 = 0;
					string text3 = text;
					while (text3.StartsWith("..\\"))
					{
						text3 = text3.Substring(3);
						num2++;
					}
					u0001_u008F_u.Write((short)num2);
					byte[] bytes = Encoding.Default.GetBytes(text3);
					u0001_u008F_u.Write(bytes.Length + 1);
					u0001_u008F_u.Write(bytes);
					u0001_u008F_u.Write(0);
					u0001_u008F_u.Write(new byte[]
					{
						byte.MaxValue,
						byte.MaxValue,
						173,
						222
					});
					for (int i = 0; i < 20; i++)
					{
						u0001_u008F_u.Write(0);
					}
					u0001_u008F_u.Write(6 + 2 * text3.Length);
					u0001_u008F_u.Write(2 * text3.Length);
					u0001_u008F_u.Write(3);
					\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, text3, false);
				}
			}
			if (text2.Length > 0)
			{
				u0001_u008F_u.Write(text2.Length + 1);
				\u0080\u008F\u0004.\u0011\u0098\u0004(u0001_u008F_u, text2, true);
			}
			MemoryStream memoryStream = u0001_u008F_u.\u0002.BaseStream as MemoryStream;
			byte[] result = memoryStream.ToArray();
			memoryStream.Close();
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000108E0 File Offset: 0x0000D0E0
		private static bool \u0082\u009A\u0004(byte[] g1, byte[] g2)
		{
			if (g1.Length != 16 || g2.Length != 16)
			{
				return false;
			}
			for (int i = 0; i < 16; i++)
			{
				if (g1[i] != g2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00010918 File Offset: 0x0000D118
		private static string \u0006\u0098\u0004(\u009F\u008E\u0004 br, int count, bool zeroTerminated)
		{
			char[] array = new char[count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (char)br.\u0002\u0098\u0004();
			}
			return new string(array, 0, array.Length - (zeroTerminated ? 1 : 0));
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00010958 File Offset: 0x0000D158
		private static void \u0011\u0098\u0004(\u0001\u008F\u0004 bw, string text, bool zeroTerminated)
		{
			char[] array = text.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				bw.Write((ushort)array[i]);
			}
			if (zeroTerminated)
			{
				bw.Write(0);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00010990 File Offset: 0x0000D190
		private static bool \u0083\u009A\u0004(string link)
		{
			if (link == null || link.Length == 0)
			{
				return false;
			}
			string text = link.ToLower();
			return text.StartsWith("http:") || text.StartsWith("https:") || text.StartsWith("mailto:") || text.StartsWith("ftp:") || text.StartsWith("file:") || (text.EndsWith("/") || text.EndsWith(".htm") || text.EndsWith(".html") || text.EndsWith(".asp") || text.EndsWith(".aspx"));
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00010A38 File Offset: 0x0000D238
		private static \u0080\u008F\u0004.\u0081\u008F\u0004 \u0084\u009A\u0004(string link, string description, string targetFrame)
		{
			if (link == null)
			{
				link = string.Empty;
			}
			\u0080\u008F\u0004.\u0081\u008F\u0004 u0081_u008F_u = (\u0080\u008F\u0004.\u0081\u008F\u0004)0;
			if (!link.StartsWith("#"))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0001;
			}
			if (link.StartsWith("\\\\"))
			{
				u0081_u008F_u |= (\u0080\u008F\u0004.\u0081\u008F\u0004.\u0002 | \u0080\u008F\u0004.\u0081\u008F\u0004.\u0006);
			}
			if (link != null && link.IndexOf("#") > -1)
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0004;
			}
			if (\u0080\u008F\u0004.\u0083\u009A\u0004(link))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0002;
			}
			if (link.Length >= 3 && link[1] == ':' && (link[2] == '\\' || link[2] == '/'))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0002;
			}
			if (link.Length >= 3 && link[0] == '.' && link[1] == '.' && (link[2] == '\\' || link[2] == '/'))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0002;
			}
			if (!string.IsNullOrEmpty(description))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0003;
			}
			if (!string.IsNullOrEmpty(targetFrame))
			{
				u0081_u008F_u |= \u0080\u008F\u0004.\u0081\u008F\u0004.\u0005;
			}
			return u0081_u008F_u;
		}

		// Token: 0x04000291 RID: 657
		internal int \u0001;

		// Token: 0x04000292 RID: 658
		internal int \u0002;

		// Token: 0x04000293 RID: 659
		internal int \u0003;

		// Token: 0x04000294 RID: 660
		internal int \u0004;

		// Token: 0x04000295 RID: 661
		internal string \u0005;

		// Token: 0x04000296 RID: 662
		internal string \u0006;

		// Token: 0x04000297 RID: 663
		internal string \u0007;

		// Token: 0x04000298 RID: 664
		private static byte[] \u0008 = new byte[]
		{
			208,
			201,
			234,
			121,
			249,
			186,
			206,
			17,
			140,
			130,
			0,
			170,
			0,
			75,
			169,
			11
		};

		// Token: 0x04000299 RID: 665
		private static byte[] \u000E = new byte[]
		{
			224,
			201,
			234,
			121,
			249,
			186,
			206,
			17,
			140,
			130,
			0,
			170,
			0,
			75,
			169,
			11
		};

		// Token: 0x0400029A RID: 666
		private static byte[] \u000F = new byte[]
		{
			3,
			3,
			0,
			0,
			0,
			0,
			0,
			0,
			192,
			0,
			0,
			0,
			0,
			0,
			0,
			70
		};

		// Token: 0x02000033 RID: 51
		[Flags]
		private enum \u0081\u008F\u0004
		{
			// Token: 0x0400029C RID: 668
			\u0001 = 1,
			// Token: 0x0400029D RID: 669
			\u0002 = 2,
			// Token: 0x0400029E RID: 670
			\u0003 = 20,
			// Token: 0x0400029F RID: 671
			\u0004 = 8,
			// Token: 0x040002A0 RID: 672
			\u0005 = 128,
			// Token: 0x040002A1 RID: 673
			\u0006 = 256
		}
	}
}
