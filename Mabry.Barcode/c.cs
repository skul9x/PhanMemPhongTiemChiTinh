using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200002F RID: 47
internal class c : ak
{
	// Token: 0x060000C3 RID: 195 RVA: 0x0000B260 File Offset: 0x0000A260
	public override bool a()
	{
		return !this.o;
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0000B278 File Offset: 0x0000A278
	public c()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "UPC A";
		this.u = 2f;
		this.t = true;
		this.v = 11;
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x0000B62C File Offset: 0x0000A62C
	private new string a(string A_0, string A_1, string A_2)
	{
		if (A_1 != null)
		{
			if (A_2 != null)
			{
				string text = A_0;
				if (!this.o)
				{
					text += "07";
				}
				int length = text.Length;
				text += base.b(short.MaxValue, this.d);
				for (int i = 0; i < A_1.Length; i++)
				{
					if (i >= A_2.Length)
					{
						break;
					}
					if (i > 0)
					{
						text += base.b(32765, this.d);
					}
					if (A_2[i] == 'O')
					{
						text += base.b((short)A_1[i], this.a);
					}
					else
					{
						text += base.b((short)A_1[i], this.c);
					}
				}
				if (this.o)
				{
					this.j.Add(new r(length, text.Length - 1, Barcode.TextAlignment.TopRight, A_1));
					this.j.Add(new r(text.Length, text.Length + 1, Barcode.TextAlignment.TopLeft, ">"));
					text += "09";
					this.i.Add(new aa(length, text.Length, aa.a.a, 100));
				}
				return text;
			}
		}
		return A_0;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000B7B0 File Offset: 0x0000A7B0
	public override string a(string A_0)
	{
		int i;
		if (A_0 == null)
		{
			i = -1;
		}
		else
		{
			i = A_0.IndexOf('|');
		}
		string text;
		string text2;
		if (i == -1)
		{
			text = base.c(A_0);
			text2 = "";
		}
		else
		{
			text = base.c(A_0.Substring(0, i));
			text2 = base.c(A_0.Substring(i + 1));
		}
		if (text.Length < 12)
		{
			return "";
		}
		string text3 = "";
		int length = text3.Length;
		if (this.o)
		{
			text3 += "09";
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 100));
			this.j.Add(new r(length, text3.Length - 1, Barcode.TextAlignment.BottomLeft, text.Substring(0, 1)));
		}
		length = text3.Length;
		text3 += base.b(short.MaxValue, this.a);
		text3 += base.g(text.Substring(0, 1), this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 50));
			length = text3.Length;
		}
		text3 += base.g(text.Substring(1, 5), this.a);
		if (this.o)
		{
			this.j.Add(new r(length, text3.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(1, 5)));
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 100));
			length = text3.Length;
		}
		text3 += base.b(32765, this.b);
		if (this.o)
		{
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 50));
			length = text3.Length;
		}
		text3 += base.g(text.Substring(6, 5), this.b);
		if (this.o)
		{
			this.j.Add(new r(length, text3.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(6, 5)));
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 100));
			length = text3.Length;
		}
		text3 += base.g(text.Substring(11, 1), this.b);
		text3 += base.b(32766, this.b);
		if (this.o)
		{
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 50));
			length = text3.Length;
			text3 += "07";
			this.j.Add(new r(length, text3.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(11, 1)));
			this.i.Add(new aa(length, text3.Length - 1, aa.a.b, 100));
		}
		int length2 = text2.Length;
		switch (length2)
		{
		case 0:
			return text3;
		case 1:
			break;
		case 2:
			i = (int)(Convert.ToInt16(text2) % 4);
			return this.a(text3, text2, this.e[i]);
		default:
			if (length2 != 5)
			{
			}
			break;
		}
		int num = 0;
		for (i = 0; i < text2.Length; i++)
		{
			if (i % 2 == 0)
			{
				num += (int)(Convert.ToInt16(text2[i].ToString()) * 3);
			}
			else
			{
				num += (int)(Convert.ToInt16(text2[i].ToString()) * 9);
			}
		}
		text3 = this.a(text3, text2, this.f[num % 10]);
		return text3;
	}

	// Token: 0x040000A5 RID: 165
	private new p[] a = new p[]
	{
		new p('0', "032110", 0),
		new p('1', "022210", 1),
		new p('2', "021220", 2),
		new p('3', "014110", 3),
		new p('4', "011320", 4),
		new p('5', "012310", 5),
		new p('6', "011140", 6),
		new p('7', "013120", 7),
		new p('8', "012130", 8),
		new p('9', "031120", 9),
		new p(short.MaxValue, "1110"),
		new p(32766, "1110"),
		new p(32765, "011111")
	};

	// Token: 0x040000A6 RID: 166
	private new p[] b = new p[]
	{
		new p('0', "3211"),
		new p('1', "2221"),
		new p('2', "2122"),
		new p('3', "1411"),
		new p('4', "1132"),
		new p('5', "1231"),
		new p('6', "1114"),
		new p('7', "1312"),
		new p('8', "1213"),
		new p('9', "3112"),
		new p(short.MaxValue, "1110"),
		new p(32766, "1110"),
		new p(32765, "011111")
	};

	// Token: 0x040000A7 RID: 167
	private new p[] c = new p[]
	{
		new p('0', "011230"),
		new p('1', "012220"),
		new p('2', "022120"),
		new p('3', "011410"),
		new p('4', "023110"),
		new p('5', "013210"),
		new p('6', "041110"),
		new p('7', "021310"),
		new p('8', "031210"),
		new p('9', "021130"),
		new p(short.MaxValue, "1110"),
		new p(32766, "1110"),
		new p(32765, "011111")
	};

	// Token: 0x040000A8 RID: 168
	private new p[] d = new p[]
	{
		new p(short.MaxValue, "021120"),
		new p(32765, "0110")
	};

	// Token: 0x040000A9 RID: 169
	private new string[] e = new string[]
	{
		"OO",
		"OE",
		"EO",
		"EE"
	};

	// Token: 0x040000AA RID: 170
	private new string[] f = new string[]
	{
		"EEOOO",
		"EOEOO",
		"EOOEO",
		"EOOOE",
		"OEEOO",
		"OOEEO",
		"OOOEE",
		"OEOEO",
		"OEOOE",
		"OOEOE"
	};
}
