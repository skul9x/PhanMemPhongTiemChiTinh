using System;
using Aspose.Words.NS012;
using Aspose.Words.NS054;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E9 RID: 1001
	internal class c000390 : c00036c, i00039d
	{
		// Token: 0x0600237F RID: 9087 RVA: 0x000C04A0 File Offset: 0x000BE6A0
		internal c000390(c000395 context) : base(context)
		{
			this.f0013a5 = new c0003a5(context, this);
			this.f0013a4 = new c0003a2(context, this);
			this.f0013a8 = new c000399(context);
			this.f001ec6 = new c0004c0();
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x000C04DC File Offset: 0x000BE6DC
		internal override void m000a49(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f0013ff:
				this.m00133a(StyleType.Paragraph, p0.m000a81());
				return;
			case enum00039f.f001400:
				this.m00133a(StyleType.Character, p0.m000a81());
				return;
			case enum00039f.f001401:
				this.m00133a(StyleType.Table, p0.m000a81());
				return;
			default:
				return;
			}
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x000C0534 File Offset: 0x000BE734
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f0013fe)
			{
				this.f001ec6.m000c8c(base.p000275);
			}
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x000C0558 File Offset: 0x000BE758
		internal override void m000a4b()
		{
			if (base.p000276.p00000a == enum00039f.f0013fe)
			{
				this.m00133a(StyleType.Paragraph, 0);
			}
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x000C0574 File Offset: 0x000BE774
		internal override void m000a4c()
		{
			if (base.p000276.p00000a == enum00039f.f0013fe && this.f0006f4 != null)
			{
				this.m00133b("Normal", null);
			}
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000C059C File Offset: 0x000BE79C
		internal override void m000a4d(c000389 p0)
		{
			if (this.f0006f4 == null)
			{
				return;
			}
			string key;
			switch (key = p0.m000a76())
			{
			case "\\sbasedon":
				this.f001ec8.f001724 = p0.m000a81();
				return;
			case "\\snext":
				this.f001ec8.f001725 = p0.m000a81();
				return;
			case "\\slink":
				this.f001ec8.f001726 = p0.m000a81();
				return;
			case "\\sautoupd":
				this.f0006f4.p000340 = true;
				return;
			case "\\shidden":
				this.f0006f4.p000341 = true;
				return;
			case "\\ssemihidden":
				this.f0006f4.p0001d3 = true;
				return;
			case "\\sqformat":
				this.f0006f4.p0001d2 = true;
				return;
			case "\\spriority":
				this.f0006f4.p0001d4 = p0.m000a81();
				return;
			case "\\sunhideused":
				this.f0006f4.p0001d5 = true;
				return;
			case "\\slocked":
				this.f0006f4.p0001d1 = true;
				return;
			case "\\spersonal":
				this.f0006f4.p000344 = true;
				return;
			case "\\scompose":
				this.f0006f4.p000342 = true;
				return;
			case "\\sreply":
				this.f0006f4.p000343 = true;
				return;
			case "\\styrsid":
				this.f0006f4.p00033f = p0.m000a81();
				return;
			}
			this.m001339(p0);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x000C07C4 File Offset: 0x000BE9C4
		private void m001339(c000389 p0)
		{
			if (this.f0013a4.m00001a(p0))
			{
				return;
			}
			if (this.f0013a5.m00001a(p0))
			{
				return;
			}
			this.f0013a8.m00001a(p0);
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x000C07F4 File Offset: 0x000BE9F4
		internal override void m000a4e(c000389 p0)
		{
			if (p0.p000281)
			{
				return;
			}
			string text = p0.m000a7a();
			string[] array = text.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			string[] array2 = new string[array.Length - 1];
			Array.Copy(array, 1, array2, 0, array2.Length);
			this.m00133b(array[0], array2);
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x000C0864 File Offset: 0x000BEA64
		private void m00133a(StyleType p0, int p1)
		{
			this.f001ec7 = p1;
			this.f0006f4 = Style.m000c57(p0);
			this.f0006f4.p0001d4 = 99;
			this.f001ec8 = new c0004c2(this.f0006f4);
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x000C0898 File Offset: 0x000BEA98
		private void m00133b(string p0, string[] p1)
		{
			c0004c4.m000c8e(p0, base.p00001f.Styles, false, this.f0006f4);
			base.p000275.m000c91(this.f001ec7, this.f0006f4.p0002ee);
			base.p00001f.Styles.m000c68(this.f0006f4, p1);
			this.f0006f4 = null;
			this.f001ec6.Add(this.f001ec8);
			this.f001ec8 = null;
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x000C0918 File Offset: 0x000BEB18
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f0013ff:
			case enum00039f.f001400:
			case enum00039f.f001401:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x000C0948 File Offset: 0x000BEB48
		c0001fe i00039d.p000600
		{
			get
			{
				return this.f0006f4.p00017e;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x000C0958 File Offset: 0x000BEB58
		c00028a i00039d.p000601
		{
			get
			{
				return this.f0006f4.p00017d;
			}
		}

		// Token: 0x04001E04 RID: 7684
		private readonly c0003a5 f0013a5;

		// Token: 0x04001E05 RID: 7685
		private readonly c0003a2 f0013a4;

		// Token: 0x04001E06 RID: 7686
		private readonly c000399 f0013a8;

		// Token: 0x04001E07 RID: 7687
		private readonly c0004c0 f001ec6;

		// Token: 0x04001E08 RID: 7688
		private int f001ec7;

		// Token: 0x04001E09 RID: 7689
		private Style f0006f4;

		// Token: 0x04001E0A RID: 7690
		private c0004c2 f001ec8;
	}
}
