using System;
using System.Collections;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS012
{
	// Token: 0x0200015F RID: 351
	internal class c000216
	{
		// Token: 0x06000D94 RID: 3476 RVA: 0x0003698C File Offset: 0x00034B8C
		internal c000216(Document doc, Stream stream, string fileName, SaveFormat saveFormat)
		{
			this.f000ade = doc;
			this.f000a71 = stream;
			this.f000adf = fileName;
			this.f000ae0 = saveFormat;
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00036A00 File Offset: 0x00034C00
		internal bool p000181
		{
			get
			{
				return this.f000ae2.Count > 0;
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00036A10 File Offset: 0x00034C10
		internal void m0004a8(ShapeBase p0, bool p1)
		{
			if (p0.IsTopLevel)
			{
				this.m0006f6(p1).Add(p0);
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00036A28 File Offset: 0x00034C28
		private ArrayList m0006f6(bool p0)
		{
			if (!p0)
			{
				return this.f000ae8;
			}
			return this.f000ae9;
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00036A3C File Offset: 0x00034C3C
		internal void m0006f7()
		{
			c000216.m0006f7(this.f000ae8);
			c000216.m0006f7(this.f000ae9);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00036A54 File Offset: 0x00034C54
		private static void m0006f7(ArrayList p0)
		{
			if (p0.Count == 0)
			{
				return;
			}
			p0.Sort(new c00003e());
			int num = 1;
			int num2 = 0;
			foreach (object obj in p0)
			{
				ShapeBase shapeBase = (ShapeBase)obj;
				if (!shapeBase.IsInline)
				{
					if (!shapeBase.BehindText)
					{
						shapeBase.p000627 = num++;
					}
					else
					{
						num2++;
					}
				}
			}
			num = -num2;
			foreach (object obj2 in p0)
			{
				ShapeBase shapeBase2 = (ShapeBase)obj2;
				if (!shapeBase2.IsInline && shapeBase2.BehindText)
				{
					shapeBase2.p000627 = num++;
				}
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00036B44 File Offset: 0x00034D44
		internal void m0006f8()
		{
			c000216.m0006f8(this.f000ae8);
			c000216.m0006f8(this.f000ae9);
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00036B5C File Offset: 0x00034D5C
		private static void m0006f8(ArrayList p0)
		{
			if (p0.Count == 0)
			{
				return;
			}
			p0.Sort(new c00003e());
			int num = 0;
			foreach (object obj in p0)
			{
				ShapeBase shapeBase = (ShapeBase)obj;
				if (!shapeBase.IsInline && !shapeBase.BehindText)
				{
					shapeBase.p000627 = 251658240 + num;
					num += 1024;
				}
			}
			foreach (object obj2 in p0)
			{
				ShapeBase shapeBase2 = (ShapeBase)obj2;
				if (!shapeBase2.IsInline && shapeBase2.BehindText)
				{
					if (!shapeBase2.p000622)
					{
						shapeBase2.p000627 = -251658240 + num;
					}
					else
					{
						shapeBase2.p000627 = 251658240 + num;
					}
					num += 1024;
				}
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00036C6C File Offset: 0x00034E6C
		internal void m0006f9()
		{
			c000216.m0006f9(this.f000ae8);
			c000216.m0006f9(this.f000ae9);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00036C84 File Offset: 0x00034E84
		private static void m0006f9(ArrayList p0)
		{
			if (p0.Count == 0)
			{
				return;
			}
			p0.Sort(new c00003e());
			int num = 0;
			foreach (object obj in p0)
			{
				ShapeBase shapeBase = (ShapeBase)obj;
				if (!shapeBase.IsInline || shapeBase.p00027a)
				{
					shapeBase.p000627 = num++;
				}
			}
		}

		// Token: 0x04000B05 RID: 2821
		internal Document f000ade;

		// Token: 0x04000B06 RID: 2822
		internal Stream f000a71;

		// Token: 0x04000B07 RID: 2823
		internal string f000adf;

		// Token: 0x04000B08 RID: 2824
		internal SaveFormat f000ae0;

		// Token: 0x04000B09 RID: 2825
		internal c0001b9 f000ae1 = new c0001b9();

		// Token: 0x04000B0A RID: 2826
		internal c0001b9 f000ae2 = new c0001b9();

		// Token: 0x04000B0B RID: 2827
		internal bool f000ae3;

		// Token: 0x04000B0C RID: 2828
		internal bool f000ae4;

		// Token: 0x04000B0D RID: 2829
		internal bool f000ae5;

		// Token: 0x04000B0E RID: 2830
		internal c00028d f000ae6 = new c00028d();

		// Token: 0x04000B0F RID: 2831
		internal c00028d f000ae7 = new c00028d();

		// Token: 0x04000B10 RID: 2832
		private readonly ArrayList f000ae8 = new ArrayList();

		// Token: 0x04000B11 RID: 2833
		private readonly ArrayList f000ae9 = new ArrayList();
	}
}
