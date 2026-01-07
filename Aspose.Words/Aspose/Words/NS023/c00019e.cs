using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS037;
using Aspose.Words.NS041;
using Aspose.Words.NS054;

namespace Aspose.Words.NS023
{
	// Token: 0x020002AD RID: 685
	internal class c00019e
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x00068A74 File Offset: 0x00066C74
		private c00019e()
		{
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00068A7C File Offset: 0x00066C7C
		internal static void m00056a(i000178 p0)
		{
			Shape shape = p0.p00001f.m001377();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "color"))
					{
						if (!(p0001e == "themeColor"))
						{
							if (!(p0001e == "themeShade"))
							{
								if (p0001e == "themeTint")
								{
									shape.m000558(4149, p0000a.p000158);
								}
							}
							else
							{
								shape.m000558(4148, p0000a.p000158);
							}
						}
						else
						{
							shape.m000558(4147, p0000a.p000158);
						}
					}
					else
					{
						Color color = c000183.m0004eb(p0000a.p000158);
						if (color.ToArgb() != Color.White.ToArgb())
						{
							shape.m000558(385, color);
						}
					}
				}
			}
			while (p0000a.m000238("background"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "background")
				{
					c00019e.m00025c(p0, shape);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00068B94 File Offset: 0x00066D94
		internal static void m00056b(i000178 p0)
		{
			Shape p = p0.p00001f.m001377();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("bgPict"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "binData"))
					{
						if (p0001e == "background")
						{
							if (p0000a.p0001e2 == "w")
							{
								c00019e.m00056c(p0, p);
							}
							else if (p0000a.p0001e2 == "v")
							{
								c00019e.m00025c(p0, p);
							}
						}
					}
					else
					{
						p0.m0004ab();
					}
				}
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00068C28 File Offset: 0x00066E28
		private static void m00056c(i000178 p0, ShapeBase p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p2 = p0000a.p000158;
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "bgcolor"))
					{
						if (p0001e == "background")
						{
							p1.m000558(4111, p0.m0004a5(p2));
						}
					}
					else if (p2 != "white")
					{
						p1.m000558(385, c000183.m0004eb(p2));
					}
				}
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00068CB0 File Offset: 0x00066EB0
		internal static c0001be m00056d(i000178 p0)
		{
			Shape shape = new Shape(p0.p00001f);
			c00019e.m00025c(p0, shape);
			return shape.p00027b;
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00068CD8 File Offset: 0x00066ED8
		internal static ShapeBase m00001a(i000178 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			ShapeBase result = null;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				ShapeBase shapeBase = c00019e.m00056e(p0);
				if (shapeBase != null)
				{
					result = shapeBase;
				}
			}
			return result;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00068D14 File Offset: 0x00066F14
		private static ShapeBase m00056e(i000178 p0)
		{
			ShapeBase shapeBase = null;
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			switch (p0001e = p0000a.p0001e3)
			{
			case "shapetype":
				p0000a.m00087d();
				return shapeBase;
			case "binData":
				p0.m0004ab();
				return shapeBase;
			case "group":
				shapeBase = new GroupShape(p0.p00001f);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "shape":
			case "polyline":
				shapeBase = new Shape(p0.p00001f);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "rect":
				shapeBase = new Shape(p0.p00001f, ShapeType.Rectangle);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "roundrect":
				shapeBase = new Shape(p0.p00001f, ShapeType.RoundRectangle);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "line":
				shapeBase = new Shape(p0.p00001f, ShapeType.Line);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "oval":
				shapeBase = new Shape(p0.p00001f, ShapeType.Ellipse);
				c00019e.m00025c(p0, shapeBase);
				return shapeBase;
			case "scriptAnchor":
				return c00019e.m00056f(p0);
			case "arc":
			case "image":
			case "curve":
				p0000a.m00087d();
				return shapeBase;
			case "ocx":
				return c00019e.m000570(p0);
			case "OLEObject":
				c00019e.m000571(p0);
				return shapeBase;
			}
			p0000a.m00087d();
			return shapeBase;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00068F34 File Offset: 0x00067134
		private static Shape m00056f(i000178 p0)
		{
			Shape shape = new Shape(p0.p00001f);
			shape.m001378(ShapeType.Image);
			shape.m000558(959, false);
			shape.m000558(508, false);
			shape.m000558(4097, WrapType.Inline);
			shape.m000558(127, true);
			shape.m000558(4096, FlipOrientation.None);
			shape.m000558(4103, "Normal");
			shape.m000558(958, true);
			shape.m000558(951, false);
			shape.m000558(952, true);
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("scriptAnchor"))
			{
				string text = p0000a.m000545();
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "language"))
					{
						if (!(p0001e == "args"))
						{
							if (p0001e == "scriptText")
							{
								shape.m000558(910, text);
							}
						}
						else
						{
							shape.m000558(919, text);
						}
					}
					else
					{
						shape.m000558(922, text);
						enum000188 @enum = c000185.m0004f5(text);
						if (@enum != enum000188.f0000e3)
						{
							shape.m000558(920, @enum);
						}
					}
				}
			}
			return shape;
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0006908C File Offset: 0x0006728C
		private static Shape m000570(i000178 p0)
		{
			string text = "";
			string text2 = "";
			string p = "";
			string p2 = "";
			string p3 = "";
			string text3 = "";
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p4 = p0000a.p000158;
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "data":
					text = p4;
					break;
				case "name":
					text2 = p4;
					break;
				case "classid":
					text3 = p4;
					break;
				case "shapeid":
					p = p4;
					break;
				case "w":
					p2 = p4;
					break;
				case "h":
					p3 = p4;
					break;
				}
			}
			Shape shape = (Shape)p0.m0004aa(p);
			if (shape == null)
			{
				shape = new Shape(p0.p00001f);
				shape.m001378(ShapeType.OleControl);
				shape.WrapType = WrapType.Inline;
			}
			if (c0001c3.m00064e(p2))
			{
				shape.m001379(ConvertUtil.PixelToPoint(c000239.m00076f(p2)));
			}
			if (c0001c3.m00064e(p3))
			{
				shape.m00137b(ConvertUtil.PixelToPoint(c000239.m00076f(p3)));
			}
			c0001f5 c0001f = null;
			if (text.StartsWith("DATA:application/x-oleobject;BASE64,"))
			{
				text = text.Substring("DATA:application/x-oleobject;BASE64,".Length);
				byte[] buffer = Convert.FromBase64String(text);
				if (text3.StartsWith("CLSID:"))
				{
					text3 = text3.Substring("CLSID:".Length);
				}
				Guid clsid = c0001c3.m00064e(text3) ? new Guid(text3) : Guid.Empty;
				c0001f = new c0001f5(new c0001b9(clsid));
				c0001f.p00016e.m000063("\u0003OCXDATA", new MemoryStream(buffer));
			}
			else
			{
				byte[] array = p0.m0004a5(text);
				if (array != null)
				{
					c0001f = new c0001f5(new MemoryStream(array));
				}
			}
			if (c0001f != null)
			{
				c0001f.p00016e.m000063("\u0003ObjInfo", new MemoryStream(new byte[]
				{
					0,
					18,
					3,
					0,
					4,
					0
				}));
				MemoryStream memoryStream = new MemoryStream();
				foreach (char c in text2)
				{
					memoryStream.WriteByte((byte)c);
					memoryStream.WriteByte(0);
				}
				Stream stream = memoryStream;
				byte[] buffer2 = new byte[4];
				stream.Write(buffer2, 0, 4);
				c0001f.p00016e.m000063("\u0003OCXNAME", memoryStream);
				shape.OleFormat.p0002e7 = new c0001f0(shape.p0000a6, c0001f.p00016e);
			}
			return shape;
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x000693A8 File Offset: 0x000675A8
		private static void m000571(i000178 p0)
		{
			bool flag = false;
			string text = null;
			string p = null;
			string text2 = null;
			string text3 = null;
			bool autoUpdate = false;
			bool oleIcon = false;
			string text4 = null;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "Type":
					flag = (p0000a.p000158 == "Link");
					break;
				case "ProgID":
					text = p0000a.p000158;
					break;
				case "ShapeID":
					p = p0000a.p000158;
					break;
				case "DrawAspect":
					oleIcon = (p0000a.p000158 == "Icon");
					break;
				case "ObjectID":
					text2 = p0000a.p000158;
					break;
				case "Moniker":
					text3 = p0000a.p000158;
					break;
				case "UpdateMode":
					autoUpdate = (p0000a.p000158 == "Always");
					break;
				case "id":
					text4 = p0000a.p000158;
					break;
				}
			}
			Shape shape = (Shape)p0.m0004aa(p);
			if (shape == null)
			{
				return;
			}
			shape.m001378(ShapeType.OleObject);
			OleFormat oleFormat = shape.OleFormat;
			oleFormat.AutoUpdate = autoUpdate;
			oleFormat.OleIcon = oleIcon;
			if (text != null)
			{
				oleFormat.ProgId = text;
			}
			if (flag)
			{
				if (c0001c3.m00064e(text4))
				{
					text3 = p0.m0004a6(text4);
				}
				string[] array = text3.Split(new char[]
				{
					'!'
				}, 2);
				oleFormat.SourceFullName = array[0];
				if (array.Length > 1)
				{
					oleFormat.SourceItem = array[1];
				}
			}
			else
			{
				string p2 = c0001c3.m00064e(text4) ? text4 : text2;
				c0001b9 c0001b = p0.m0004a4(p2);
				int id;
				if (c0001b != null && c00019e.m0005a5(text2, out id))
				{
					oleFormat.p0002e7 = new c0001f0(id, c0001b);
				}
			}
			while (p0000a.m000238("OLEObject"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "LinkType")
					{
						oleFormat.p0002e9 = c000185.m0004fb(p0000a.m000545());
						continue;
					}
					if (p0001e2 == "LockedField")
					{
						oleFormat.IsLocked = p0000a.m000c96(true);
						continue;
					}
					if (p0001e2 == "WordFieldCodes" || p0001e2 == "FieldCodes")
					{
						string text5 = p0000a.m000545();
						if (text5.Length <= 0)
						{
							oleFormat.p0002ea = 0;
							continue;
						}
						char c = text5[text5.Length - 1];
						if (c >= '0' && c <= '5')
						{
							oleFormat.p0002ea = (int)(c - '0');
							continue;
						}
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x000696C8 File Offset: 0x000678C8
		private static void m00025c(i000178 p0, ShapeBase p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			string p0001e = p0000a.p0001e3;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			while (p0000a.m000881())
			{
				string p2 = p0000a.p000158;
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "id":
					text = p2;
					break;
				case "spid":
					text2 = p2;
					break;
				case "spt":
					text3 = p2;
					break;
				case "type":
					text4 = p2;
					break;
				case "editas":
					p1.m000558(1280, c000185.m00052d(p2));
					break;
				case "alt":
					p1.m000558(897, p2);
					break;
				case "style":
					c00019e.m0003b6(p1, p2, p0);
					break;
				case "bordertopcolor":
					p1.m000558(4106, c00019e.m000591(p2));
					break;
				case "borderleftcolor":
					p1.m000558(4107, c00019e.m000591(p2));
					break;
				case "borderbottomcolor":
					p1.m000558(4108, c00019e.m000591(p2));
					break;
				case "borderrightcolor":
					p1.m000558(4109, c00019e.m000591(p2));
					break;
				case "allowincell":
					c00019e.m000590(p1, 944, p2);
					break;
				case "allowoverlap":
					c00019e.m000590(p1, 950, p2);
					break;
				case "coordorigin":
					if (c0001c3.m00064e(p2))
					{
						int[] array = c00019e.m000596(p2);
						int x = (array.Length > 0) ? array[0] : 0;
						int y = (array.Length > 1) ? array[1] : 0;
						p1.CoordOrigin = new Point(x, y);
					}
					break;
				case "coordsize":
				{
					Size p3 = new Size(1000, 1000);
					if (c0001c3.m00064e(p2))
					{
						int[] array2 = c00019e.m000596(p2);
						p3.Width = ((array2.Length > 0) ? array2[0] : 0);
						p3.Height = ((array2.Length > 1) ? array2[1] : 0);
					}
					p1.m001382(p3);
					break;
				}
				case "adj":
					c00019e.m000597(p1, p2);
					break;
				case "path":
					c00019e.m000598(p1, p2);
					break;
				case "points":
					c00019e.m000599(p1, p2);
					break;
				case "preferrelative":
					c00019e.m000590(p1, 827, p2);
					break;
				case "fill":
				case "filled":
					c00019e.m000590(p1, 443, p2);
					break;
				case "fillcolor":
					p1.m000558(385, c000183.m0004eb(p2));
					break;
				case "dgmlayout":
					p1.m000558(777, (enum00029a)c000239.m00076c(p2));
					break;
				case "dgmnodekind":
					p1.m000558(778, (enum00029b)c000239.m00076c(p2));
					break;
				case "connectortype":
					p1.m000558(771, c000185.m000529(p2));
					break;
				case "stroked":
					c00019e.m000590(p1, 508, p2);
					break;
				case "strokecolor":
					p1.m000558(448, c000183.m0004eb(p2));
					break;
				case "strokeweight":
					c00019e.m000592(p1, 459, p2);
					break;
				case "insetpen":
					c00019e.m000590(p1, 505, p2);
					break;
				case "href":
					p1.m000558(898, p2);
					break;
				case "target":
					p1.m000558(4120, p2);
					break;
				case "title":
					p1.m000558(909, p2);
					break;
				case "bullet":
					c00019e.m000590(p1, 945, p2);
					break;
				case "button":
					c00019e.m000590(p1, 956, p2);
					break;
				case "oleicon":
					c00019e.m000590(p1, 826, p2);
					break;
				case "bwmode":
					p1.m000558(772, c000185.m0004f9(p2));
					break;
				case "bwpure":
					p1.m000558(773, c000185.m0004f9(p2));
					break;
				case "bwnormal":
					p1.m000558(774, c000185.m0004f9(p2));
					break;
				case "hr":
					c00019e.m000590(p1, 948, p2);
					break;
				case "hrstd":
					c00019e.m000590(p1, 946, p2);
					break;
				case "hrnoshade":
					c00019e.m000590(p1, 947, p2);
					break;
				case "hrpct":
					c00019e.m000595(p1, 915, p2);
					break;
				case "hralign":
					p1.m000558(916, c000185.m0004fd(p2));
					break;
				case "from":
					if (p1.ShapeType == ShapeType.Line)
					{
						c000181[] array3 = c00019e.m0005a3(p2);
						if (array3[0].p000104)
						{
							p1.Left = array3[0].m0004e6();
						}
						if (array3[1].p000104)
						{
							p1.Top = array3[1].m0004e6();
						}
					}
					break;
				case "to":
					if (p1.ShapeType == ShapeType.Line)
					{
						c000181[] array4 = c00019e.m0005a3(p2);
						if (array4[0].p000104)
						{
							p1.m001379(array4[0].m0004e6() - p1.Left);
						}
						if (array4[1].p000104)
						{
							p1.m00137b(array4[1].m0004e6() - p1.Top);
						}
					}
					break;
				case "arcsize":
					c00019e.m0005a6(p1, p2);
					break;
				}
			}
			if (c0001c3.m00064e(text3))
			{
				c00019e.m000573(p1, text3);
			}
			else if (c0001c3.m00064e(text4))
			{
				c00019e.m000573(p1, text4);
			}
			if (c0001c3.m00064e(text2))
			{
				c00019e.m000572(p1, text2);
				if (c0001c3.m00064e(text))
				{
					p1.Name = text;
				}
			}
			else if (c0001c3.m00064e(text))
			{
				c00019e.m000572(p1, text);
			}
			if (Math.Round(p1.Rotation / 90.0) % 2.0 != 0.0 && p1.Width != p1.Height)
			{
				double left = p1.Left + (double)((int)((p1.Width - p1.Height) / 2.0));
				double top = p1.Top + (double)((int)((p1.Height - p1.Width) / 2.0));
				double height = p1.Height;
				double width = p1.Width;
				p1.Left = left;
				p1.Top = top;
				p1.m001379(height);
				p1.m00137b(width);
			}
			if (c0001c3.m00064e(text))
			{
				p0.m0004a9(text, p1);
			}
			while (p0000a.m000238(p0001e))
			{
				string p0001e3;
				switch (p0001e3 = p0000a.p0001e3)
				{
				case "binData":
					p0.m0004ab();
					continue;
				case "fill":
					c00019e.m000575(p1, p0);
					continue;
				case "stroke":
					c00019e.m000576(p1, p0);
					continue;
				case "imagedata":
					if (!p1.IsGroup)
					{
						c00019e.m000577((Shape)p1, p0);
						continue;
					}
					continue;
				case "shadow":
					c00019e.m000578(p1, p0000a);
					continue;
				case "extrusion":
					c00019e.m000579(p1, p0000a);
					continue;
				case "formulas":
					c00019e.m00057a(p1, p0000a);
					continue;
				case "path":
					c00019e.m00057d(p1, p0000a);
					continue;
				case "textpath":
					c00019e.m000581(p1, p0000a);
					continue;
				case "handles":
					c00019e.m000583(p1, p0000a);
					continue;
				case "lock":
					c00019e.m000587(p1, p0000a);
					continue;
				case "textbox":
					c00019e.m000588(p0, p1);
					continue;
				case "diagram":
					c00019e.m00058a(p1, p0000a);
					continue;
				case "callout":
					c00019e.m00058d(p1, p0000a);
					continue;
				case "wrap":
					c00019e.m0002dd(p1, p0000a);
					continue;
				case "anchorlock":
					p1.m000558(4099, true);
					continue;
				case "bordertop":
					c00019e.m00058f(p1, 4106, p0000a);
					continue;
				case "borderleft":
					c00019e.m00058f(p1, 4107, p0000a);
					continue;
				case "borderbottom":
					c00019e.m00058f(p1, 4108, p0000a);
					continue;
				case "borderright":
					c00019e.m00058f(p1, 4109, p0000a);
					continue;
				}
				if (p1.ShapeType == ShapeType.Group)
				{
					ShapeBase shapeBase = c00019e.m00056e(p0);
					if (shapeBase != null)
					{
						p1.m001367(shapeBase);
					}
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0006A2B0 File Offset: 0x000684B0
		private static void m000572(ShapeBase p0, string p1)
		{
			int p2;
			if (c00019e.m0005a5(p1, out p2))
			{
				p0.m0006c5(p2);
			}
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0006A2D0 File Offset: 0x000684D0
		private static void m000573(ShapeBase p0, string p1)
		{
			int p2;
			if (c00019e.m0005a5(p1, out p2))
			{
				p0.m001378((ShapeType)p2);
			}
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0006A2F0 File Offset: 0x000684F0
		private static void m0003b6(ShapeBase p0, string p1, i000178 p2)
		{
			c0001e9[] array = c00019e.m0005a4(p1);
			bool flag = true;
			for (int i = 0; i < array.Length; i++)
			{
				string p0000a = array[i].p0000a1;
				string p3 = array[i].p000158;
				if (p0000a == "position" && p3 == "absolute")
				{
					flag = false;
				}
				c00019e.m000574(p0, p0000a, p3, p2);
			}
			if (flag)
			{
				p0.m000558(4097, WrapType.Inline);
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0006A364 File Offset: 0x00068564
		private static void m000574(ShapeBase p0, string p1, string p2, i000178 p3)
		{
			switch (p1)
			{
			case "text-align":
				break;
			case "top":
			case "margin-top":
				p0.Top = c00019e.m0005a1(p2, 0.0);
				return;
			case "left":
			case "margin-left":
				p0.Left = c00019e.m0005a1(p2, 0.0);
				return;
			case "width":
				p0.m001379(c00019e.m0005a1(p2, 50.25));
				return;
			case "height":
				p0.m00137b(c00019e.m0005a1(p2, 50.25));
				return;
			case "rotation":
				p0.m000558(4, c00019e.m0005a2(p2));
				return;
			case "flip":
				p0.m000558(4096, c000185.m000531(p2));
				return;
			case "visibility":
				c00019e.m000590(p0, 958, "hidden", "visible", p2);
				return;
			case "z-index":
			{
				int num2 = c000239.m00076c(p2);
				if (num2 < 0)
				{
					p0.m000558(954, true);
				}
				p0.ZOrder = num2;
				p3.m0004a8(p0);
				return;
			}
			case "mso-wrap-edited":
				c00019e.m000590(p0, 953, p2);
				return;
			case "mso-wrap-distance-left":
				c00019e.m000592(p0, 900, p2);
				return;
			case "mso-wrap-distance-top":
				c00019e.m000592(p0, 901, p2);
				return;
			case "mso-wrap-distance-right":
				c00019e.m000592(p0, 902, p2);
				return;
			case "mso-wrap-distance-bottom":
				c00019e.m000592(p0, 903, p2);
				return;
			case "mso-position-horizontal":
				p0.m000558(911, c0001b3.m000317(p2));
				return;
			case "mso-position-horizontal-relative":
				p0.m000558(912, c0001b3.m000319(p2));
				return;
			case "mso-position-vertical":
				p0.m000558(913, c0001b3.m000315(p2));
				return;
			case "mso-position-vertical-relative":
				p0.m000558(914, c0001b3.m00031b(p2));
				return;
			case "mso-wrap-style":
				p0.m000558(133, c000185.m000525(p2));
				return;
			case "v-text-anchor":
				p0.m000558(135, c000185.m000523(p2));
				break;

				return;
			}
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0006A6AC File Offset: 0x000688AC
		private static void m000575(ShapeBase p0, i000178 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			bool flag = false;
			while (p0000a.m000881())
			{
				string p2 = p0000a.p000158;
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "id":
				case "src":
					p0.m000558(4111, p1.m0004a5(p2));
					break;
				case "title":
					p0.m000558(391, p2);
					break;
				case "opacity":
					c00019e.m000593(p0, 386, p2);
					break;
				case "color2":
					p0.m000558(387, c000183.m0004eb(p2));
					break;
				case "opacity2":
					c00019e.m000593(p0, 388, p2);
					break;
				case "aspect":
					p0.m000558(405, c000185.m00052c(p2));
					break;
				case "origin":
					c00019e.m0005a0(p0, 408, 409, p2);
					break;
				case "position":
					c00019e.m0005a0(p0, 410, 411, p2);
					break;
				case "recolor":
					c00019e.m000590(p0, 441, p2);
					break;
				case "rotate":
					c00019e.m000590(p0, 442, p2);
					break;
				case "angle":
					c00019e.m000593(p0, 395, p2);
					break;
				case "colors":
					p0.m000558(407, c00019e.m00058e(p2));
					break;
				case "focusposition":
					c00019e.m0005a0(p0, 397, 398, p2);
					break;
				case "method":
					if (p2 == "linear sigma")
					{
						p0.m000558(412, (enum0002a5)1073741835);
					}
					else
					{
						p0.m000558(412, enum0002a5.f0000e3);
					}
					break;
				case "focus":
					c00019e.m000594(p0, 396, p2);
					break;
				case "type":
					p0.m000558(384, c000185.m000530(p2));
					if (p2 == "gradientRadial")
					{
						flag = true;
					}
					break;
				case "detectmouseclick":
					c00019e.m000590(p0, 447, p2);
					break;
				}
			}
			if (flag)
			{
				while (p0000a.m000238("fill"))
				{
					if (p0000a.m00087e("type", "") == "gradientCenter")
					{
						p0.m000558(384, enum0001a9.f0008ed);
					}
				}
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0006AA50 File Offset: 0x00068C50
		private static void m000576(ShapeBase p0, i000178 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			while (p0000a.m000881())
			{
				string p2 = p0000a.p000158;
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "id":
				case "src":
					p0.m000558(4110, p1.m0004a5(p2));
					break;
				case "title":
					p0.m000558(454, p2);
					break;
				case "joinstyle":
					p0.m000558(470, c000185.m00050b(p2));
					break;
				case "dashstyle":
					p0.m000558(462, c000185.m000509(p2));
					break;
				case "linestyle":
					p0.m000558(461, c000185.m00050d(p2));
					break;
				case "endcap":
					p0.m000558(471, c000185.m00050f(p2));
					break;
				case "startarrow":
					p0.m000558(464, c000185.m000515(p2));
					break;
				case "startarrowwidth":
					p0.m000558(466, c000185.m000511(p2));
					break;
				case "startarrowlength":
					p0.m000558(467, c000185.m000513(p2));
					break;
				case "endarrow":
					p0.m000558(465, c000185.m000515(p2));
					break;
				case "endarrowwidth":
					p0.m000558(468, c000185.m000511(p2));
					break;
				case "endarrowlength":
					p0.m000558(469, c000185.m000513(p2));
					break;
				case "opacity":
					c00019e.m000593(p0, 449, p2);
					break;
				case "color2":
					p0.m000558(450, c000183.m0004eb(p2));
					break;
				case "filltype":
					p0.m000558(452, c000185.m000517(p2));
					break;
				}
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0006AD34 File Offset: 0x00068F34
		private static void m000577(Shape p0, i000178 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			while (p0000a.m000881())
			{
				string p2 = p0000a.p000158;
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "id":
				case "src":
					p0.m001380();
					if (p1.m0004a7(p2))
					{
						p0.m000558(4104, p1.m0004a6(p2));
					}
					else
					{
						p0.ImageData.m000bfb(p1.m0004a5(p2));
					}
					break;
				case "href":
					p0.m001380();
					p0.m000558(4104, p1.m0004a6(p2));
					break;
				case "title":
					p0.m000558(4103, p2);
					break;
				case "croptop":
					c00019e.m000593(p0, 256, p2);
					break;
				case "cropbottom":
					c00019e.m000593(p0, 257, p2);
					break;
				case "cropleft":
					c00019e.m000593(p0, 258, p2);
					break;
				case "cropright":
					c00019e.m000593(p0, 259, p2);
					break;
				case "chromakey":
					p0.m000558(263, c000183.m0004eb(p2));
					break;
				case "gain":
					c00019e.m000593(p0, 264, p2);
					break;
				case "blacklevel":
					c00019e.m000593(p0, 265, p2);
					break;
				case "gamma":
					c00019e.m000593(p0, 266, p2);
					break;
				case "grayscale":
					c00019e.m000590(p0, 317, p2);
					break;
				case "bilevel":
					c00019e.m000590(p0, 318, p2);
					break;
				case "embosscolor":
				{
					Color color = c000183.m0004eb(p2);
					int num2 = 268435456 + ((int)color.B << 16) + ((int)color.G << 8) + (int)color.R;
					p0.m000558(268, num2);
					break;
				}
				}
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0006AFEC File Offset: 0x000691EC
		private static void m000578(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "on":
					c00019e.m000590(p0, 574, p2);
					break;
				case "type":
					p0.m000558(512, c000185.m00051d(p2));
					break;
				case "color":
					p0.m000558(513, c000183.m0004eb(p2));
					break;
				case "color2":
					p0.m000558(514, c000183.m0004eb(p2));
					break;
				case "opacity":
					c00019e.m000593(p0, 516, p2);
					break;
				case "origin":
					c00019e.m0005a0(p0, 528, 529, p2);
					break;
				case "offset":
					c00019e.m00059f(p0, 517, 518, p2);
					break;
				case "offset2":
					c00019e.m00059f(p0, 519, 520, p2);
					break;
				case "matrix":
					c00019e.m00059a(p0, p2);
					break;
				case "obscured":
					c00019e.m000590(p0, 575, p2);
					break;
				}
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0006B1B4 File Offset: 0x000693B4
		private static void m000579(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "specularity":
					c00019e.m000593(p0, 640, p2);
					break;
				case "diffusity":
					c00019e.m000593(p0, 641, p2);
					break;
				case "shininess":
					p0.m000558(642, c000239.m00076c(p2));
					break;
				case "edge":
					c00019e.m000592(p0, 643, p2);
					break;
				case "foredepth":
					c00019e.m000592(p0, 644, p2);
					break;
				case "backdepth":
					c00019e.m000592(p0, 645, p2);
					break;
				case "plane":
					p0.m000558(646, c000185.m000519(p2));
					break;
				case "color":
					p0.m000558(647, c000183.m0004eb(p2));
					break;
				case "on":
					c00019e.m000590(p0, 700, p2);
					break;
				case "metal":
					c00019e.m000590(p0, 701, p2);
					break;
				case "lightface":
					c00019e.m000590(p0, 703, p2);
					break;
				case "rotationangle":
					c00019e.m0005a0(p0, 705, 704, p2);
					break;
				case "orientation":
					c00019e.m00059d(p0, 706, 707, 708, p2);
					break;
				case "orientationangle":
					c00019e.m000593(p0, 709, p2);
					break;
				case "rotationcenter":
					c00019e.m00059c(p0, p2);
					break;
				case "render":
					p0.m000558(713, c000185.m00051b(p2));
					break;
				case "facet":
					c00019e.m000593(p0, 714, p2);
					break;
				case "viewpoint":
					c00019e.m00059e(p0, 715, 716, 717, p2);
					break;
				case "viewpointorigin":
					c00019e.m0005a0(p0, 718, 719, p2);
					break;
				case "skewangle":
					c00019e.m000593(p0, 720, p2);
					break;
				case "skewamt":
					c00019e.m000594(p0, 721, p2);
					break;
				case "brightness":
					c00019e.m000593(p0, 722, p2);
					break;
				case "lightposition":
					c00019e.m00059d(p0, 723, 724, 725, p2);
					break;
				case "lightlevel":
					c00019e.m000593(p0, 726, p2);
					break;
				case "lightposition2":
					c00019e.m00059d(p0, 727, 728, 729, p2);
					break;
				case "lightlevel2":
					c00019e.m000593(p0, 730, p2);
					break;
				case "lockrotationcenter":
					c00019e.m000590(p0, 763, p2);
					break;
				case "autorotationcenter":
					c00019e.m000590(p0, 764, p2);
					break;
				case "type":
					if (p2 == "perspective")
					{
						p0.m000558(765, false);
					}
					break;
				case "lightharsh":
					c00019e.m000590(p0, 766, p2);
					break;
				case "lightharsh2":
					c00019e.m000590(p0, 767, p2);
					break;
				}
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0006B6A8 File Offset: 0x000698A8
		private static void m00057a(ShapeBase p0, c0004c6 p1)
		{
			ArrayList arrayList = new ArrayList();
			while (p1.m000238("formulas"))
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && p0001e == "f")
				{
					string p2 = p1.m00087e("eqn", "");
					if (c0001c3.m00064e(p2))
					{
						arrayList.Add(c00019e.m00057b(p2));
					}
				}
				else
				{
					p1.m00087d();
				}
			}
			c000193[] array = new c000193[arrayList.Count];
			arrayList.CopyTo(array);
			p0.m000558(342, array);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0006B734 File Offset: 0x00069934
		private static c000193 m00057b(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				' '
			});
			c000193 result = default(c000193);
			result.f000897 = c000185.m0004f7(array[0]);
			if (array.Length > 1)
			{
				string p = array[1];
				if (!c0001c3.m00064f(p))
				{
					result.f000088 |= 32;
					result.f000898 = c00019e.m00057c(p);
				}
				else
				{
					result.f000898 = c000239.m00076c(p);
				}
			}
			if (array.Length > 2)
			{
				string p2 = array[2];
				if (!c0001c3.m00064f(p2))
				{
					result.f000088 |= 64;
					result.f000899 = c00019e.m00057c(p2);
				}
				else
				{
					result.f000899 = c000239.m00076c(p2);
				}
			}
			if (array.Length > 3)
			{
				string p3 = array[3];
				if (!c0001c3.m00064f(p3))
				{
					result.f000088 |= 128;
					result.f00089a = c00019e.m00057c(p3);
				}
				else
				{
					result.f00089a = c000239.m00076c(p3);
				}
			}
			return result;
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0006B838 File Offset: 0x00069A38
		private static int m00057c(string p0)
		{
			switch (p0)
			{
			case "xcenter":
				return 320;
			case "ycenter":
				return 321;
			case "width":
				return 322;
			case "height":
				return 323;
			case "xlimo":
				return 339;
			case "ylimo":
				return 340;
			case "lineDrawn":
				return 508;
			case "pixelLineWidth":
				return 1271;
			case "pixelWidth":
				return 1272;
			case "pixelHeight":
				return 1273;
			case "emuWidth":
				return 1276;
			case "emuHeight":
				return 1277;
			case "emuWidth2":
				return 1278;
			case "emuHeight2":
				return 1279;
			}
			if (p0.StartsWith("@"))
			{
				return c000239.m00076c(p0.TrimStart(new char[]
				{
					'@'
				})) + 1024;
			}
			if (p0.StartsWith("#"))
			{
				return c000239.m00076c(p0.TrimStart(new char[]
				{
					'#'
				})) + 327;
			}
			throw new InvalidOperationException(string.Intern("Unrecognized operand value in the formula."));
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0006BA28 File Offset: 0x00069C28
		private static void m00057d(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "arrowok":
					c00019e.m000590(p0, 507, p2);
					break;
				case "fillok":
					c00019e.m000590(p0, 383, p2);
					break;
				case "strokeok":
					c00019e.m000590(p0, 380, p2);
					break;
				case "shadowok":
					c00019e.m000590(p0, 378, p2);
					break;
				case "extrusionok":
					c00019e.m000590(p0, 379, p2);
					break;
				case "gradientshapeok":
					c00019e.m000590(p0, 382, p2);
					break;
				case "textpathok":
					c00019e.m000590(p0, 381, p2);
					break;
				case "limo":
				{
					int[] array = c00019e.m000596(p2);
					int num2 = (array.Length > 0) ? array[0] : 0;
					int num3 = (array.Length > 1) ? array[1] : 0;
					p0.m000558(339, num2);
					p0.m000558(340, num3);
					break;
				}
				case "connecttype":
					p0.m000558(344, c000185.m000501(p2));
					break;
				case "connectlocs":
					c00019e.m00057e(p0, p2);
					break;
				case "connectangles":
					c00019e.m00057f(p0, p2);
					break;
				case "textboxrect":
					c00019e.m000580(p0, p2);
					break;
				}
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0006BC48 File Offset: 0x00069E48
		private static void m00057e(ShapeBase p0, string p1)
		{
			string[] array = p1.Split(new char[]
			{
				',',
				';'
			});
			c0002a3[] array2 = new c0002a3[array.Length / 2];
			for (int i = 0; i < array.Length / 2; i++)
			{
				c0002a3 c0002a;
				c0002a.f000cdc = c000180.m0004e4(array[2 * i]);
				c0002a.f000cdd = c000180.m0004e4(array[2 * i + 1]);
				array2[i] = c0002a;
			}
			p0.m000558(337, array2);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0006BCC8 File Offset: 0x00069EC8
		private static void m00057f(ShapeBase p0, string p1)
		{
			string[] array = p1.Split(new char[]
			{
				','
			});
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = c00019e.m0005a2(array[i]);
			}
			p0.m000558(338, array2);
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0006BD18 File Offset: 0x00069F18
		private static void m000580(ShapeBase p0, string p1)
		{
			string[] array = p1.Split(new char[]
			{
				',',
				';'
			});
			c000190 c;
			c.f0007d2 = c000180.m0004e4(array[0]);
			c.f000098 = c000180.m0004e4(array[1]);
			c.f0007d3 = c000180.m0004e4(array[2]);
			c.f0007d4 = c000180.m0004e4(array[3]);
			p0.m000558(343, c);
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0006BD8C File Offset: 0x00069F8C
		private static void m000581(ShapeBase p0, c0004c6 p1)
		{
			p0.m000558(241, true);
			p0.m000558(245, true);
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "on":
					c00019e.m000590(p0, 241, p2);
					break;
				case "style":
					c00019e.m000582(p0, p2);
					break;
				case "fitshape":
					c00019e.m000590(p0, 245, p2);
					break;
				case "trim":
					c00019e.m000590(p0, 246, p2);
					break;
				case "fitpath":
					c00019e.m000590(p0, 247, p2);
					break;
				case "xscale":
					c00019e.m000590(p0, 249, p2);
					break;
				case "string":
					p0.m000558(192, p2);
					break;
				}
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0006BEDC File Offset: 0x0006A0DC
		private static void m000582(ShapeBase p0, string p1)
		{
			c0001e9[] array = c00019e.m0005a4(p1);
			for (int i = 0; i < array.Length; i++)
			{
				string p2 = array[i].p000158;
				string p0000a;
				switch (p0000a = array[i].p0000a1)
				{
				case "font-family":
					p0.m000558(197, p2.Trim(new char[]
					{
						'"',
						'\''
					}));
					break;
				case "font-size":
					p0.m000558(195, c00026e.m000812(c00019e.m0005a1(p2, 36.0)));
					break;
				case "font-style":
					c00019e.m000590(p0, 251, "italic", "normal", p2);
					break;
				case "font-weight":
					c00019e.m000590(p0, 250, "bold", "normal", p2);
					break;
				case "font-variant":
					c00019e.m000590(p0, 254, "small-caps", "normal", p2);
					break;
				case "text-decoration":
				{
					string a;
					if ((a = p2) != null)
					{
						if (!(a == "underline"))
						{
							if (a == "line-through")
							{
								p0.m000558(255, true);
							}
						}
						else
						{
							p0.m000558(252, true);
						}
					}
					break;
				}
				case "mso-text-shadow":
					c00019e.m000590(p0, 253, "auto", "normal", p2);
					break;
				case "v-text-align":
					p0.m000558(194, c000185.m0004ff(p2));
					break;
				case "v-text-spacing-mode":
					c00019e.m000590(p0, 244, "tightening", "tracking", p2);
					break;
				case "v-text-spacing":
					c00019e.m000593(p0, 196, p2);
					break;
				case "v-text-kern":
					c00019e.m000590(p0, 243, p2);
					break;
				case "v-text-reverse":
					c00019e.m000590(p0, 240, p2);
					break;
				case "v-same-letter-heights":
					c00019e.m000590(p0, 248, p2);
					break;
				case "v-rotate-letters":
					c00019e.m000590(p0, 242, p2);
					break;
				}
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0006C1C8 File Offset: 0x0006A3C8
		private static void m000583(ShapeBase p0, c0004c6 p1)
		{
			ArrayList arrayList = new ArrayList();
			while (p1.m000238("handles"))
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && p0001e == "h")
				{
					arrayList.Add(c00019e.m000584(p1));
				}
				else
				{
					p1.m00087d();
				}
			}
			c000191[] array = new c000191[arrayList.Count];
			arrayList.CopyTo(array);
			p0.m000558(341, array);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0006C23C File Offset: 0x0006A43C
		private static c000191 m000584(c0004c6 p0)
		{
			c000191 result = default(c000191);
			result.f0007e0.f00075f = int.MinValue;
			result.f0007e1.f00075f = int.MaxValue;
			result.f0007e2.f00075f = int.MinValue;
			result.f0007e3.f00075f = int.MaxValue;
			while (p0.m000881())
			{
				string p = p0.p000158;
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "position":
					c00019e.m000585(out result.f0007dc, out result.f0007dd, p);
					break;
				case "switch":
					result.f0007d9 = true;
					break;
				case "polar":
					result.f0007d8 = true;
					c00019e.m000585(out result.f0007de, out result.f0007df, p);
					break;
				case "map":
					result.f0007d7 = true;
					c00019e.m000585(out result.f0007de, out result.f0007df, p);
					break;
				case "radiusrange":
					result.f0007d5 = true;
					c00019e.m000585(out result.f0007e0, out result.f0007e1, p);
					break;
				case "xrange":
					result.f0007d6 = true;
					c00019e.m000585(out result.f0007e0, out result.f0007e1, p);
					break;
				case "yrange":
					result.f0007d6 = true;
					c00019e.m000585(out result.f0007e2, out result.f0007e3, p);
					break;
				}
			}
			return result;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0006C41C File Offset: 0x0006A61C
		private static void m000585(out c000182 p0, out c000182 p1, string p2)
		{
			string[] array = p2.Split(new char[]
			{
				','
			});
			p0 = c00019e.m000586(array[0]);
			p1 = c00019e.m000586(array[1]);
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0006C45C File Offset: 0x0006A65C
		private static c000182 m000586(string p0)
		{
			c000182 result = default(c000182);
			result.f00075e = true;
			if (p0 != null)
			{
				if (p0 == "topLeft")
				{
					result.f00075f = 0;
					return result;
				}
				if (p0 == "bottomRight")
				{
					result.f00075f = 1;
					return result;
				}
				if (p0 == "center")
				{
					result.f00075f = 2;
					return result;
				}
			}
			if (p0.StartsWith("@"))
			{
				result.f00075f = c000239.m00076c(p0.TrimStart(new char[]
				{
					'@'
				})) + 3;
				return result;
			}
			if (p0.StartsWith("#"))
			{
				result.f00075f = c000239.m00076c(p0.TrimStart(new char[]
				{
					'#'
				})) + 256;
				return result;
			}
			result.f00075e = false;
			result.f00075f = c000239.m00076c(p0);
			return result;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0006C540 File Offset: 0x0006A740
		private static void m000587(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && !(p0001e == "ext"))
				{
					if (!(p0001e == "aspectratio"))
					{
						if (!(p0001e == "verticies"))
						{
							if (!(p0001e == "text"))
							{
								if (p0001e == "shapetype")
								{
									c00019e.m000590(p0, 828, p2);
								}
							}
							else
							{
								c00019e.m000590(p0, 125, p2);
							}
						}
						else
						{
							c00019e.m000590(p0, 124, p2);
						}
					}
					else
					{
						c00019e.m000590(p0, 120, p2);
					}
				}
			}
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0006C5E4 File Offset: 0x0006A7E4
		private static void m000588(i000178 p0, ShapeBase p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "style"))
					{
						if (p0001e == "inset")
						{
							c00019e.m00059b(p1, p0000a.p000158);
						}
					}
					else
					{
						c00019e.m000589(p1, p0000a.p000158);
					}
				}
			}
			while (p0000a.m000238("textbox"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "txbxContent")
				{
					p0.m0004ac(p1);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0006C678 File Offset: 0x0006A878
		private static void m000589(ShapeBase p0, string p1)
		{
			c0001e9[] array = c00019e.m0005a4(p1);
			string text = null;
			string a = null;
			for (int i = 0; i < array.Length; i++)
			{
				string p2 = array[i].p000158;
				string p0000a;
				if ((p0000a = array[i].p0000a1) != null)
				{
					if (!(p0000a == "layout-flow"))
					{
						if (!(p0000a == "mso-layout-flow-alt"))
						{
							if (p0000a == "mso-fit-shape-to-text")
							{
								c00019e.m000590(p0, 190, p2);
							}
						}
						else
						{
							a = p2;
						}
					}
					else
					{
						text = p2;
					}
				}
			}
			if (text != null)
			{
				if (text == "vertical" && a == "bottom-to-top")
				{
					p0.m000558(136, LayoutFlow.BottomToTop);
					return;
				}
				p0.m000558(136, c000185.m000521(text));
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0006C740 File Offset: 0x0006A940
		private static void m00058a(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "dgmstyle":
					p0.m000558(1281, c000239.m00076c(p2));
					break;
				case "dgmscalex":
					p0.m000558(1285, c000239.m00076c(p2));
					break;
				case "dgmscaley":
					p0.m000558(1286, c000239.m00076c(p2));
					break;
				case "dgmfontsize":
					p0.m000558(1287, c000239.m00076c(p2));
					break;
				case "constrainbounds":
					p0.m000558(1288, c00019e.m000596(p2));
					break;
				case "autoformat":
					c00019e.m000590(p0, 1340, p2);
					break;
				case "reverse":
					c00019e.m000590(p0, 1341, p2);
					break;
				}
			}
			while (p1.m000238("diagram"))
			{
				string p0001e2;
				if ((p0001e2 = p1.p0001e3) != null && p0001e2 == "relationtable")
				{
					c00019e.m00058b(p0, p1);
				}
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0006C8E4 File Offset: 0x0006AAE4
		private static void m00058b(ShapeBase p0, c0004c6 p1)
		{
			ArrayList arrayList = new ArrayList();
			while (p1.m000238("relationtable"))
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && p0001e == "rel")
				{
					arrayList.Add(c00019e.m00058c(p1));
				}
			}
			c0001c6[] array = new c0001c6[arrayList.Count];
			arrayList.CopyTo(array);
			p0.m000558(1284, array);
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0006C950 File Offset: 0x0006AB50
		private static c0001c6 m00058c(c0004c6 p0)
		{
			c0001c6 result = default(c0001c6);
			while (p0.m000881())
			{
				string p = p0.p000158;
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && !(p0001e == "ext"))
				{
					if (!(p0001e == "idsrc"))
					{
						if (!(p0001e == "iddest"))
						{
							if (p0001e == "idcntr")
							{
								result.f000946 = c0002a1.m000896(p);
							}
						}
						else
						{
							result.f000945 = c0002a1.m000896(p);
						}
					}
					else
					{
						result.f000944 = c0002a1.m000896(p);
					}
				}
			}
			return result;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0006C9E8 File Offset: 0x0006ABE8
		private static void m00058d(ShapeBase p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "type":
					p0.m000558(832, c000185.m00051f(p2));
					break;
				case "gap":
					c00019e.m000592(p0, 833, p2);
					break;
				case "angle":
					p0.m000558(834, c000185.m000507(p2));
					break;
				case "drop":
					p0.m000558(835, c000185.m000505(p2));
					break;
				case "distance":
					c00019e.m000592(p0, 836, p2);
					break;
				case "length":
					c00019e.m000592(p0, 837, p2);
					break;
				case "on":
					c00019e.m000590(p0, 889, p2);
					break;
				case "accentbar":
					c00019e.m000590(p0, 890, p2);
					break;
				case "textborder":
					c00019e.m000590(p0, 891, p2);
					break;
				case "minusx":
					c00019e.m000590(p0, 892, p2);
					break;
				case "minusy":
					c00019e.m000590(p0, 893, p2);
					break;
				case "dropauto":
					c00019e.m000590(p0, 894, p2);
					break;
				case "lengthspecified":
					c00019e.m000590(p0, 895, p2);
					break;
				}
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0006CC18 File Offset: 0x0006AE18
		private static c0002a4[] m00058e(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				';'
			});
			c0002a4[] array2 = new c0002a4[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(new char[]
				{
					' '
				});
				c000181 c = new c000181(array3[0]);
				if (!c.p000105)
				{
					return null;
				}
				array2[i] = new c0002a4
				{
					f000cde = c.m0004ea(),
					f0008dd = c000183.m0004eb(array3[1])
				};
			}
			return array2;
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0006CCB8 File Offset: 0x0006AEB8
		private static void m0002dd(ShapeBase p0, c0004c6 p1)
		{
			p0.m000558(4097, WrapType.None);
			while (p1.m000881())
			{
				string p2 = p1.p000158;
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "side"))
						{
							if (!(p0001e == "anchorx") && !(p0001e == "anchory"))
							{
							}
						}
						else
						{
							p0.m000558(4098, c000185.m000527(p2));
						}
					}
					else
					{
						p0.m000558(4097, c000185.m000533(p2));
					}
				}
			}
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0006CD5C File Offset: 0x0006AF5C
		private static void m00058f(ShapeBase p0, int p1, c0004c6 p2)
		{
			Border border = (Border)p0.p00027b.m0006a1(p1);
			while (p2.m000881())
			{
				string p3 = p2.p000158;
				string p0001e;
				if ((p0001e = p2.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "width"))
						{
							if (p0001e == "shadow")
							{
								border.Shadow = (p3 == "t");
							}
						}
						else
						{
							border.m000bc8(c000239.m00076f(p3) / 8.0);
						}
					}
					else
					{
						border.LineStyle = c000185.m000503(p3);
					}
				}
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0006CDFC File Offset: 0x0006AFFC
		private static void m000590(ShapeBase p0, int p1, string p2)
		{
			if (p2 != null)
			{
				if (p2 == "t")
				{
					p0.m000558(p1, true);
					return;
				}
				if (!(p2 == "f"))
				{
					return;
				}
				p0.m000558(p1, false);
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0006CE44 File Offset: 0x0006B044
		private static void m000590(ShapeBase p0, int p1, string p2, string p3, string p4)
		{
			if (p4 == p2)
			{
				p0.m000558(p1, true);
				return;
			}
			if (p4 == p3)
			{
				p0.m000558(p1, false);
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0006CE78 File Offset: 0x0006B078
		private static Border m000591(string p0)
		{
			return new Border
			{
				Color = c000183.m0004eb(p0)
			};
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0006CE98 File Offset: 0x0006B098
		private static void m000592(ShapeBase p0, int p1, string p2)
		{
			c00019e.m000592(p0, p1, new c000181(p2));
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0006CEA8 File Offset: 0x0006B0A8
		private static void m000592(ShapeBase p0, int p1, c000181 p2)
		{
			if (p2.p000104)
			{
				p0.m000558(p1, p2.m0004e5());
			}
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0006CEC4 File Offset: 0x0006B0C4
		private static void m000593(ShapeBase p0, int p1, string p2)
		{
			c00019e.m000593(p0, p1, new c000181(p2));
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0006CED4 File Offset: 0x0006B0D4
		private static void m000593(ShapeBase p0, int p1, c000181 p2)
		{
			if (p2.p000105)
			{
				p0.m000558(p1, p2.m0004ea());
			}
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0006CEF0 File Offset: 0x0006B0F0
		private static void m000594(ShapeBase p0, int p1, string p2)
		{
			c000181 c = new c000181(p2);
			if (c.p000106)
			{
				p0.m000558(p1, c.m0004e9());
			}
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0006CF20 File Offset: 0x0006B120
		private static void m000595(ShapeBase p0, int p1, string p2)
		{
			if (c0001c3.m00064e(p2))
			{
				p0.m000558(p1, c000239.m00076c(p2));
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0006CF3C File Offset: 0x0006B13C
		private static int[] m000596(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				','
			});
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				array2[i] = ((text == "") ? 0 : c000239.m00076c(text));
			}
			return array2;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0006CF98 File Offset: 0x0006B198
		private static void m000597(ShapeBase p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			string[] array = p1.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (text != "")
				{
					p0.m000558(327 + i, c000239.m00076c(text));
				}
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0006CFFC File Offset: 0x0006B1FC
		private static void m000598(ShapeBase p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			c000180 c = new c000180(p1);
			p0.m000558(326, c.p000100);
			p0.m000558(325, c.p000101);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0006D03C File Offset: 0x0006B23C
		private static void m000599(ShapeBase p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			c000181[] array = c00019e.m0005a3(p1);
			c0002a3[] array2 = new c0002a3[array.Length / 2];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].f000cdc = array[2 * i].m0004e7();
				array2[i].f000cdd = array[2 * i + 1].m0004e7();
			}
			p0.m000558(325, array2);
			c0002a2[] array3 = new c0002a2[array2.Length * 2 + 1];
			array3[0] = new c0002a2(enum000186.f000792, 0);
			for (int j = 1; j < array3.Length - 1; j++)
			{
				if (c0001c3.m00063f((long)j))
				{
					array3[j] = new c0002a2(enum000186.f0007a2, 0);
				}
				else
				{
					array3[j] = new c0002a2(enum000186.f000790, 1);
				}
			}
			array3[array3.Length - 1] = new c0002a2(enum000186.f000794, 0);
			p0.m000558(326, array3);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0006D13C File Offset: 0x0006B33C
		private static void m00059a(ShapeBase p0, string p1)
		{
			string[] array = p1.Split(new char[]
			{
				','
			});
			int num = 0;
			int num2 = array.Length - 1;
			for (int i = 521; i <= 524; i++)
			{
				c00019e.m000593(p0, i, array[num]);
				num++;
				if (num > num2)
				{
					return;
				}
			}
			for (int j = 525; j <= 526; j++)
			{
				string text = array[num];
				if (text != "")
				{
					p0.m000558(j, c0002a1.m000895(text));
				}
				num++;
				if (num > num2)
				{
					return;
				}
			}
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0006D1DC File Offset: 0x0006B3DC
		private static void m00059b(ShapeBase p0, string p1)
		{
			string[] array = p1.Split(new char[]
			{
				','
			});
			int num = 0;
			int num2 = array.Length - 1;
			for (int i = 129; i <= 132; i++)
			{
				c00019e.m000592(p0, i, array[num]);
				num++;
				if (num > num2)
				{
					return;
				}
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0006D234 File Offset: 0x0006B434
		private static void m00059c(ShapeBase p0, string p1)
		{
			c000181[] array = c00019e.m0005a3(p1);
			c00019e.m000593(p0, 710, array[0]);
			if (array.Length > 1)
			{
				c00019e.m000593(p0, 711, array[1]);
			}
			if (array.Length > 2)
			{
				c00019e.m000592(p0, 712, array[2]);
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0006D280 File Offset: 0x0006B480
		private static void m00059d(ShapeBase p0, int p1, int p2, int p3, string p4)
		{
			string[] array = p4.Split(new char[]
			{
				','
			});
			c00019e.m000595(p0, p1, array[0]);
			if (array.Length > 1)
			{
				c00019e.m000595(p0, p2, array[1]);
			}
			if (array.Length > 2)
			{
				c00019e.m000595(p0, p3, array[2]);
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0006D2CC File Offset: 0x0006B4CC
		private static void m00059e(ShapeBase p0, int p1, int p2, int p3, string p4)
		{
			c000181[] array = c00019e.m0005a3(p4);
			c00019e.m000592(p0, p1, array[0]);
			if (array.Length > 1)
			{
				c00019e.m000592(p0, p2, array[1]);
			}
			if (array.Length > 2)
			{
				c00019e.m000592(p0, p3, array[2]);
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0006D30C File Offset: 0x0006B50C
		private static void m00059f(ShapeBase p0, int p1, int p2, string p3)
		{
			c000181[] array = c00019e.m0005a3(p3);
			c00019e.m000592(p0, p1, array[0]);
			if (array.Length > 1)
			{
				c00019e.m000592(p0, p2, array[1]);
			}
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0006D33C File Offset: 0x0006B53C
		private static void m0005a0(ShapeBase p0, int p1, int p2, string p3)
		{
			c000181[] array = c00019e.m0005a3(p3);
			c00019e.m000593(p0, p1, array[0]);
			if (array.Length > 1)
			{
				c00019e.m000593(p0, p2, array[1]);
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0006D36C File Offset: 0x0006B56C
		private static double m0005a1(string p0, double p1)
		{
			c000181 c = new c000181(p0);
			if (!c.p000104)
			{
				return p1;
			}
			return c.m0004e6();
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0006D390 File Offset: 0x0006B590
		private static int m0005a2(string p0)
		{
			c000181 c = new c000181(p0);
			if (!c.p000103)
			{
				return 0;
			}
			return c.m0004e8();
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0006D3B4 File Offset: 0x0006B5B4
		private static c000181[] m0005a3(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				','
			});
			c000181[] array2 = new c000181[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = new c000181(array[i]);
			}
			return array2;
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0006D3F8 File Offset: 0x0006B5F8
		private static c0001e9[] m0005a4(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				';'
			});
			c0001e9[] array2 = new c0001e9[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = c0001e9.m0006b4(array[i]);
			}
			return array2;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0006D43C File Offset: 0x0006B63C
		private static bool m0005a5(string p0, out int p1)
		{
			p1 = 0;
			if (!c0001c3.m00064e(p0))
			{
				return false;
			}
			int num = p0.Length - 1;
			while (num >= 0 && p0[num] >= '0' && p0[num] <= '9')
			{
				num--;
			}
			return c0001c3.m000657(p0.Substring(num + 1), out p1);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0006D490 File Offset: 0x0006B690
		private static void m0005a6(ShapeBase p0, string p1)
		{
			c000181 c = new c000181(p1);
			double num;
			if (c.p000106)
			{
				num = (double)c.m0004e9() / 100.0;
			}
			else
			{
				if (!c.p000105)
				{
					return;
				}
				num = c00026e.m000811(c.m0004ea());
			}
			int num2 = c0001c3.m00065f(num * (double)p0.p00062b);
			p0.m000558(327, num2);
		}
	}
}
