using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000010 RID: 16
internal class g : ak
{
	// Token: 0x06000072 RID: 114 RVA: 0x00004234 File Offset: 0x00003234
	public g()
	{
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "Code 128";
		this.u = 2f;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00004288 File Offset: 0x00003288
	private new int a(string A_0, int A_1)
	{
		if (A_0 != null)
		{
			if (A_1 >= 0)
			{
				int num = 0;
				while (A_1 < A_0.Length)
				{
					if (!base.d(A_0[A_1]))
					{
						return num;
					}
					num++;
					A_1++;
				}
				return num;
			}
		}
		return 0;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000042E0 File Offset: 0x000032E0
	private new p[] a(int A_0)
	{
		switch (A_0)
		{
		case 133:
			if (this.m == null)
			{
				return null;
			}
			return this.m.d;
		case 134:
			return this.n.d;
		case 135:
			return this.o.d;
		default:
			if (this.m == null)
			{
				return null;
			}
			return this.m.d;
		}
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000435C File Offset: 0x0000335C
	private new string a(short A_0, int A_1, ref int A_2, ref int A_3)
	{
		p[] a_ = this.a(A_1);
		int num = this.a(A_0, a_);
		if (num == -1)
		{
			return "";
		}
		if (A_2 == 0)
		{
			A_3 += num;
		}
		else
		{
			A_3 += num * A_2;
		}
		A_2++;
		A_3 %= 103;
		return base.a(A_0, a_);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x000043C4 File Offset: 0x000033C4
	private new string a(char A_0, int A_1, ref int A_2, ref int A_3)
	{
		return this.a((short)A_0, A_1, ref A_2, ref A_3);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x000043E0 File Offset: 0x000033E0
	public override string a(string A_0)
	{
		return this.a(A_0, false);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000043F8 File Offset: 0x000033F8
	protected new string a(string A_0, bool A_1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 133;
		char c = '\0';
		string str = "";
		this.w = "";
		string text;
		if (A_0 == null)
		{
			text = "";
		}
		else
		{
			text = A_0;
		}
		if (text.Length >= 2 && base.d(text[0]) && base.d(text[1]))
		{
			if (text.Length < 4)
			{
				c = '\u008a';
				num3 = 135;
			}
			else if (base.d(text[2]) && base.d(text[3]))
			{
				c = '\u008a';
				num3 = 135;
			}
		}
		if (c == '\0')
		{
			num3 = 134;
			c = '\u0089';
			for (int i = 0; i < text.Length; i++)
			{
				if (base.c(text[i]))
				{
					c = '\u0089';
					num3 = 134;
					break;
				}
				if (base.i(text[i]))
				{
					c = '\u0088';
					num3 = 133;
					break;
				}
			}
		}
		str += this.a(c, num3, ref num, ref num2);
		if (A_1)
		{
			str += this.a('\u0080', num3, ref num, ref num2);
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (base.i(text[i]))
			{
				if (num3 == 135)
				{
					str += this.a('\u0084', num3, ref num, ref num2);
				}
				str += this.a(text[i], num3, ref num, ref num2);
			}
			else
			{
				int num4 = this.a(text, i);
				if (num4 >= 2)
				{
					if (num3 == 135)
					{
						goto IL_20F;
					}
				}
				if (num4 != 4)
				{
					if (num4 < 6)
					{
						if (num3 == 134 && base.i(text[i]))
						{
							int num5 = 132;
							int j = i + 1;
							while (j < text.Length)
							{
								if (base.i(text[j]))
								{
									num5 = 133;
								}
								else if (!base.c(text[j]))
								{
									j++;
									continue;
								}
								IL_586:
								if (num5 == 132)
								{
									str += this.a('\u0084', num3, ref num, ref num2);
									str += this.a(text[i], 133, ref num, ref num2);
									this.w += text[i];
									goto IL_38F;
								}
								str += this.a('\u0085', num3, ref num, ref num2);
								num3 = 133;
								str += this.a(text[i], num3, ref num, ref num2);
								this.w += text[i];
								goto IL_38F;
							}
							goto IL_586;
						}
						if (num3 == 133 && base.c(text[i]))
						{
							int num5 = 132;
							int j = i + 1;
							while (j < text.Length)
							{
								if (base.c(text[j]))
								{
									num5 = 134;
								}
								else if (!base.i(text[j]))
								{
									j++;
									continue;
								}
								IL_5AC:
								if (num5 == 132)
								{
									str += this.a('\u0084', num3, ref num, ref num2);
									str += this.a(text[i], 134, ref num, ref num2);
									this.w += text[i];
									goto IL_38F;
								}
								str += this.a('\u0086', num3, ref num, ref num2);
								num3 = 134;
								str += this.a(text[i], num3, ref num, ref num2);
								this.w += text[i];
								goto IL_38F;
							}
							goto IL_5AC;
						}
						if (num3 == 135)
						{
							int num5 = 134;
							int j = i;
							while (j < text.Length)
							{
								if (base.i(text[j]))
								{
									num5 = 133;
								}
								else
								{
									if (!base.c(text[j]))
									{
										j++;
										continue;
									}
									num5 = 134;
								}
								IL_145:
								if (num5 == 133)
								{
									str += this.a('\u0085', num3, ref num, ref num2);
									num3 = 133;
								}
								else
								{
									str += this.a('\u0086', num3, ref num, ref num2);
									num3 = 134;
								}
								str += this.a(text[i], num3, ref num, ref num2);
								this.w += text[i];
								goto IL_38F;
							}
							goto IL_145;
						}
						str += this.a(text[i], num3, ref num, ref num2);
						this.w += text[i];
						goto IL_38F;
					}
				}
				IL_20F:
				if (num3 != 135)
				{
					if (num4 % 2 == 1)
					{
						str += this.a(text[i], num3, ref num, ref num2);
						i++;
					}
					str += this.a('\u0087', num3, ref num, ref num2);
				}
				num3 = 135;
				str += this.a((short)('\n' * (text[i] - '0') + (text[i + 1] - '0')), num3, ref num, ref num2);
				this.w += text[i];
				this.w += text[i + 1];
				i++;
			}
			IL_38F:;
		}
		if (this.a(num3) != null && this.a(num3)[num2] != null)
		{
			str += this.a(this.a(num3)[num2].a, num3, ref num, ref num2);
		}
		return str + this.a('\u008b', num3, ref num, ref num2);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00004BC4 File Offset: 0x00003BC4
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		return A_0;
	}

	// Token: 0x04000069 RID: 105
	public new const char a = '\u0080';

	// Token: 0x0400006A RID: 106
	public new const char b = '\u0081';

	// Token: 0x0400006B RID: 107
	public new const char c = '\u0082';

	// Token: 0x0400006C RID: 108
	public new const char d = '\u0083';

	// Token: 0x0400006D RID: 109
	public new const char e = '\u0084';

	// Token: 0x0400006E RID: 110
	public new const char f = '\u0085';

	// Token: 0x0400006F RID: 111
	public new const char g = '\u0086';

	// Token: 0x04000070 RID: 112
	public new const char h = '\u0087';

	// Token: 0x04000071 RID: 113
	public new const char i = '\u0088';

	// Token: 0x04000072 RID: 114
	public new const char j = '\u0089';

	// Token: 0x04000073 RID: 115
	public new const char k = '\u008a';

	// Token: 0x04000074 RID: 116
	public new const char l = '\u008b';

	// Token: 0x04000075 RID: 117
	private new af m = new af();

	// Token: 0x04000076 RID: 118
	private new ag n = new ag();

	// Token: 0x04000077 RID: 119
	private new ah o = new ah();
}
