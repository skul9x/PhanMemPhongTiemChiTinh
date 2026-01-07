using System;
using System.Collections;
using System.Drawing;
using System.Xml;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS037;
using Aspose.Words.NS042;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B6 RID: 694
	internal class c0002c1
	{
		// Token: 0x06001846 RID: 6214 RVA: 0x0006EAC4 File Offset: 0x0006CCC4
		private c0002c1()
		{
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x0006EACC File Offset: 0x0006CCCC
		internal static void m000006(ShapeBase p0, c000367 p1, i0001a4 p2)
		{
			c0002c1.m000006(p0, false, p1, p2);
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x0006EAD8 File Offset: 0x0006CCD8
		internal static void m000006(ShapeBase p0, bool p1, c000367 p2, i0001a4 p3)
		{
			string text = "v:shape";
			string text2 = null;
			bool flag = false;
			ShapeType shapeType = p0.ShapeType;
			switch (shapeType)
			{
			case ShapeType.OleObject:
				text2 = string.Format("#_x0000_t{0}", 75);
				flag = true;
				break;
			case ShapeType.Group:
				text = "v:group";
				break;
			case ShapeType.NonPrimitive:
				text = "v:shape";
				break;
			case ShapeType.Rectangle:
				text = "v:rect";
				break;
			case ShapeType.RoundRectangle:
				text = "v:roundrect";
				break;
			case ShapeType.Ellipse:
				text = "v:oval";
				break;
			default:
				if (shapeType != ShapeType.Line)
				{
					text2 = string.Format("#_x0000_t{0}", (int)p0.ShapeType);
					flag = true;
				}
				else
				{
					text = "v:line";
				}
				break;
			}
			if (p1)
			{
				text = "v:background";
			}
			c00007b c00007b = new c00007b(p0, p2, p3);
			c0002c6 c0002c = new c0002c6(p2, p3);
			c000080 c = new c000080(p0, p2, p3);
			c0002b9 c0002b = new c0002b9(p2);
			c0002c4 c0002c2 = new c0002c4(p2);
			c0002c5 c0002c3 = new c0002c5(p0, p2);
			c00007e c00007e = new c00007e(p2);
			c0002a9 c0002a = new c0002a9(p2);
			c0002aa c0002aa = new c0002aa(p3, p2);
			c0002ab c0002ab = new c0002ab(p2);
			string text3 = null;
			string text4 = null;
			Hashtable hashtable = new Hashtable();
			c0001be p00027b = p0.p00027b;
			int i = 0;
			while (i < p00027b.p000006)
			{
				int num = p00027b.m00006c(i);
				object obj = p00027b.m00006b(i);
				int num2 = num & -64;
				if (num2 <= 384)
				{
					if (num2 <= 192)
					{
						if (num2 != 64)
						{
							if (num2 != 192)
							{
								goto IL_291;
							}
							c00007e.m000131(num, obj);
						}
						else
						{
							c0002a.m000131(num, obj);
						}
					}
					else if (num2 != 256)
					{
						if (num2 != 320)
						{
							if (num2 != 384)
							{
								goto IL_291;
							}
							c00007b.m000131(num, obj);
						}
						else
						{
							c0002c3.m000131(num, obj);
						}
					}
					else
					{
						c.m000131(num, obj);
					}
				}
				else
				{
					if (num2 <= 640)
					{
						if (num2 != 448)
						{
							if (num2 == 512)
							{
								c0002b.m000131(num, obj);
								goto IL_72E;
							}
							if (num2 != 640)
							{
								goto IL_291;
							}
						}
						else
						{
							if (num == 507)
							{
								c0002c3.m000131(num, obj);
								goto IL_72E;
							}
							c0002c.m000131(num, obj);
							goto IL_72E;
						}
					}
					else if (num2 != 704)
					{
						if (num2 == 832)
						{
							c0002ab.m000131(num, obj);
							goto IL_72E;
						}
						if (num2 != 1280)
						{
							goto IL_291;
						}
						c0002aa.m000131(num, obj);
						goto IL_72E;
					}
					c0002c2.m000131(num, obj);
				}
				IL_72E:
				i++;
				continue;
				IL_291:
				int num3 = num;
				if (num3 == 828)
				{
					c0002a.m000131(num, obj);
					goto IL_72E;
				}
				switch (num3)
				{
				case 4102:
				case 4103:
				case 4104:
					c.m000131(num, obj);
					goto IL_72E;
				default:
					switch (num3)
					{
					case 4110:
						c0002c.m000131(num, obj);
						goto IL_72E;
					case 4111:
						c00007b.m000131(num, obj);
						goto IL_72E;
					default:
					{
						int num4 = num;
						if (num4 > 778)
						{
							if (num4 <= 4096)
							{
								switch (num4)
								{
								case 898:
									break;
								case 899:
								case 904:
								case 905:
								case 906:
								case 907:
								case 908:
								case 909:
								case 910:
								case 915:
									goto IL_71E;
								case 900:
									hashtable[num] = c00026e.m00080d((int)obj);
									goto IL_72E;
								case 901:
									hashtable[num] = c00026e.m00080d((int)obj);
									goto IL_72E;
								case 902:
									hashtable[num] = c00026e.m00080d((int)obj);
									goto IL_72E;
								case 903:
									hashtable[num] = c00026e.m00080d((int)obj);
									goto IL_72E;
								case 911:
									hashtable[num] = c0001b3.m000318((HorizontalAlignment)obj);
									if ((string)hashtable[num] == "absolute")
									{
										hashtable[num] = null;
										goto IL_72E;
									}
									goto IL_72E;
								case 912:
									hashtable[num] = c0001b3.m00031a((RelativeHorizontalPosition)obj);
									if ((string)hashtable[num] == "text")
									{
										hashtable[num] = null;
										goto IL_72E;
									}
									goto IL_72E;
								case 913:
									hashtable[num] = c0001b3.m000316((VerticalAlignment)obj);
									if ((string)hashtable[num] == "absolute")
									{
										hashtable[num] = null;
										goto IL_72E;
									}
									goto IL_72E;
								case 914:
									hashtable[num] = c0001b3.m00031c((RelativeVerticalPosition)obj);
									if ((string)hashtable[num] == "text")
									{
										hashtable[num] = null;
										goto IL_72E;
									}
									goto IL_72E;
								case 916:
								{
									string text5 = c000185.m0004fe((enum000233)obj);
									if (text5 != "left")
									{
										hashtable[num] = text5;
										goto IL_72E;
									}
									goto IL_72E;
								}
								default:
									if (num4 != 4096)
									{
										goto IL_71E;
									}
									hashtable[num] = c000185.m000532((FlipOrientation)obj);
									goto IL_72E;
								}
							}
							else if (num4 != 4104)
							{
								switch (num4)
								{
								case 4125:
								case 4126:
								case 4127:
								case 4128:
									hashtable[num] = (int)obj;
									goto IL_72E;
								default:
									goto IL_71E;
								}
							}
							hashtable[num] = obj;
							goto IL_72E;
						}
						switch (num4)
						{
						case 133:
							hashtable[num] = c000185.m000526((TextBoxWrapMode)obj);
							goto IL_72E;
						case 134:
							break;
						case 135:
							hashtable[num] = c000185.m000524((enum0001a2)obj);
							goto IL_72E;
						default:
							if (num4 != 190)
							{
								switch (num4)
								{
								case 771:
									hashtable[num] = c000185.m00052a((enum0001a3)obj);
									goto IL_72E;
								case 772:
								case 773:
								case 774:
									hashtable[num] = c000185.m0004fa((enum0001a6)obj);
									goto IL_72E;
								case 777:
									text3 = c000239.m00076b((int)obj);
									goto IL_72E;
								case 778:
									text4 = c000239.m00076b((int)obj);
									goto IL_72E;
								}
							}
							else
							{
								if ((bool)obj)
								{
									hashtable[num] = "t";
									goto IL_72E;
								}
								goto IL_72E;
							}
							break;
						}
						IL_71E:
						hashtable[num] = obj;
						goto IL_72E;
					}
					}
					break;
				}
			}
			if (hashtable[952] != null && (bool)hashtable[952])
			{
				string p4;
				if (hashtable[922] != null)
				{
					p4 = (hashtable[922] as string);
				}
				else
				{
					p4 = c000185.m0004f6(hashtable[920]);
				}
				p2.m000708("w:scriptAnchor");
				p2.m00070d("w:language", p4);
				p2.m00070d("w:args", hashtable[919] as string);
				p2.m00070d("w:scriptText", hashtable[910] as string);
				return;
			}
			if (flag && !p3.p00012a.Contains(text2))
			{
				p3.p00012a.Add(text2);
				string text6 = c0001c5.m00067f(p0.ShapeType);
				if (c0001c3.m00064e(text6))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(text6, XmlNodeType.Element, null);
					xmlTextReader.Namespaces = false;
					p2.p000185.WriteNode(xmlTextReader, false);
				}
			}
			if (c.p00003d != null)
			{
				c.p00003e = p3.m0005ae(c.p00003d);
				if (c.p000040 != null && c.p000040 != c.p00003e)
				{
					c.p000040 = p3.m0005af(c.p000040);
				}
			}
			else if (c.p000040 != null)
			{
				c.p00003e = p3.m0005af(c.p000040);
			}
			if (c00007b.p00003d != null)
			{
				c00007b.p00003e = p3.m0005ae(c00007b.p00003d);
			}
			if (c0002c.p00003d != null)
			{
				c0002c.p00003e = p3.m0005ae(c0002c.p00003d);
			}
			p2.m000708(text);
			if (p0.ShapeType == ShapeType.CustomShape)
			{
				string text7 = (string)hashtable[896];
				if (c0001c3.m00064e(text7))
				{
					p2.m000a39("id", text7);
					p2.m000a39("o:spid", c0002a1.m000889(p0));
				}
				else
				{
					p2.m000a39("id", c0002a1.m000889(p0));
				}
				if (c0002c.p0001ec == null)
				{
					c0002c.p0001ec = "miter";
				}
				if (hashtable[4127] == null)
				{
					hashtable[4127] = p0.p00062b;
				}
				if (hashtable[4128] == null)
				{
					hashtable[4128] = p0.p00062c;
				}
			}
			else if (c0001c3.m00064e((string)hashtable[896]))
			{
				p2.m000a39("id", hashtable[896]);
				p2.m000a39("o:spid", c0002a1.m000889(p0));
				p2.m000a39("type", text2);
			}
			else
			{
				p2.m000a39("id", c0002a1.m000889(p0));
				p2.m000a39("type", text2);
				p2.m000a39("editas", c0002aa.p0001e7);
			}
			if (!p0.IsInline || !p0.IsImage)
			{
				p2.m000a39("href", hashtable[898]);
				p2.m000a39("target", hashtable[4120]);
				p2.m000a39("title", hashtable[909]);
				p2.m000a39("alt", hashtable[897]);
			}
			if (!p1)
			{
				c0002a7 c0002a2 = new c0002a7();
				if (!p0.IsInline)
				{
					c0002a2.m0008a2("position", "absolute");
				}
				string str = "";
				if (p0.IsTopLevel)
				{
					str = "margin-";
				}
				double p5 = p0.Left;
				double p6 = p0.Top;
				double p7 = p0.Width;
				double p8 = p0.Height;
				int num5 = 0;
				object obj2 = hashtable[4];
				if (obj2 != null)
				{
					num5 = (int)obj2;
					double num6 = c00026e.m000811(num5);
					if (Math.Round(num6 / 90.0) % 2.0 != 0.0 && p0.Width != p0.Height)
					{
						p5 = p0.Left + (double)((int)((p0.Width - p0.Height) / 2.0));
						p6 = p0.Top + (double)((int)((p0.Height - p0.Width) / 2.0));
						p7 = p0.Height;
						p8 = p0.Width;
					}
				}
				if (p0.ShapeType != ShapeType.Line)
				{
					if (!p0.IsInline)
					{
						if (p0.IsTopLevel || p0.Left != 0.0)
						{
							c0002a2.m0008a2(str + "left", c0002a1.m000890(p5, p0.IsTopLevel));
						}
						if (p0.IsTopLevel || p0.Top != 0.0)
						{
							c0002a2.m0008a2(str + "top", c0002a1.m000890(p6, p0.IsTopLevel));
						}
					}
					c0002a2.m0008a2("width", c0002a1.m000890(p7, p0.IsTopLevel));
					c0002a2.m0008a2("height", c0002a1.m000890(p8, p0.IsTopLevel));
				}
				if (num5 != 0)
				{
					c0002a2.m0008a2("rotation", c0002a1.m00088d(num5));
				}
				if (c0001c3.m00064e((string)hashtable[4096]))
				{
					c0002a2.m0008a2("flip", (string)hashtable[4096]);
				}
				if (p0.IsTopLevel && !p0.IsInline)
				{
					c0002a2.m000718("z-index", (double)p0.p000627);
				}
				if (hashtable[958] != null)
				{
					c0002a2.m0008a2("visibility", ((bool)hashtable[958]) ? "hidden" : "visible");
				}
				if (hashtable[953] != null)
				{
					c0002a2.m0008a2("mso-wrap-edited", ((bool)hashtable[953]) ? "" : "f");
				}
				c0002a2.m0008a2("mso-wrap-distance-left", c0002a1.m000890(hashtable[900], p0.IsTopLevel));
				c0002a2.m0008a2("mso-wrap-distance-top", c0002a1.m000890(hashtable[901], p0.IsTopLevel));
				c0002a2.m0008a2("mso-wrap-distance-right", c0002a1.m000890(hashtable[902], p0.IsTopLevel));
				c0002a2.m0008a2("mso-wrap-distance-bottom", c0002a1.m000890(hashtable[903], p0.IsTopLevel));
				c0002a2.m0008a2("mso-position-horizontal", (string)hashtable[911]);
				c0002a2.m0008a2("mso-position-horizontal-relative", (string)hashtable[912]);
				c0002a2.m0008a2("mso-position-vertical", (string)hashtable[913]);
				c0002a2.m0008a2("mso-position-vertical-relative", (string)hashtable[914]);
				c0002a2.m0008a2("mso-wrap-style", (string)hashtable[133]);
				c0002a2.m0008a2("v-text-anchor", (string)hashtable[135]);
				p2.m000a3a("style", c0002a1.m000888(c0002a2));
			}
			p2.m000a3a("w:themeColor", hashtable[4147]);
			p2.m000a3a("w:themeShade", hashtable[4148]);
			p2.m000a3a("w:themeTint", hashtable[4149]);
			p2.m000a3a("o:bwmode", hashtable[772]);
			p2.m000a3a("o:bwpure", hashtable[773]);
			p2.m000a3a("o:bwnormal", hashtable[774]);
			p2.m000a39("o:oleicon", hashtable[826]);
			if (p0.IsInline && p0.p0001bb)
			{
				p2.m000710("o:ole", "");
			}
			if (p0.IsInline)
			{
				p2.m000a3a("o:bordertopcolor", c0002a1.m000893(hashtable[4106]));
				p2.m000a3a("o:borderleftcolor", c0002a1.m000893(hashtable[4107]));
				p2.m000a3a("o:borderbottomcolor", c0002a1.m000893(hashtable[4108]));
				p2.m000a3a("o:borderrightcolor", c0002a1.m000893(hashtable[4109]));
			}
			ShapeType shapeType2 = p0.ShapeType;
			if (shapeType2 != ShapeType.RoundRectangle)
			{
				if (shapeType2 == ShapeType.Line)
				{
					p2.m000a39("from", c0002a1.m00088f(p0.Left, p0.Top, p0.IsTopLevel));
					p2.m000a39("to", c0002a1.m00088f(p0.Left + p0.Width, p0.Top + p0.Height, p0.IsTopLevel));
				}
			}
			else
			{
				p2.m000a39("arcsize", c0002a1.m00088b(c0002c1.m0008cb(p0)));
			}
			c0002c1.m0008c8(p2, hashtable, 4125, 4126, "coordorigin");
			c0002c1.m0008c8(p2, hashtable, 4127, 4128, "coordsize");
			p2.m000a39("o:allowincell", hashtable[944], true);
			p2.m000a39("o:allowoverlap", hashtable[950], true);
			if (p0.ShapeType == ShapeType.CustomShape)
			{
				p2.m000a39("o:spt", "100");
			}
			if (text3 != null)
			{
				p2.m000a3a("o:dgmlayout", text3);
			}
			if (text4 != null)
			{
				p2.m000a3a("o:dgmnodekind", text4);
			}
			p2.m000a39("o:connectortype", hashtable[771]);
			c0002c3.m0008e2();
			c0002c3.m0008e3();
			p2.m000a39("o:preferrelative", hashtable[827]);
			p2.m000a39("o:button", hashtable[956]);
			p2.m000a39("o:hrpct", hashtable[915]);
			p2.m000a39("o:hralign", hashtable[916]);
			p2.m000a39("o:hrstd", hashtable[946]);
			p2.m000a39("o:hrnoshade", hashtable[947]);
			p2.m000a39("o:hr", hashtable[948]);
			p2.m000a39("o:bullet", hashtable[945]);
			c00007b.m000132();
			c0002c.m000132();
			c00007b.m000006();
			c0002c.m000006();
			c.m000006();
			c0002b.m000006();
			c0002c2.m000006();
			if (text == "v:shape")
			{
				c0002c3.m0008e5();
				c0002c3.m0008e6();
				c00007e.m000006();
				c0002c3.m0008eb();
			}
			if (!p1)
			{
				c0002a.m000006();
			}
			c0002aa.m0008ac();
			c0002ab.m000006();
			c0002c1.m0008ca("w10:bordertop", hashtable[4106], p2);
			c0002c1.m0008ca("w10:borderleft", hashtable[4107], p2);
			c0002c1.m0008ca("w10:borderbottom", hashtable[4108], p2);
			c0002c1.m0008ca("w10:borderright", hashtable[4109], p2);
			if (!p0.IsGroup && p0.HasChildNodes)
			{
				p2.m000708("v:textbox");
				c0002a7 c0002a3 = new c0002a7();
				if (hashtable.Contains(136))
				{
					LayoutFlow layoutFlow = (LayoutFlow)hashtable[136];
					if (layoutFlow == LayoutFlow.BottomToTop)
					{
						c0002a3.m0008a2("layout-flow", "vertical");
						c0002a3.m0008a2("mso-layout-flow-alt", "bottom-to-top");
					}
					else
					{
						c0002a3.m0008a2("layout-flow", c000185.m000522(layoutFlow));
					}
				}
				c0002a3.m0008a2("mso-fit-shape-to-text", (string)hashtable[190]);
				p2.m000a39("style", c0002a1.m000888(c0002a3));
				p2.m000a39("inset", c0002a1.m00088a(hashtable));
				p2.m000708("w:txbxContent");
			}
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x0006FF8C File Offset: 0x0006E18C
		private static void m0008c8(c000367 p0, Hashtable p1, int p2, int p3, string p4)
		{
			object obj = p1[p2];
			object obj2 = p1[p3];
			if (obj != null && obj2 != null)
			{
				p0.m000a39(p4, c0002a1.m00088f(new Point((int)obj, (int)obj2)));
			}
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0006FFD8 File Offset: 0x0006E1D8
		internal static void m0008c9(ShapeBase p0, c000367 p1)
		{
			c0001be p00027b = p0.p00027b;
			string text = p00027b.m000066(4097) ? c000185.m000534(p0.WrapType) : "";
			if (p0.p00027b.m000066(4097))
			{
				string text2 = c0001b3.m00031a(p0.RelativeHorizontalPosition);
				if (text2 == "text")
				{
					text2 = "";
				}
				string text3 = c0001b3.m00031c(p0.RelativeVerticalPosition);
				if (text3 == "text")
				{
					text3 = "";
				}
				string p2 = p00027b.m000066(4098) ? c000185.m000528(p0.WrapSide) : "";
				if (p0.IsInline)
				{
					if (text2 == "char" && text3 == "line")
					{
						p1.m000708("w10:wrap");
						p1.m000a39("type", text);
						p1.m000709();
					}
				}
				else if (c0001c3.m00064e(text))
				{
					p1.m000708("w10:wrap");
					p1.m000a39("type", text);
					p1.m000a39("side", p2);
					p1.m000709();
				}
				else if (c0001c3.m00064e(text2) || c0001c3.m00064e(text3))
				{
					p1.m000708("w10:wrap");
					p1.m000a39("side", p2);
					p1.m000a39("anchorx", text2);
					p1.m000a39("anchory", text3);
					p1.m000709();
				}
			}
			if (p0.AnchorLocked)
			{
				p1.m00070c("w10:anchorlock");
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00070158 File Offset: 0x0006E358
		private static void m0008ca(string p0, object p1, c000367 p2)
		{
			if (p1 is Border)
			{
				Border border = (Border)p1;
				if (border.LineStyle != LineStyle.None)
				{
					p2.m000708(p0);
					p2.m000a3a("type", c000185.m000504(border.LineStyle));
					p2.m000a3a("width", c000239.m00076e(border.LineWidth * 8.0));
					p2.m000a3a("shadow", c0002a1.m00088c(border.Shadow, false));
					p2.m000709();
				}
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x000701DC File Offset: 0x0006E3DC
		private static int m0008cb(ShapeBase p0)
		{
			object obj = p0.m000555(327);
			if (obj != null)
			{
				int num = (int)obj;
				double p = (double)num / (double)p0.p00062b;
				return c00026e.m000812(p);
			}
			return 10923;
		}
	}
}
