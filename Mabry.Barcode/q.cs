using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000030 RID: 48
internal class q : ak
{
	// Token: 0x060000C7 RID: 199 RVA: 0x0000BBFC File Offset: 0x0000ABFC
	public override bool a()
	{
		return !this.o;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000BC14 File Offset: 0x0000AC14
	public q()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.None;
		this.h = "UPC E";
		this.u = 2f;
		this.t = true;
		this.v = 11;
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0000BF24 File Offset: 0x0000AF24
	private new string b(string A_0, string A_1, string A_2, p[] A_3)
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
		int length = text.Length;
		text += base.b(short.MaxValue, A_3);
		if (this.o)
		{
			this.i.Add(new aa(length, text.Length - 1, aa.a.b, 50));
			length = text.Length;
		}
		if (A_1 != null && A_2 != null)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				if (i >= A_2.Length)
				{
					break;
				}
				if (i > 0)
				{
					text += base.b(32765, A_3);
				}
				if (A_2[i] == 'O')
				{
					text += base.b((short)A_1[i], this.a);
				}
				else
				{
					text += base.b((short)A_1[i], this.b);
				}
			}
		}
		if (this.o)
		{
			this.j.Add(new r(length, text.Length + 1, Barcode.TextAlignment.BottomCenter, A_1));
			this.i.Add(new aa(length, text.Length - 1, aa.a.b, 100));
			length = text.Length;
		}
		text += base.b(32766, A_3);
		if (this.o)
		{
			this.i.Add(new aa(length, text.Length - 1, aa.a.b, 50));
		}
		return text;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x0000C0EC File Offset: 0x0000B0EC
	private new string a(string A_0, string A_1, string A_2, p[] A_3)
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
		int length = text.Length;
		if (!this.o)
		{
			text += "07";
		}
		text += base.b(short.MaxValue, A_3);
		if (A_1 != null && A_2 != null)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				if (i >= A_2.Length)
				{
					break;
				}
				if (i > 0)
				{
					text += base.b(32765, A_3);
				}
				if (A_2[i] == 'O')
				{
					text += base.b((short)A_1[i], this.a);
				}
				else
				{
					text += base.b((short)A_1[i], this.b);
				}
			}
			text += base.b(32766, A_3);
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

	// Token: 0x060000CB RID: 203 RVA: 0x0000C2A0 File Offset: 0x0000B2A0
	public override string a(string A_0)
	{
		int i = A_0.IndexOf('|');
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
		if (text.Length < 6)
		{
			return "";
		}
		if (text.Length >= 6 && text.Length < 11)
		{
			if (text[5] != '0' && text[5] != '1')
			{
				if (text[5] != '2')
				{
					if (text[5] == '3')
					{
						text = "0" + text.Substring(0, 3) + "00000" + text.Substring(3, 2);
						goto IL_269;
					}
					if (text[5] == '4')
					{
						text = "0" + text.Substring(0, 4) + "00000" + text.Substring(4, 1);
						goto IL_269;
					}
					text = "0" + text.Substring(0, 5) + "0000" + text.Substring(5, 1);
					goto IL_269;
				}
			}
			text = string.Concat(new string[]
			{
				"0",
				text.Substring(0, 2),
				text.Substring(5, 1),
				"0000",
				text.Substring(2, 3)
			});
		}
		IL_269:
		if (text.Length > 11)
		{
			text = text.Substring(0, 11);
		}
		if (text.Length != 11)
		{
			return "";
		}
		int num = 0;
		int num2 = 3;
		for (i = text.Length - 1; i >= 0; i--)
		{
			num += (int)Convert.ToInt16(text[i].ToString()) * num2;
			num2 = 4 - num2;
		}
		num = (10 - num % 10) % 10;
		if (text.Substring(3, 2) == "00")
		{
			if (text[3] != '0' && text[3] != '1')
			{
				if (text[3] != '2')
				{
					text = text.Substring(1, 3) + text.Substring(9, 2) + "3";
					goto IL_4F1;
				}
			}
			text = text.Substring(1, 2) + text.Substring(8, 3) + text.Substring(3, 1);
		}
		else if (text.Substring(4, 1) == "0")
		{
			text = text.Substring(1, 4) + text.Substring(10, 1) + "4";
		}
		else
		{
			text = text.Substring(1, 5) + text.Substring(10, 1);
		}
		IL_4F1:
		if (text.Length != 6)
		{
			return "";
		}
		string text3;
		if (!this.o)
		{
			text3 = "";
		}
		else
		{
			text3 = "09";
			this.j.Add(new r(0, 1, Barcode.TextAlignment.BottomLeft, "0"));
			this.i.Add(new aa(0, 1, aa.a.b, 100));
		}
		text3 = this.b(text3, text, this.f[num], this.a);
		if (this.o)
		{
			this.j.Add(new r(text3.Length, text3.Length + 1, Barcode.TextAlignment.BottomRight, num.ToString()));
			this.i.Add(new aa(text3.Length, text3.Length + 1, aa.a.b, 100));
			text3 += "07";
		}
		int length = text2.Length;
		if (length != 2)
		{
			if (length != 5)
			{
			}
			int num3 = 0;
			for (i = 0; i < text2.Length; i++)
			{
				if (i % 2 == 0)
				{
					num3 += (int)(Convert.ToInt16(text2[i].ToString()) * 3);
				}
				else
				{
					num3 += (int)(Convert.ToInt16(text2[i].ToString()) * 9);
				}
			}
			text3 = this.a(text3, text2, this.e[num3 % 10], this.c);
		}
		else
		{
			i = (int)(Convert.ToInt16(text2) % 4);
			text3 = this.a(text3, text2, this.d[i], this.c);
		}
		return text3;
	}

	// Token: 0x040000AB RID: 171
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
		new p(32766, "01111110")
	};

	// Token: 0x040000AC RID: 172
	private new p[] b = new p[]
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
		new p(32766, "01111110")
	};

	// Token: 0x040000AD RID: 173
	private new p[] c = new p[]
	{
		new p(short.MaxValue, "021120"),
		new p(32765, "0110")
	};

	// Token: 0x040000AE RID: 174
	private new string[] d = new string[]
	{
		"OO",
		"OE",
		"EO",
		"EE"
	};

	// Token: 0x040000AF RID: 175
	private new string[] e = new string[]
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

	// Token: 0x040000B0 RID: 176
	private new string[] f = new string[]
	{
		"EEEOOO",
		"EEOEOO",
		"EEOOEO",
		"EEOOOE",
		"EOEEOO",
		"EOOEEO",
		"EOOOEE",
		"EOEOEO",
		"EOEOOE",
		"EOOEOE"
	};
}
