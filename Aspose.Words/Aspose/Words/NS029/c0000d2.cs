using System;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000300 RID: 768
	internal class c0000d2
	{
		// Token: 0x06001B1B RID: 6939 RVA: 0x00083438 File Offset: 0x00081638
		private c0000d2()
		{
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x00083440 File Offset: 0x00081640
		internal static void m00001a(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (p00000a == "Word.Bookmark.Start")
				{
					p0.p000655[c.p0000a6] = c.p0000a1;
					BookmarkStart bookmarkStart = new BookmarkStart(p0.p00001f, c.p0000a1);
					if (c.p0000ab >= 0 && c.p0000ac >= 0)
					{
						bookmarkStart.p000614 = c.p0000ab;
						bookmarkStart.p000615 = c.p0000ac + 1;
					}
					p0.m0010c0(bookmarkStart);
					return;
				}
				if (!(p00000a == "Word.Bookmark.End"))
				{
					if (!(p00000a == "Word.Comment.Start") && !(p00000a == "Word.Comment.End"))
					{
						if (p00000a == "Word.Insertion")
						{
							p0.f001f11 = c0000d2.m000241(c, enum0001fa.f000ab5);
							c0000d2.m000242(p0);
							p0.f001f11 = null;
							return;
						}
						if (!(p00000a == "Word.Deletion"))
						{
							return;
						}
						p0.f001f12 = c0000d2.m000241(c, enum0001fa.f000ab6);
						c0000d2.m000242(p0);
						p0.f001f12 = null;
					}
				}
				else
				{
					string text = (string)p0.p000655[c.p0000a6];
					if (text != null)
					{
						BookmarkEnd p = new BookmarkEnd(p0.p00001f, text);
						p0.m0010c0(p);
						p0.p000655.Remove(c.p0000a6);
						return;
					}
				}
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000835B8 File Offset: 0x000817B8
		public static void m00023a(c00028a p0, c0004c6 p1)
		{
			c0000d2.c000206 c = new c0000d2.c000206(p1);
			if (!c.p0000ad)
			{
				return;
			}
			c00023b c00023b = new c00023b();
			c00023b.p0000a8 = c.p0000a8;
			c00023b.p0003a1 = c.p00017b;
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (p00000a == "Word.Insertion")
				{
					c00023b.p0005c0 = true;
					p0.p0005d2 = c00023b;
					return;
				}
				if (!(p00000a == "Word.Numbering"))
				{
					return;
				}
				c0000d2.m00023b(c00023b, c.p0000aa);
				c00023b.p0005c1 = true;
				p0.p0005d2 = c00023b;
			}
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00083644 File Offset: 0x00081844
		internal static void m00023b(c00023b p0, string p1)
		{
			int num = 0;
			int num2 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			while (num < p1.Length && p1[num] == '%')
			{
				num++;
				stringBuilder.Append(p1[num] - '1');
				p0.p0005c2[num2] = (byte)stringBuilder.Length;
				num += 2;
				p0.p0005c4[num2] = (int)(p1[num] - '0');
				num += 2;
				p0.p0005c3[num2] = (NumberStyle)(p1[num] - '0');
				num += 2;
				if (num < p1.Length && p1[num] != '%')
				{
					stringBuilder.Append(p1[num]);
					num++;
				}
				num2++;
			}
			p0.p00035f = stringBuilder.ToString();
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00083708 File Offset: 0x00081908
		public static void m00023c(c00028a p0, c0001fe p1, c0004c1 p2)
		{
			c0004c6 p0000a = p2.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (!(p00000a == "Word.Formatting"))
				{
					return;
				}
				while (p0000a.m000238("annotation"))
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null)
					{
						if (p0001e == "content")
						{
							while (p0000a.m000238("content"))
							{
								string p0001e2;
								if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "pPr")
								{
									object obj = p0.m0006ed(1125);
									p0.m000071(1125);
									c00009f c00009f = (c00009f)p0.Clone();
									p0.ClearAttrs();
									c0004bf.m00001a(p2, p0, p1, false);
									c00009f.m0006f0(p0);
									if (obj != null)
									{
										p0.SetAttr(1125, obj);
									}
									p0.p000577 = new c00026c(c00009f, c.p0000a8, c.p00017b);
								}
								else
								{
									p0000a.m00087d();
								}
							}
							continue;
						}
					}
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00083820 File Offset: 0x00081A20
		public static void m00023d(c0001e0 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (!(p00000a == "Word.Formatting"))
				{
					return;
				}
				while (p0000a.m000238("annotation"))
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null)
					{
						if (p0001e == "content")
						{
							while (p0000a.m000238("content"))
							{
								string p0001e2;
								if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "sectPr")
								{
									c00009f c00009f = (c00009f)p0.Clone();
									p0.ClearAttrs();
									Section p2 = (Section)p1.p000653.GetAncestor(NodeType.Section);
									c0000e3.m00001a(p1, p2);
									c00009f.m0006f0(p0);
									p0.p000577 = new c00026c(c00009f, c.p0000a8, c.p00017b);
								}
								else
								{
									p0000a.m00087d();
								}
							}
							continue;
						}
					}
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x0008391C File Offset: 0x00081B1C
		public static void m00023e(c000068 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (!(p00000a == "Word.Formatting"))
				{
					return;
				}
				while (p0000a.m000238("annotation"))
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null && p0001e == "content")
					{
						c00009f c00009f = (c00009f)p0.Clone();
						p0.ClearAttrs();
						c0000c7.m00001a(p1, p0);
						c00009f.m0006f0(p0);
						p0.p000577 = new c00026c(c00009f, c.p0000a8, c.p00017b);
					}
					else
					{
						p0000a.m00087d();
					}
				}
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x000839C4 File Offset: 0x00081BC4
		public static void m00023f(c000066 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (!(p00000a == "Word.Formatting"))
				{
					return;
				}
				while (p0000a.m000238("annotation"))
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null && p0001e == "content")
					{
						c00009f c00009f = (c00009f)p0.Clone();
						p0.ClearAttrs();
						c0000bf.m0001eb(p0, p1);
						c00009f.m0006f0(p0);
						p0.p000577 = new c00026c(c00009f, c.p0000a8, c.p00017b);
					}
					else
					{
						p0000a.m00087d();
					}
				}
			}
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00083A6C File Offset: 0x00081C6C
		public static void m000240(c0001fe p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p0000ad)
			{
				return;
			}
			string p00000a;
			if ((p00000a = c.p00000a) != null)
			{
				if (p00000a == "Word.Insertion")
				{
					p0.SetAttr(14, c0000d2.m000241(c, enum0001fa.f000ab5));
					return;
				}
				if (p00000a == "Word.Deletion")
				{
					p0.SetAttr(12, c0000d2.m000241(c, enum0001fa.f000ab6));
					return;
				}
				if (!(p00000a == "Word.Formatting"))
				{
					return;
				}
				while (p0000a.m000238("annotation"))
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null)
					{
						if (p0001e == "content")
						{
							while (p0000a.m000238("content"))
							{
								string p0001e2;
								if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "rPr")
								{
									object obj = p0.m0006ed(14);
									p0.m000071(14);
									object obj2 = p0.m0006ed(12);
									p0.m000071(12);
									c00009f c00009f = (c00009f)p0.Clone();
									p0.ClearAttrs();
									c0000c4.m00001a(p1, p0);
									p0.m000071(14);
									p0.m000071(12);
									c00009f.m0006f0(p0);
									if (obj != null)
									{
										p0.SetAttr(14, obj);
									}
									if (obj2 != null)
									{
										p0.SetAttr(12, obj2);
									}
									p0.p000577 = new c00026c(c00009f, c.p0000a8, c.p00017b);
								}
								else
								{
									p0000a.m00087d();
								}
							}
							continue;
						}
					}
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00083BE4 File Offset: 0x00081DE4
		private static c0001f9 m000241(c0000d2.c000206 p0, enum0001fa p1)
		{
			return new c0001f9(p1)
			{
				p0000a8 = p0.p0000a8,
				p0003a1 = p0.p00017b
			};
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00083C14 File Offset: 0x00081E14
		private static void m000242(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("annotation"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "content")
					{
						while (p0000a.m000238("content"))
						{
							string p0001e2;
							if ((p0001e2 = p0000a.p0001e3) != null)
							{
								if (p0001e2 == "r")
								{
									c0000d3.m00001a(p0);
									continue;
								}
								if (p0001e2 == "annotation")
								{
									c0000d2.m00001a(p0);
									continue;
								}
							}
							p0000a.m00087d();
						}
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00083CA8 File Offset: 0x00081EA8
		internal static Comment m000243(c0001fe p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			c0000d2.c000206 c = new c0000d2.c000206(p0000a);
			if (!c.p00017c)
			{
				return null;
			}
			Comment comment = new Comment(p1.p00001f, p0);
			comment.Author = c.p0000a8;
			comment.Initial = c.p0000a9;
			comment.DateTime = c.p00017b;
			while (p0000a.m000238("annotation"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "content")
				{
					c0000d1.m00001a(p1, comment);
				}
				else
				{
					p0000a.m00087d();
				}
			}
			return comment;
		}

		// Token: 0x02000301 RID: 769
		private class c000206
		{
			// Token: 0x06001B27 RID: 6951 RVA: 0x00083D34 File Offset: 0x00081F34
			internal c000206(c0004c6 reader)
			{
				while (reader.m000881())
				{
					string p0001e;
					switch (p0001e = reader.p0001e3)
					{
					case "id":
						this.f0001ce = c000239.m00076c(reader.p000158);
						break;
					case "createdate":
						this.f000aca = c000239.m00076a(reader.p000158);
						break;
					case "name":
						this.f00055e = reader.p000158;
						break;
					case "author":
						this.f0005be = reader.p000158;
						break;
					case "initials":
						this.f0005bf = reader.p000158;
						break;
					case "original":
						this.f0005c0 = reader.p000158;
						break;
					case "type":
						this.f000041 = reader.p000158;
						break;
					case "col-first":
						this.f0005c1 = c000239.m00076c(reader.p000158);
						break;
					case "col-last":
						this.f0005c2 = c000239.m00076c(reader.p000158);
						break;
					}
				}
			}

			// Token: 0x170006B2 RID: 1714
			// (get) Token: 0x06001B28 RID: 6952 RVA: 0x00083F0C File Offset: 0x0008210C
			internal int p0000a6
			{
				get
				{
					return this.f0001ce;
				}
			}

			// Token: 0x170006B3 RID: 1715
			// (get) Token: 0x06001B29 RID: 6953 RVA: 0x00083F14 File Offset: 0x00082114
			internal DateTime p00017b
			{
				get
				{
					return this.f000aca;
				}
			}

			// Token: 0x170006B4 RID: 1716
			// (get) Token: 0x06001B2A RID: 6954 RVA: 0x00083F1C File Offset: 0x0008211C
			internal string p0000a1
			{
				get
				{
					return this.f00055e;
				}
			}

			// Token: 0x170006B5 RID: 1717
			// (get) Token: 0x06001B2B RID: 6955 RVA: 0x00083F24 File Offset: 0x00082124
			internal string p0000a8
			{
				get
				{
					return this.f0005be;
				}
			}

			// Token: 0x170006B6 RID: 1718
			// (get) Token: 0x06001B2C RID: 6956 RVA: 0x00083F2C File Offset: 0x0008212C
			internal string p0000a9
			{
				get
				{
					return this.f0005bf;
				}
			}

			// Token: 0x170006B7 RID: 1719
			// (get) Token: 0x06001B2D RID: 6957 RVA: 0x00083F34 File Offset: 0x00082134
			internal string p0000aa
			{
				get
				{
					return this.f0005c0;
				}
			}

			// Token: 0x170006B8 RID: 1720
			// (get) Token: 0x06001B2E RID: 6958 RVA: 0x00083F3C File Offset: 0x0008213C
			internal string p00000a
			{
				get
				{
					return this.f000041;
				}
			}

			// Token: 0x170006B9 RID: 1721
			// (get) Token: 0x06001B2F RID: 6959 RVA: 0x00083F44 File Offset: 0x00082144
			internal int p0000ab
			{
				get
				{
					return this.f0005c1;
				}
			}

			// Token: 0x170006BA RID: 1722
			// (get) Token: 0x06001B30 RID: 6960 RVA: 0x00083F4C File Offset: 0x0008214C
			internal int p0000ac
			{
				get
				{
					return this.f0005c2;
				}
			}

			// Token: 0x170006BB RID: 1723
			// (get) Token: 0x06001B31 RID: 6961 RVA: 0x00083F54 File Offset: 0x00082154
			internal bool p0000ad
			{
				get
				{
					return this.f0001ce >= 0;
				}
			}

			// Token: 0x170006BC RID: 1724
			// (get) Token: 0x06001B32 RID: 6962 RVA: 0x00083F64 File Offset: 0x00082164
			internal bool p00017c
			{
				get
				{
					return this.f000041 == "Word.Comment" && this.f0001ce >= 0;
				}
			}

			// Token: 0x04001869 RID: 6249
			private int f0001ce = -1;

			// Token: 0x0400186A RID: 6250
			private DateTime f000aca;

			// Token: 0x0400186B RID: 6251
			private string f00055e = "";

			// Token: 0x0400186C RID: 6252
			private string f0005be = "";

			// Token: 0x0400186D RID: 6253
			private string f0005bf = "";

			// Token: 0x0400186E RID: 6254
			private string f0005c0 = "";

			// Token: 0x0400186F RID: 6255
			private string f000041 = "";

			// Token: 0x04001870 RID: 6256
			private int f0005c1 = -1;

			// Token: 0x04001871 RID: 6257
			private int f0005c2 = -1;
		}
	}
}
