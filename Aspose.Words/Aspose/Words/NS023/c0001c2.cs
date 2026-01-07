using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS054;

namespace Aspose.Words.NS023
{
	// Token: 0x020002AE RID: 686
	internal class c0001c2 : i000178
	{
		// Token: 0x060017FF RID: 6143 RVA: 0x0006D4F8 File Offset: 0x0006B6F8
		internal c0001c2(string shapeTypeXml)
		{
			this.f00093a = new c0004c6(shapeTypeXml, c0001c2.f00093b);
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0006D514 File Offset: 0x0006B714
		static c0001c2()
		{
			c0001c2.f00093b.Add("v", "urn:schemas-microsoft-com:vml");
			c0001c2.f00093b.Add("o", "urn:schemas-microsoft-com:office:office");
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x0006D548 File Offset: 0x0006B748
		DocumentBase i000178.p000134
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0006D54C File Offset: 0x0006B74C
		c0004c6 i000178.p000135
		{
			get
			{
				return this.f00093a;
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0006D554 File Offset: 0x0006B754
		c0001b9 i000178.m0004a4(string p0)
		{
			return null;
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0006D558 File Offset: 0x0006B758
		byte[] i000178.m0004a5(string p0)
		{
			return null;
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0006D55C File Offset: 0x0006B75C
		string i000178.m0004a6(string p0)
		{
			return null;
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0006D560 File Offset: 0x0006B760
		bool i000178.m0004a7(string p0)
		{
			return false;
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0006D564 File Offset: 0x0006B764
		void i000178.m0004a8(ShapeBase p0)
		{
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0006D568 File Offset: 0x0006B768
		void i000178.m0004a9(string p0, ShapeBase p1)
		{
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0006D56C File Offset: 0x0006B76C
		ShapeBase i000178.m0004aa(string p0)
		{
			return null;
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0006D570 File Offset: 0x0006B770
		void i000178.m0004ab()
		{
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0006D574 File Offset: 0x0006B774
		void i000178.m0004ac(ShapeBase p0)
		{
		}

		// Token: 0x040016D5 RID: 5845
		private c0004c6 f00093a;

		// Token: 0x040016D6 RID: 5846
		private static readonly Hashtable f00093b = new Hashtable();
	}
}
