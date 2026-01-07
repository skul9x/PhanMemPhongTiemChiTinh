using System;
using System.Collections;
using System.Text;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D1 RID: 1489
	internal class c000651 : c000623
	{
		// Token: 0x06003991 RID: 14737 RVA: 0x00134748 File Offset: 0x00132948
		internal c000651(c000624 context) : base(context)
		{
			this.f001c15 = new c00062a(context);
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x00134768 File Offset: 0x00132968
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113a("/Fields", this.m00119a());
			if (this.f001c59)
			{
				writer.m000006("/DR");
				writer.m001138();
				this.f001c15.m001162(writer);
				writer.m001139();
			}
			writer.m001139();
			writer.m0013e5();
			foreach (object obj in this.f001600.Values)
			{
				c000652 c = (c000652)obj;
				c.WriteToPdf(writer);
			}
			this.f001c15.m001163(writer);
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x00134828 File Offset: 0x00132A28
		public void m000063(c0005fe p0, c000653 p1)
		{
			this.m000063(new c000663(this.f000129, p1, p0, this.f001c15));
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x00134844 File Offset: 0x00132A44
		public void m000063(c0005ff p0, c000653 p1)
		{
			this.m000063(new c000665(this.f000129, p1, p0, this.f001c15));
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x00134860 File Offset: 0x00132A60
		public void m000063(c000600 p0, c000653 p1)
		{
			this.m000063(new c000666(this.f000129, p1, p0, this.f001c15));
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x0013487C File Offset: 0x00132A7C
		private void m000063(c000652 p0)
		{
			p0.p000521.m0011aa(p0);
			this.f001c59 |= p0.p000520;
			if (this.f001600.ContainsKey(p0.p0000a1))
			{
				throw new ArgumentException("Names must be unique.");
			}
			this.f001600.Add(p0.p0000a1, p0);
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x001348D8 File Offset: 0x00132AD8
		private string m00119a()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.f001600.Keys)
			{
				string key = (string)obj;
				c000652 c = (c000652)this.f001600[key];
				stringBuilder.Append(c.p0004e4);
				stringBuilder.Append(" ");
			}
			string text = stringBuilder.ToString();
			if (text != "")
			{
				text = c000622.m001148(text);
			}
			return text;
		}

		// Token: 0x0400292C RID: 10540
		private readonly c00062a f001c15;

		// Token: 0x0400292D RID: 10541
		private bool f001c59;

		// Token: 0x0400292E RID: 10542
		private readonly Hashtable f001600 = new Hashtable();
	}
}
