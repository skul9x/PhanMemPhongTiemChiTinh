using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000316 RID: 790
	internal class c0000ca
	{
		// Token: 0x06001BF5 RID: 7157 RVA: 0x0008E040 File Offset: 0x0008C240
		private c0000ca()
		{
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0008E048 File Offset: 0x0008C248
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments");
			if (c0004c == null)
			{
				return;
			}
			while (c0004c.m000238("comments"))
			{
				string p0001e;
				if ((p0001e = c0004c.p0001e3) != null && p0001e == "comment")
				{
					c0000fc c0000fc = new c0000fc(c0004c);
					Comment comment = new Comment(p0.p00001f);
					comment.Author = c0000fc.p0000a8;
					comment.Initial = c0000fc.p0000a9;
					comment.DateTime = c0000fc.p0000a7;
					c000119.m00001a(p0, comment);
					p0.m0013a9(c0000fc.p0000a6, comment);
				}
				else
				{
					c0004c.m00087d();
				}
			}
			p0.m0013ac();
		}
	}
}
