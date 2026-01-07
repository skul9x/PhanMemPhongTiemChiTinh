using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002A6 RID: 678
	internal class c000080
	{
		// Token: 0x06001745 RID: 5957 RVA: 0x000659BC File Offset: 0x00063BBC
		internal c000080(ShapeBase shape, c000367 builder, i0001a4 context)
		{
			this.f00012d = builder;
			this.f00012c = shape;
			this.f000129 = context;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x000659DC File Offset: 0x00063BDC
		internal void m000131(int p0, object p1)
		{
			if (p0 <= 285)
			{
				switch (p0)
				{
				case 256:
					this.f0001b6 = c0002a1.m00088b(p1);
					return;
				case 257:
					this.f0001b7 = c0002a1.m00088b(p1);
					return;
				case 258:
					this.f0001b8 = c0002a1.m00088b(p1);
					return;
				case 259:
					this.f0001b9 = c0002a1.m00088b(p1);
					return;
				case 260:
				case 261:
				case 262:
				case 267:
				case 269:
				case 270:
					break;
				case 263:
					this.f0001ba = c000183.m0004ec((Color)p1);
					break;
				case 264:
					this.f0001bb = c0002a1.m00088b(p1);
					return;
				case 265:
					this.f0001bc = c0002a1.m00088b(p1);
					return;
				case 266:
					this.f0001bd = c0002a1.m00088b(p1);
					return;
				case 268:
				{
					Color color = Color.FromArgb((int)p1);
					this.f0001be = c000183.m0004ec(Color.FromArgb(239, (int)color.B, (int)color.G, (int)color.R));
					return;
				}
				default:
					switch (p0)
					{
					case 282:
					case 283:
					case 284:
					case 285:
						break;
					default:
						return;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case 313:
					this.f0001bf = c0002a1.m00088c(p1);
					return;
				case 314:
				case 315:
					break;
				case 316:
					this.f0001c0 = c0002a1.m00088c(p1);
					return;
				case 317:
					this.f0001c1 = c0002a1.m00088c(p1, false);
					return;
				case 318:
					this.f0001c2 = c0002a1.m00088c(p1, false);
					return;
				case 319:
					this.f0001c3 = c0002a1.m00088c(p1);
					return;
				default:
					switch (p0)
					{
					case 4102:
						this.f000174 = (byte[])p1;
						return;
					case 4103:
						this.f0001b4 = (string)p1;
						return;
					case 4104:
						this.f0001b5 = (string)p1;
						return;
					default:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00065BA8 File Offset: 0x00063DA8
		internal void m000006()
		{
			if (this.f000174 == null && this.f0001b5 == null && this.f0001be == null)
			{
				return;
			}
			this.f00012d.m000708("v:imagedata");
			this.f00012d.m000a3a(this.f000129.p00012d, this.f000175);
			if (this.f000174 != null && this.f0001b5 != this.f000175)
			{
				this.f00012d.m000a3a(this.f000129.p00012e, this.f0001b5);
			}
			this.f00012d.m000710("o:title", this.f0001b4);
			this.f00012d.m000a3a("croptop", this.f0001b6);
			this.f00012d.m000a3a("cropbottom", this.f0001b7);
			this.f00012d.m000a3a("cropleft", this.f0001b8);
			this.f00012d.m000a3a("cropright", this.f0001b9);
			this.f00012d.m000a3a("chromakey", this.f0001ba);
			this.f00012d.m000a3a("gain", this.f0001bb);
			this.f00012d.m000a3a("blacklevel", this.f0001bc);
			this.f00012d.m000a3a("gamma", this.f0001bd);
			this.f00012d.m000a3a("grayscale", this.f0001c1);
			this.f00012d.m000a3a("bilevel", this.f0001c2);
			this.f00012d.m000a3a("embosscolor", this.f0001be);
			this.f00012d.m000709();
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00065D44 File Offset: 0x00063F44
		internal byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x00065D4C File Offset: 0x00063F4C
		// (set) Token: 0x0600174A RID: 5962 RVA: 0x00065D54 File Offset: 0x00063F54
		internal string p00003e
		{
			get
			{
				return this.f000175;
			}
			set
			{
				this.f000175 = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00065D60 File Offset: 0x00063F60
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x00065D68 File Offset: 0x00063F68
		internal string p000040
		{
			get
			{
				return this.f0001b5;
			}
			set
			{
				this.f0001b5 = value;
			}
		}

		// Token: 0x0400166D RID: 5741
		private readonly c000367 f00012d;

		// Token: 0x0400166E RID: 5742
		private readonly ShapeBase f00012c;

		// Token: 0x0400166F RID: 5743
		private readonly i0001a4 f000129;

		// Token: 0x04001670 RID: 5744
		private byte[] f000174;

		// Token: 0x04001671 RID: 5745
		private string f000175;

		// Token: 0x04001672 RID: 5746
		private string f0001b4;

		// Token: 0x04001673 RID: 5747
		private string f0001b5;

		// Token: 0x04001674 RID: 5748
		private string f0001b6;

		// Token: 0x04001675 RID: 5749
		private string f0001b7;

		// Token: 0x04001676 RID: 5750
		private string f0001b8;

		// Token: 0x04001677 RID: 5751
		private string f0001b9;

		// Token: 0x04001678 RID: 5752
		private string f0001ba;

		// Token: 0x04001679 RID: 5753
		private string f0001bb;

		// Token: 0x0400167A RID: 5754
		private string f0001bc;

		// Token: 0x0400167B RID: 5755
		private string f0001bd;

		// Token: 0x0400167C RID: 5756
		private string f0001be;

		// Token: 0x0400167D RID: 5757
		private string f0001bf;

		// Token: 0x0400167E RID: 5758
		private string f0001c0;

		// Token: 0x0400167F RID: 5759
		private string f0001c1;

		// Token: 0x04001680 RID: 5760
		private string f0001c2;

		// Token: 0x04001681 RID: 5761
		private string f0001c3;
	}
}
