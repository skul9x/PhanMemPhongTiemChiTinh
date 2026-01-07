using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS054;
using Aspose.Words.NS055;

namespace Aspose.Words.NS031
{
	// Token: 0x02000334 RID: 820
	internal class c000110
	{
		// Token: 0x06001CAE RID: 7342 RVA: 0x00095B54 File Offset: 0x00093D54
		private c000110()
		{
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00095B5C File Offset: 0x00093D5C
		internal static void m00001a(c0004c1 p0)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "anchor"))
					{
						if (!(p0001e == "docLocation") && !(p0001e == "history"))
						{
							if (!(p0001e == "id"))
							{
								if (!(p0001e == "tgtFrame"))
								{
									if (p0001e == "tooltip")
									{
										text4 = p0000a.p000158;
									}
								}
								else
								{
									text3 = p0000a.p000158;
								}
							}
							else
							{
								string p = p0000a.p000158;
								text2 = p0.m0004a6(p);
							}
						}
					}
					else
					{
						text = p0000a.p000158;
					}
				}
			}
			Node lastChild = p0.p000653.LastChild;
			c0000fb.m0001ea(p0);
			ShapeBase shapeBase = p0.p000653.LastChild as ShapeBase;
			if (shapeBase != null)
			{
				shapeBase.m000558(898, c0001c4.m00066b(text2, text));
				if (c0001c3.m00064e(text3))
				{
					shapeBase.m000558(4120, text3);
				}
				if (c0001c3.m00064e(text4))
				{
					shapeBase.m000558(909, text4);
					return;
				}
			}
			else
			{
				FieldStart fieldStart = new FieldStart(p0.p00001f, new c0001fe(), FieldType.FieldHyperlink);
				p0.m0013a6(p0.p000653, fieldStart, lastChild);
				c0004d5 c0004d = new c0004d5(text2, text, text4, text3);
				Run run = new Run(p0.p00001f, c0004d.ToString());
				p0.m0013a6(p0.p000653, run, fieldStart);
				FieldSeparator p2 = new FieldSeparator(p0.p00001f, new c0001fe(), FieldType.FieldHyperlink, null);
				p0.m0013a6(p0.p000653, p2, run);
				FieldEnd p3 = new FieldEnd(p0.p00001f, new c0001fe(), FieldType.FieldHyperlink, true);
				p0.m0010c0(p3);
			}
		}
	}
}
