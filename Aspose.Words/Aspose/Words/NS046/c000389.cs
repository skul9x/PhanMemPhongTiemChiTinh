using System;
using System.IO;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E1 RID: 993
	internal class c000389
	{
		// Token: 0x06002335 RID: 9013 RVA: 0x000BEF2C File Offset: 0x000BD12C
		internal c000389()
		{
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000BEF58 File Offset: 0x000BD158
		internal c000389(enum000381 tokenType)
		{
			this.f0013c2 = tokenType;
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x000BEFA4 File Offset: 0x000BD1A4
		internal enum000381 p00027e
		{
			get
			{
				return this.f0013c2;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x000BEFAC File Offset: 0x000BD1AC
		internal int p00001b
		{
			get
			{
				return (int)this.f0013c3.Length;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000BEFBC File Offset: 0x000BD1BC
		// (set) Token: 0x0600233B RID: 9019 RVA: 0x000BEFC4 File Offset: 0x000BD1C4
		internal int p00027f
		{
			get
			{
				return this.f0013c4;
			}
			set
			{
				this.f0013c4 = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000BEFD0 File Offset: 0x000BD1D0
		// (set) Token: 0x0600233D RID: 9021 RVA: 0x000BEFD8 File Offset: 0x000BD1D8
		internal byte[] p000280
		{
			get
			{
				return this.f0013ca;
			}
			set
			{
				this.f0013ca = value;
			}
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000BEFE4 File Offset: 0x000BD1E4
		internal void m0000c3(enum000381 p0)
		{
			this.f0013c2 = p0;
			this.f0013c3.SetLength(0L);
			this.f0013c4 = 0;
			this.f0013c6 = null;
			this.f0013c7 = false;
			this.f0013c8 = 0;
			this.f0013c9.Length = 0;
			this.f0013ca = null;
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000BF034 File Offset: 0x000BD234
		internal void m0000a5(int p0)
		{
			this.f0013c3.WriteByte((byte)p0);
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000BF044 File Offset: 0x000BD244
		internal string m000a76()
		{
			if (this.f0013c2 != enum000381.f0013b9)
			{
				return "";
			}
			if (this.f0013c6 != null)
			{
				return this.f0013c6;
			}
			this.f0013c3.Position = 0L;
			this.f0013c5.Length = 0;
			int num = (int)this.f0013c3.Length - this.f0013c4;
			for (int i = 0; i < num; i++)
			{
				this.f0013c5.Append((char)this.f0013c3.ReadByte());
			}
			this.f0013c6 = this.f0013c5.ToString();
			return this.f0013c6;
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x000BF0D8 File Offset: 0x000BD2D8
		internal byte[] m000a77()
		{
			string text = this.m000a80().Trim();
			int num = text.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				int num2 = c0003a8.m000adc(text[i * 2]);
				int num3 = c0003a8.m000adc(text[i * 2 + 1]);
				array[i] = (byte)(num2 << 4 | num3);
			}
			return array;
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x000BF13C File Offset: 0x000BD33C
		internal bool m000a78()
		{
			switch (this.f0013c4)
			{
			case 0:
				return true;
			case 1:
			{
				this.f0013c3.Position = this.f0013c3.Length - (long)this.f0013c4;
				int num = this.f0013c3.ReadByte();
				return num == 49;
			}
			default:
				return false;
			}
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x000BF194 File Offset: 0x000BD394
		internal enum000165 m000a79()
		{
			if (!this.m000a78())
			{
				return enum000165.f000723;
			}
			return enum000165.f000724;
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x000BF1A4 File Offset: 0x000BD3A4
		internal string m000a7a()
		{
			string text = this.m000a80();
			if (this.p000283)
			{
				return text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x000BF1D4 File Offset: 0x000BD3D4
		internal bool p000281
		{
			get
			{
				return this.m000a80() == ";";
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x000BF1E8 File Offset: 0x000BD3E8
		internal bool p000282
		{
			get
			{
				return this.f0013c2 == enum000381.f0013b9;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x000BF1F4 File Offset: 0x000BD3F4
		internal bool p000283
		{
			get
			{
				return this.m000a80().EndsWith(";");
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x000BF208 File Offset: 0x000BD408
		internal int p000284
		{
			get
			{
				return this.f0013c9.Length;
			}
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000BF218 File Offset: 0x000BD418
		internal void m000a7b(char p0)
		{
			this.m0000c3(enum000381.f0013bc);
			this.m000a7f(new char[]
			{
				p0
			});
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000BF240 File Offset: 0x000BD440
		internal void m000a7c(string p0)
		{
			this.m0000c3(enum000381.f0013b9);
			foreach (char c in p0)
			{
				this.f0013c3.WriteByte((byte)c);
			}
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000BF27C File Offset: 0x000BD47C
		internal void m000a7d(Encoding p0)
		{
			this.m000a7f(p0.GetChars(this.f0013c3.ToArray()));
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000BF298 File Offset: 0x000BD498
		internal void m000a7e(string p0)
		{
			this.f0013c9.Append(p0);
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x000BF2A8 File Offset: 0x000BD4A8
		private void m000a7f(char[] p0)
		{
			this.f0013c9.Length = 0;
			this.f0013c9.Append(p0);
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x000BF2C4 File Offset: 0x000BD4C4
		internal string m000a80()
		{
			return this.f0013c9.ToString();
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x000BF2D4 File Offset: 0x000BD4D4
		internal int m000a81()
		{
			if (this.f0013c7)
			{
				return this.f0013c8;
			}
			this.f0013c7 = true;
			this.f0013c8 = 0;
			if (this.f0013c4 == 0)
			{
				return this.f0013c8;
			}
			this.f0013c3.Position = this.f0013c3.Length - (long)this.f0013c4;
			int num = this.f0013c3.ReadByte();
			bool flag = num == 45;
			int num2;
			if (flag)
			{
				num2 = this.f0013c4 - 1;
			}
			else
			{
				num2 = this.f0013c4;
				this.f0013c3.Position = this.f0013c3.Position - 1L;
			}
			for (int i = num2 - 1; i >= 0; i--)
			{
				num = this.f0013c3.ReadByte();
				int num3 = num - 48;
				this.f0013c8 += num3 * c000389.f0013cb[i];
			}
			if (flag)
			{
				this.f0013c8 = -this.f0013c8;
			}
			return this.f0013c8;
		}

		// Token: 0x04001DE1 RID: 7649
		private enum000381 f0013c2;

		// Token: 0x04001DE2 RID: 7650
		private readonly MemoryStream f0013c3 = new MemoryStream();

		// Token: 0x04001DE3 RID: 7651
		private int f0013c4;

		// Token: 0x04001DE4 RID: 7652
		private readonly StringBuilder f0013c5 = new StringBuilder();

		// Token: 0x04001DE5 RID: 7653
		private string f0013c6;

		// Token: 0x04001DE6 RID: 7654
		private bool f0013c7;

		// Token: 0x04001DE7 RID: 7655
		private int f0013c8;

		// Token: 0x04001DE8 RID: 7656
		private readonly StringBuilder f0013c9 = new StringBuilder();

		// Token: 0x04001DE9 RID: 7657
		private byte[] f0013ca;

		// Token: 0x04001DEA RID: 7658
		private static readonly int[] f0013cb = new int[]
		{
			1,
			10,
			100,
			1000,
			10000,
			100000,
			1000000,
			10000000,
			100000000,
			1000000000
		};
	}
}
