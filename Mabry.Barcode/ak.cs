using System;
using System.Collections;
using System.Drawing;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200000C RID: 12
internal class ak
{
	// Token: 0x06000031 RID: 49 RVA: 0x00002B5C File Offset: 0x00001B5C
	public virtual bool a()
	{
		return true;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002B6C File Offset: 0x00001B6C
	public virtual string b(string A_0)
	{
		return A_0;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002B7C File Offset: 0x00001B7C
	public string c(string A_0)
	{
		if (A_0 == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < A_0.Length; i++)
		{
			if (this.d(A_0[i]))
			{
				text += A_0[i];
			}
		}
		return text;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002BE8 File Offset: 0x00001BE8
	public bool d(char A_0)
	{
		return A_0 >= '0' && A_0 <= '9';
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00002C0C File Offset: 0x00001C0C
	public bool c(char A_0)
	{
		return A_0 >= 'a' && A_0 <= 'z';
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002C30 File Offset: 0x00001C30
	public bool i(char A_0)
	{
		return A_0 >= '\0' && A_0 < ' ';
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002C50 File Offset: 0x00001C50
	public virtual short a(int A_0, z[] A_1)
	{
		if (A_1 != null && A_0 < A_1.Length)
		{
			if (A_0 >= 0)
			{
				if (A_1[A_0] == null)
				{
					return 0;
				}
				return A_1[A_0].a;
			}
		}
		return 0;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00002C90 File Offset: 0x00001C90
	public virtual int a(short A_0, z[] A_1)
	{
		if (A_1 == null)
		{
			return -1;
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			if (A_1[i] != null && A_0 == A_1[i].a)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00002CDC File Offset: 0x00001CDC
	public virtual int a(char A_0, z[] A_1)
	{
		return this.a((short)A_0, A_1);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00002CF4 File Offset: 0x00001CF4
	public virtual int e(char A_0)
	{
		return this.a((short)A_0, this.d);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002D10 File Offset: 0x00001D10
	public virtual bool b(short A_0, z[] A_1)
	{
		return this.a(A_0, A_1) != -1;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00002D2C File Offset: 0x00001D2C
	public virtual bool g(char A_0)
	{
		return this.e(A_0) != -1;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00002D48 File Offset: 0x00001D48
	public virtual bool b(char A_0, z[] A_1)
	{
		return this.a(A_0, A_1) != -1;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00002D64 File Offset: 0x00001D64
	public virtual string e(string A_0)
	{
		return this.b(A_0, this.e);
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00002D80 File Offset: 0x00001D80
	public virtual string b(string A_0, h[] A_1)
	{
		if (A_0 == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < A_0.Length; i++)
		{
			text += this.c(A_0[i], A_1);
		}
		return text;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00002DD4 File Offset: 0x00001DD4
	public virtual string f(char A_0)
	{
		return this.c(A_0, this.e);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002DF0 File Offset: 0x00001DF0
	public virtual string c(short A_0)
	{
		return this.c(A_0, this.e);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00002E0C File Offset: 0x00001E0C
	public virtual string c(char A_0, z[] A_1)
	{
		if (!this.b(A_0, A_1))
		{
			return A_0.ToString();
		}
		return A_1[this.a(A_0, A_1)].b;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002E40 File Offset: 0x00001E40
	public virtual string c(short A_0, z[] A_1)
	{
		if (!this.b(A_0, A_1))
		{
			return ((char)A_0).ToString();
		}
		return A_1[this.a(A_0, A_1)].b;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002E78 File Offset: 0x00001E78
	public virtual string a(short A_0, p[] A_1)
	{
		if (this.b(A_0, A_1))
		{
			return A_1[this.a(A_0, A_1)].b;
		}
		return "";
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00002EAC File Offset: 0x00001EAC
	public virtual string a(char A_0, p[] A_1)
	{
		return this.a((short)A_0, A_1);
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00002EC4 File Offset: 0x00001EC4
	public virtual string a(char A_0)
	{
		return this.a((short)A_0, this.d);
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00002EE0 File Offset: 0x00001EE0
	public virtual string a(short A_0)
	{
		return this.a(A_0, this.d);
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00002EFC File Offset: 0x00001EFC
	public virtual string b(short A_0)
	{
		this.a((char)A_0, this.d, this.m);
		return this.a(A_0);
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00002F24 File Offset: 0x00001F24
	public virtual string a(short A_0, ak.a A_1)
	{
		this.a((char)A_0, this.d, A_1);
		return this.a(A_0);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00002F48 File Offset: 0x00001F48
	public virtual string h(char A_0)
	{
		this.a(A_0, this.d, this.m);
		return this.a(A_0);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00002F70 File Offset: 0x00001F70
	public virtual string a(char A_0, ak.a A_1)
	{
		this.a(A_0, this.d, A_1);
		return this.a(A_0);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00002F94 File Offset: 0x00001F94
	public virtual string b(short A_0, p[] A_1)
	{
		this.a((char)A_0, this.d, this.m);
		return this.a(A_0, A_1);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00002FC0 File Offset: 0x00001FC0
	public virtual string a(short A_0, p[] A_1, ak.a A_2)
	{
		this.a((char)A_0, this.d, A_2);
		return this.a(A_0, A_1);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00002FE4 File Offset: 0x00001FE4
	public virtual string a(short A_0, h[] A_1)
	{
		return this.a(this.c(A_0, A_1), this.d, this.e, this.m);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00003014 File Offset: 0x00002014
	public virtual string a(short A_0, h[] A_1, ak.a A_2)
	{
		return this.a(this.c(A_0, A_1), this.d, A_1, A_2);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00003038 File Offset: 0x00002038
	public virtual string a(string A_0)
	{
		return this.a(A_0, this.d, this.e, this.m);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00003060 File Offset: 0x00002060
	public virtual string a(string A_0, ak.a A_1)
	{
		return this.a(A_0, this.d, this.e, A_1);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00003084 File Offset: 0x00002084
	public virtual string g(string A_0, p[] A_1)
	{
		return this.a(A_0, A_1, this.e, this.m);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000030A8 File Offset: 0x000020A8
	public virtual string a(string A_0, p[] A_1, ak.a A_2)
	{
		return this.a(A_0, A_1, this.e, A_2);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000030C4 File Offset: 0x000020C4
	public virtual string a(string A_0, h[] A_1)
	{
		return this.a(A_0, this.d, A_1, this.m);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x000030E8 File Offset: 0x000020E8
	public virtual string a(string A_0, h[] A_1, ak.a A_2)
	{
		return this.a(A_0, this.d, A_1, A_2);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00003104 File Offset: 0x00002104
	public virtual string a(string A_0, p[] A_1, h[] A_2)
	{
		return this.a(A_0, A_1, A_2, this.m);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00003120 File Offset: 0x00002120
	public virtual string a(string A_0, p[] A_1, h[] A_2, ak.a A_3)
	{
		if (A_0 != null)
		{
			if (!(A_0 == ""))
			{
				string text = this.b(A_0, A_2);
				string text2 = "";
				for (int i = 0; i < text.Length; i++)
				{
					text2 += this.a(text[i], A_1);
					this.a(text[i], A_1, A_3);
				}
				return text2;
			}
		}
		return "";
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000031A0 File Offset: 0x000021A0
	public void a(char A_0, p[] A_1, ak.a A_2)
	{
		if (this.b(A_0, A_1))
		{
			bool flag;
			switch (A_2)
			{
			case ak.a.b:
				flag = this.p;
				goto IL_B1;
			case ak.a.c:
				flag = this.q;
				goto IL_B1;
			}
			flag = true;
			IL_B1:
			if (flag)
			{
				if (A_0 >= ' ' && A_0 < '紀')
				{
					this.w += this.c(A_0, this.f);
					return;
				}
				if (this.b(A_0, this.f))
				{
					this.w += this.c(A_0, this.f);
				}
			}
		}
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00003268 File Offset: 0x00002268
	public void b()
	{
		this.k = new ArrayList();
		this.i = new ArrayList();
		this.j = new ArrayList();
		this.w = "";
		this.m = ak.a.a;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000032A8 File Offset: 0x000022A8
	public string a(int A_0, p[] A_1)
	{
		if (A_1 == null)
		{
			return "";
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			if (A_1[i] != null && A_0 == (int)A_1[i].a)
			{
				return ((char)A_1[i].a).ToString();
			}
		}
		return "";
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0000330C File Offset: 0x0000230C
	public Rectangle a(int A_0, Rectangle A_1, int A_2)
	{
		Rectangle rectangle = A_1;
		if (this.i != null)
		{
			if (this.i.Count != 0 || !this.o)
			{
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < this.i.Count; i++)
				{
					aa aa = (aa)this.i[i];
					if (A_0 >= aa.a && A_0 <= aa.b)
					{
						if (aa.c == aa.a.a)
						{
							if (aa.d > num)
							{
								num = aa.d;
							}
						}
						else if (aa.d > num2)
						{
							num2 = aa.d;
						}
					}
				}
				rectangle.Y += num * A_2 / 100;
				rectangle.Height -= (num + num2) * A_2 / 100;
				goto IL_88;
			}
		}
		switch (this.n)
		{
		case Barcode.TextAlignment.TopLeft:
		case Barcode.TextAlignment.TopCenter:
		case Barcode.TextAlignment.TopRight:
			rectangle.Y += A_2;
			rectangle.Height -= A_2;
			goto IL_88;
		}
		rectangle.Height -= A_2;
		IL_88:
		if (this.k != null)
		{
			this.k.Add(rectangle);
		}
		return rectangle;
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000034AC File Offset: 0x000024AC
	public virtual void a(Graphics A_0, Rectangle A_1, Brush A_2, int A_3)
	{
		A_0.FillRectangle(A_2, A_1.X, A_1.Y, A_3, A_1.Height);
		A_0.FillRectangle(A_2, A_1.X, A_1.Y, A_1.Width, A_3);
		A_0.FillRectangle(A_2, A_1.X + A_1.Width - A_3, A_1.Y, A_3, A_1.Height);
		A_0.FillRectangle(A_2, A_1.X, A_1.Y + A_1.Height - A_3, A_1.Width, A_3);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00003547 File Offset: 0x00002547
	public virtual void a(Graphics A_0, Rectangle A_1, Rectangle A_2, Brush A_3, float A_4)
	{
	}

	// Token: 0x0600005E RID: 94 RVA: 0x0000354C File Offset: 0x0000254C
	public void a(Graphics A_0, Rectangle A_1, Font A_2, Brush A_3)
	{
		if (this.j == null)
		{
			return;
		}
		if (this.w != null && this.j.Count == 0 && this.w.Length > 0 && this.o)
		{
			if (this.n == (Barcode.TextAlignment)0 || this.n == Barcode.TextAlignment.Standard)
			{
				this.j.Add(new r(0, this.k.Count - 1, Barcode.TextAlignment.BottomCenter, this.w));
			}
			else
			{
				this.j.Add(new r(0, this.k.Count - 1, this.n, this.w));
			}
		}
		int i = 0;
		while (i < this.j.Count)
		{
			r r = (r)this.j[i];
			StringFormat stringFormat = new StringFormat();
			Rectangle rectangle = default(Rectangle);
			Rectangle rectangle2 = (Rectangle)this.k[r.b];
			rectangle.X = rectangle2.X;
			rectangle2 = (Rectangle)this.k[r.c];
			int x = rectangle2.X;
			rectangle2 = (Rectangle)this.k[r.c];
			rectangle.Width = x + rectangle2.Width - rectangle.X;
			rectangle.Height = A_2.Height;
			if (rectangle.Right > A_1.Right)
			{
				rectangle.Width = A_1.Right - rectangle.X;
			}
			switch (r.d)
			{
			case Barcode.TextAlignment.BottomLeft:
			case Barcode.TextAlignment.BottomCenter:
			case Barcode.TextAlignment.BottomRight:
				rectangle2 = (Rectangle)this.k[r.b];
				rectangle.Y = rectangle2.Bottom;
				break;
			case Barcode.TextAlignment.TopLeft:
			case Barcode.TextAlignment.TopCenter:
			case Barcode.TextAlignment.TopRight:
				rectangle2 = (Rectangle)this.k[r.b];
				rectangle.Y = rectangle2.Top - A_2.Height;
				break;
			default:
				rectangle.Y = 0;
				break;
			}
			switch (r.d)
			{
			case Barcode.TextAlignment.BottomLeft:
			case Barcode.TextAlignment.TopLeft:
				goto IL_193;
			case Barcode.TextAlignment.BottomCenter:
			case Barcode.TextAlignment.TopCenter:
				stringFormat.Alignment = StringAlignment.Center;
				break;
			case Barcode.TextAlignment.BottomRight:
			case Barcode.TextAlignment.TopRight:
				stringFormat.Alignment = StringAlignment.Far;
				break;
			default:
				goto IL_193;
			}
			IL_B0:
			A_0.DrawString(r.a, A_2, A_3, rectangle, stringFormat);
			i++;
			continue;
			IL_193:
			stringFormat.Alignment = StringAlignment.Near;
			goto IL_B0;
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x0000383C File Offset: 0x0000283C
	public string b(int A_0)
	{
		return this.a(A_0, this.d);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00003858 File Offset: 0x00002858
	public short b(char A_0, p[] A_1)
	{
		if (A_1 == null)
		{
			return -1;
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			if (A_1[i] != null && A_0 == (char)A_1[i].a)
			{
				return A_1[i].a;
			}
		}
		return -1;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x000038AC File Offset: 0x000028AC
	public short b(char A_0)
	{
		return this.b(A_0, this.d);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x000038C8 File Offset: 0x000028C8
	private string a(string A_0, p[] A_1, int A_2)
	{
		if (A_0 == null)
		{
			return this.a(0, A_1);
		}
		int num = 0;
		for (int i = 0; i < A_0.Length; i++)
		{
			short num2 = this.b(A_0[i], A_1);
			if (num2 != -1)
			{
				num += (int)num2;
			}
		}
		if (A_2 <= 0)
		{
			num = 0;
		}
		else
		{
			num %= A_2;
		}
		return this.a((int)((short)num), A_1);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00003944 File Offset: 0x00002944
	private string f(string A_0, p[] A_1)
	{
		int num = 0;
		if (A_0 != null)
		{
			string text = "";
			int num2 = 2;
			num = 0;
			for (int i = A_0.Length - 1; i >= 0; i--)
			{
				short num3 = this.b(A_0[i], A_1);
				if (num3 != -1)
				{
					if (num2 == 2)
					{
						text = num3.ToString() + text;
					}
					else
					{
						num += (int)num3;
					}
					num2 = 3 - num2;
				}
			}
			if (text.Length > 0)
			{
				text = (Convert.ToInt32(text) * 2).ToString();
				for (int i = 0; i < text.Length; i++)
				{
					num += (int)Convert.ToInt16(text[i].ToString());
				}
			}
		}
		num = (10 - num % 10) % 10;
		return this.a((int)((short)num), A_1);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00003A3C File Offset: 0x00002A3C
	private string e(string A_0, p[] A_1)
	{
		string text = this.f(A_0, A_1);
		return text + this.f(A_0 + text, A_1);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00003A68 File Offset: 0x00002A68
	private string d(string A_0, p[] A_1)
	{
		string text = this.b(A_0, A_1);
		return text + this.f(A_0 + text, A_1);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00003A94 File Offset: 0x00002A94
	private string c(string A_0, p[] A_1)
	{
		int num = 0;
		if (A_0 != null)
		{
			int num2 = 2;
			for (int i = A_0.Length - 1; i >= 0; i--)
			{
				short num3 = this.b(A_0[i], A_1);
				if (num3 != -1)
				{
					num += (int)num3 * num2;
					num2 = 3 - num2;
				}
			}
		}
		num = (10 - num % 10) % 10;
		return this.a((int)((short)num), A_1);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00003B08 File Offset: 0x00002B08
	private string b(string A_0, p[] A_1)
	{
		int num = 0;
		if (A_0 != null)
		{
			int num2 = 7;
			for (int i = A_0.Length - 1; i >= 0; i--)
			{
				short num3 = this.b(A_0[i], A_1);
				if (num3 != -1)
				{
					num += (int)num3 * num2;
					if (num2 == 2)
					{
						num2 = 7;
					}
					else
					{
						num2--;
					}
				}
			}
		}
		num = (11 - num % 11) % 11 % 10;
		return this.a((int)((short)num), A_1);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00003B8C File Offset: 0x00002B8C
	private string a(string A_0, p[] A_1)
	{
		if (A_0 == null)
		{
			return this.a(0, A_1);
		}
		int num = 3;
		int num2 = 0;
		for (int i = A_0.Length - 1; i >= 0; i--)
		{
			short num3 = this.b(A_0[i], A_1);
			if (num3 != -1)
			{
				num2 += (int)num3 * num;
				num = 4 - num;
			}
		}
		num2 = (10 - num2 % 10) % 10;
		return this.a((int)((short)num2), A_1);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00003C08 File Offset: 0x00002C08
	private string a(string A_0, Barcode.ChecksumStyles A_1, p[] A_2)
	{
		string text = this.e(A_0);
		Barcode.ChecksumStyles checksumStyles;
		if (A_1 == Barcode.ChecksumStyles.Standard)
		{
			checksumStyles = this.g;
		}
		else
		{
			checksumStyles = A_1;
		}
		string str;
		switch (checksumStyles)
		{
		case Barcode.ChecksumStyles.UPC:
			str = this.a(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD10:
			str = this.c(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.AlternateMOD10:
			str = this.f(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.DualMOD10:
			str = this.e(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD11:
			str = this.c(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD11MOD10:
			str = this.e(text, A_2);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD16:
			str = this.a(text, A_2, 16);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD43:
			str = this.a(text, A_2, 43);
			goto IL_D9;
		case Barcode.ChecksumStyles.MOD127:
			str = this.a(text, A_2, 127);
			goto IL_D9;
		}
		str = "";
		IL_D9:
		return text + str;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00003CF8 File Offset: 0x00002CF8
	public virtual string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		return this.a(A_0, A_1, this.d);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00003D14 File Offset: 0x00002D14
	public string d(string A_0)
	{
		string text;
		if (A_0 == null)
		{
			text = "";
		}
		else
		{
			text = A_0;
		}
		int num = 0;
		if (text.Length >= 1)
		{
			num += (int)this.b(text[0]);
		}
		for (int i = 1; i < text.Length; i++)
		{
			int num2 = (int)this.b(text[i]);
			if (num2 != -1)
			{
				num += num2 * i;
			}
		}
		return text + this.b(num % 103);
	}

	// Token: 0x0400004C RID: 76
	public const short a = 32767;

	// Token: 0x0400004D RID: 77
	public const short b = 32766;

	// Token: 0x0400004E RID: 78
	public const short c = 32765;

	// Token: 0x0400004F RID: 79
	public p[] d;

	// Token: 0x04000050 RID: 80
	public h[] e;

	// Token: 0x04000051 RID: 81
	public l[] f;

	// Token: 0x04000052 RID: 82
	public Barcode.ChecksumStyles g = Barcode.ChecksumStyles.None;

	// Token: 0x04000053 RID: 83
	public string h = "";

	// Token: 0x04000054 RID: 84
	public ArrayList i;

	// Token: 0x04000055 RID: 85
	public ArrayList j;

	// Token: 0x04000056 RID: 86
	public ArrayList k;

	// Token: 0x04000057 RID: 87
	public y l = new x();

	// Token: 0x04000058 RID: 88
	public ak.a m = ak.a.a;

	// Token: 0x04000059 RID: 89
	public Barcode.TextAlignment n;

	// Token: 0x0400005A RID: 90
	public bool o = true;

	// Token: 0x0400005B RID: 91
	public bool p = true;

	// Token: 0x0400005C RID: 92
	public bool q = true;

	// Token: 0x0400005D RID: 93
	public int r;

	// Token: 0x0400005E RID: 94
	public int s;

	// Token: 0x0400005F RID: 95
	public bool t = false;

	// Token: 0x04000060 RID: 96
	public float u = 2f;

	// Token: 0x04000061 RID: 97
	public int v = 0;

	// Token: 0x04000062 RID: 98
	public string w;

	// Token: 0x0200000D RID: 13
	public enum a
	{
		// Token: 0x04000064 RID: 100
		a,
		// Token: 0x04000065 RID: 101
		b,
		// Token: 0x04000066 RID: 102
		c
	}
}
