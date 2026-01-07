using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS016;
using Aspose.Words.NS054;
using Aspose.Words.NS055;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F9 RID: 761
	internal class c0000c5
	{
		// Token: 0x06001B00 RID: 6912 RVA: 0x000825D0 File Offset: 0x000807D0
		private c0000c5()
		{
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x000825D8 File Offset: 0x000807D8
		internal static void m00001a(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				string p2;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "fldCharType" && (p2 = p0000a.p000158) != null)
				{
					if (!(p2 == "begin"))
					{
						if (!(p2 == "separate"))
						{
							if (p2 == "end")
							{
								c0000c5.m00020e(p0, p1);
							}
						}
						else
						{
							c0000c5.m00020d(p0, p1);
						}
					}
					else
					{
						c0000c5.m00020c(p0, p1);
					}
				}
			}
			while (p0000a.m000238("fldChar"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "fldData")
				{
					p0000a.f001727 = Convert.FromBase64String(p0000a.m000545());
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x0008269C File Offset: 0x0008089C
		private static void m00020c(c0004c1 p0, c0001fe p1)
		{
			p0.p0000a5.f001727 = null;
			FieldStart fieldStart = new FieldStart(p0.p00001f, p1, FieldType.FieldNone);
			p0.p0000a5.p000356.Push(fieldStart);
			p0.m0010c0(fieldStart);
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000826DC File Offset: 0x000808DC
		private static void m00020d(c0004c1 p0, c0001fe p1)
		{
			FieldSeparator fieldSeparator = new FieldSeparator(p0.p00001f, p1, FieldType.FieldNone, null);
			p0.p0000a5.p000356.Push(fieldSeparator);
			p0.m0010c0(fieldSeparator);
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x00082710 File Offset: 0x00080910
		private static void m00020e(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			if (p0000a.p000356.Count == 0)
			{
				return;
			}
			c0004d3 p2 = default(c0004d3);
			p2.f000794 = new FieldEnd(p0.p00001f, p1, FieldType.FieldNone, false);
			p0.m0010c0(p2.f000794);
			p2.f001740 = ((p0000a.p000356.Peek() is FieldSeparator) ? ((FieldSeparator)p0000a.p000356.Pop()) : null);
			if (p0000a.p000356.Count == 0)
			{
				p2.m000ca2();
				return;
			}
			p2.f000cde = (FieldStart)p0000a.p000356.Pop();
			FieldType fieldType = Field.m000c06(p2.m000ca0());
			p2.f000cde.m000ca1(fieldType);
			if (p2.f001740 != null)
			{
				p2.f001740.m000ca1(fieldType);
			}
			p2.f000794.m000ca1(fieldType);
			if (p2.f001740 == null && Field.m000c08(fieldType))
			{
				p2.f001740 = new FieldSeparator(p0.p00001f, p1, fieldType, null);
				p0.m0013a5(p0.p000653, p2.f001740, p2.f000794);
			}
			p2.f000794.m00140f(p2.f001740 != null);
			c0000c5.m00020f(p0, p2);
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00082858 File Offset: 0x00080A58
		private static void m00020f(c0004c1 p0, c0004d3 p1)
		{
			FieldType fieldType = p1.f000cde.FieldType;
			switch (fieldType)
			{
			case FieldType.FieldIncludePicture:
				c0000c5.m000211(p0, p1);
				return;
			case FieldType.FieldIncludeText:
			case FieldType.FieldFileSize:
				return;
			case FieldType.FieldFormTextInput:
			case FieldType.FieldFormCheckBox:
				break;
			default:
				if (fieldType != FieldType.FieldFormDropDown)
				{
					return;
				}
				break;
			}
			c0000c5.m000210(p0, p1);
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000828A4 File Offset: 0x00080AA4
		private static void m000210(c0004c1 p0, c0004d3 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			if (p0000a.f001727 == null)
			{
				return;
			}
			c0001fe runPr = (c0001fe)p1.f000cde.p00017e.Clone();
			c0004d2 formFieldPr = c000231.m00075b(p0000a.f001727);
			FormField p2 = new FormField(p0.p00001f, formFieldPr, runPr);
			Node p00037a = p1.p00037a;
			p0.m0013a5(p00037a.ParentNode, p2, p00037a);
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x0008290C File Offset: 0x00080B0C
		private static void m000211(c0004c1 p0, c0004d3 p1)
		{
			Node nextSibling = p1.f001740.NextSibling;
			NodeType nodeType = nextSibling.NodeType;
			Shape shape;
			switch (nodeType)
			{
			case NodeType.BookmarkStart:
			{
				shape = (Shape)nextSibling.NextSibling;
				BookmarkStart p2 = (BookmarkStart)nextSibling;
				p0.m0013a5(p1.f000cde.ParentNode, p2, p1.f000cde);
				goto IL_E4;
			}
			case NodeType.BookmarkEnd:
				break;
			case NodeType.GroupShape:
				shape = (Shape)nextSibling.NextSibling;
				goto IL_E4;
			case NodeType.Shape:
				shape = (Shape)nextSibling;
				goto IL_E4;
			default:
				if (nodeType == NodeType.FieldEnd)
				{
					shape = new Shape(p0.p00001f, ShapeType.Image);
					shape.Width = 1.0;
					shape.Height = 1.0;
					shape.WrapType = WrapType.Inline;
					p0.m0013a6(p1.f001740.ParentNode, shape, p1.f001740);
					goto IL_E4;
				}
				break;
			}
			throw new InvalidOperationException(string.Intern("Unknown structure of an INCLUDEPICTURE field."));
			IL_E4:
			shape.WrapType = WrapType.Inline;
			if (!shape.ImageData.IsLink)
			{
				c0004de c0004de = c0004de.m000171(p1.m000c9f());
				shape.ImageData.SourceFullName = c0004de.p000386;
			}
			c0000c5.m000212(p1);
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x00082A38 File Offset: 0x00080C38
		private static void m000212(c0004d3 p0)
		{
			Node nextSibling;
			for (Node node = p0.f000cde; node != p0.f000794.NextSibling; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				switch (node.NodeType)
				{
				case NodeType.GroupShape:
				case NodeType.Shape:
					break;
				default:
					node.Remove();
					break;
				}
			}
		}
	}
}
