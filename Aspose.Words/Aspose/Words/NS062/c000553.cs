using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS032;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DB RID: 1243
	internal class c000553
	{
		// Token: 0x06002D35 RID: 11573 RVA: 0x00105FBC File Offset: 0x001041BC
		internal c000553(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x00105FCC File Offset: 0x001041CC
		internal void m000e6b(Shape p0)
		{
			if (p0.IsImage)
			{
				this.m0005ae(p0.ImageData);
			}
			if (p0.p0001bb)
			{
				this.m000e6c(p0);
			}
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x00105FF4 File Offset: 0x001041F4
		private void m000e6c(Shape p0)
		{
			string text = string.Format("Object {0}", ++this.f0000c2.p0003c3);
			MemoryStream memoryStream = new MemoryStream();
			p0.OleFormat.p0002e7.m00024e(memoryStream, false, null);
			byte[] array = memoryStream.ToArray();
			c0000de c0000de = new c0000de(text);
			this.f0000c2.p00008a.p000089.m000063(c0000de);
			c0000de.p0000a4.Write(array, 0, array.Length);
			c0000de c0000de2 = new c0000de(string.Format("ObjectReplacements/{0}", text));
			this.f0000c2.p00008a.p000089.m000063(c0000de2);
			array = p0.ImageData.ImageBytes;
			c0000de2.p0000a4.Write(array, 0, array.Length);
			this.f0000c2.p0003ce.Add(new c00053d("", string.Format("ObjectReplacements/{0}", text)));
			this.f0000c2.p0003ce.Add(new c00053d("application/vnd.sun.star.oleobject", text));
			this.m000e6d("draw:object-ole", text);
			this.m000e6d("draw:image", string.Format("ObjectReplacements/{0}", text));
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x00106124 File Offset: 0x00104324
		private void m0005ae(ImageData p0)
		{
			string text = p0.SourceFullName;
			if (!text.StartsWith("http://"))
			{
				text = string.Format("file:///{0}", text.Replace("\\", "/"));
			}
			if (!p0.IsLinkOnly)
			{
				byte[] imageBytes = p0.ImageBytes;
				string text2 = c000159.m000434(p0.ImageType);
				text = string.Format("Pictures/image{0}.{1}", ++this.f0000c2.p0003c3, text2);
				c0000de c0000de = new c0000de(text);
				this.f0000c2.p00008a.p000089.m000063(c0000de);
				if (p0.p0002e3)
				{
					c0000de.p0000a4.Write(imageBytes, 0, imageBytes.Length);
				}
				this.f0000c2.p0003cd.Add(new c00053d(string.Format("image/{0}", text2), text));
			}
			this.m000e6d("draw:image", text);
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x0010620C File Offset: 0x0010440C
		private void m000e6d(string p0, string p1)
		{
			c00053c p2 = this.f0000c2.p000277;
			p2.m000df5(p0);
			p2.m000df7("xlink:href", p1);
			p2.m000df7("xlink:type", "simple");
			p2.m000df7("xlink:show", "embed");
			p2.m000df7("xlink:actuate", "onLoad");
			p2.m00070b("/>");
		}

		// Token: 0x040024AD RID: 9389
		private readonly c000539 f0000c2;
	}
}
