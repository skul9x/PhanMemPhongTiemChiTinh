using System;
using System.IO;

namespace Aspose.Words.NS060
{
	// Token: 0x020004BE RID: 1214
	internal class c000535
	{
		// Token: 0x06002BD2 RID: 11218 RVA: 0x000FC3C4 File Offset: 0x000FA5C4
		internal c000535(StreamWriter streamWriter)
		{
			this.f001933 = streamWriter;
			this.f00193c = new byte[4152];
			this.f00193d = new char[78];
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000FC3F0 File Offset: 0x000FA5F0
		internal void m000dd8(Stream p0)
		{
			int num = p0.Read(this.f00193c, 0, 4096);
			if (num != 0)
			{
				this.f00193e = 0;
				bool flag = true;
				int num2 = 1;
				byte b = this.f00193c[0];
				for (;;)
				{
					for (int i = num2; i < num; i++)
					{
						byte b2 = this.f00193c[i];
						int num3 = 76 - this.f00193e;
						if (b > 32 && b != 61 && b < 127)
						{
							if (num3 <= 1 && b2 != 13)
							{
								this.m000ddd();
							}
							this.m000dd9(b);
						}
						else if (b == 13)
						{
							this.m000dd9(b);
						}
						else if (b == 10)
						{
							this.m000dd9(b);
							this.m00019d();
						}
						else if (b == 32 || b == 9)
						{
							if (b2 == 13)
							{
								if (num3 < 3)
								{
									this.m000ddd();
								}
								this.m000ddb(b);
							}
							else
							{
								switch (num3)
								{
								case 1:
									this.m000ddd();
									this.m000dd9(b);
									break;
								case 2:
									this.m000dd9(b);
									this.m000ddd();
									break;
								default:
									this.m000dd9(b);
									break;
								}
							}
						}
						else
						{
							if (num3 < 3 || (num3 == 3 && b2 != 13))
							{
								this.m000ddd();
							}
							this.m000ddb(b);
						}
						b = b2;
					}
					if (!flag)
					{
						break;
					}
					num2 = 0;
					num = p0.Read(this.f00193c, 0, 4096);
					if (num == 0)
					{
						flag = false;
						num = 1;
						this.f00193c[0] = 13;
					}
				}
				if (this.f00193e != 0)
				{
					this.m000ddc();
				}
			}
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000FC56C File Offset: 0x000FA76C
		private void m000dd9(byte p0)
		{
			this.f00193d[this.f00193e++] = (char)p0;
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000FC594 File Offset: 0x000FA794
		private static char m000dda(int p0)
		{
			p0 &= 15;
			return (char)((p0 < 10) ? (48 + p0) : (55 + p0));
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000FC5AC File Offset: 0x000FA7AC
		private void m000ddb(byte p0)
		{
			this.f00193d[this.f00193e++] = '=';
			this.f00193d[this.f00193e++] = c000535.m000dda(p0 >> 4);
			this.f00193d[this.f00193e++] = c000535.m000dda((int)p0);
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000FC614 File Offset: 0x000FA814
		private void m00019d()
		{
			this.f001933.Write(this.f00193d, 0, this.f00193e);
			this.f00193e = 0;
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000FC638 File Offset: 0x000FA838
		private void m000ddc()
		{
			this.f001933.WriteLine(this.f00193d, 0, this.f00193e);
			this.f00193e = 0;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000FC65C File Offset: 0x000FA85C
		private void m000ddd()
		{
			this.f00193d[this.f00193e++] = '=';
			this.m000ddc();
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000FC68C File Offset: 0x000FA88C
		internal void m000711(Stream p0)
		{
			int num = 0;
			int num2;
			while ((num2 = p0.Read(this.f00193c, num, 4096)) != 0)
			{
				int num3 = num + num2;
				int num4 = num3 / 57;
				if (num4 != 0)
				{
					int num5 = 0;
					int num6 = num4;
					while (--num6 >= 0)
					{
						int count = Convert.ToBase64CharArray(this.f00193c, num5, 57, this.f00193d, 0);
						this.f001933.WriteLine(this.f00193d, 0, count);
						num5 += 57;
					}
					num = num3 - num5;
					Array.Copy(this.f00193c, num5, this.f00193c, 0, num);
				}
				else
				{
					num = num3;
				}
			}
			if (num > 0)
			{
				int count2 = Convert.ToBase64CharArray(this.f00193c, 0, num, this.f00193d, 0);
				this.f001933.WriteLine(this.f00193d, 0, count2);
			}
		}

		// Token: 0x040023B8 RID: 9144
		private const int f001937 = 4096;

		// Token: 0x040023B9 RID: 9145
		private const int f001938 = 76;

		// Token: 0x040023BA RID: 9146
		private const int f001939 = 57;

		// Token: 0x040023BB RID: 9147
		private const int f00193a = 4152;

		// Token: 0x040023BC RID: 9148
		private const int f00193b = 78;

		// Token: 0x040023BD RID: 9149
		private readonly StreamWriter f001933;

		// Token: 0x040023BE RID: 9150
		private readonly byte[] f00193c;

		// Token: 0x040023BF RID: 9151
		private readonly char[] f00193d;

		// Token: 0x040023C0 RID: 9152
		private int f00193e;
	}
}
