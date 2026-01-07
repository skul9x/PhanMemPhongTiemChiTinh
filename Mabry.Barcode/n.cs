using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200001D RID: 29
internal class n : ak
{
	// Token: 0x0600009A RID: 154 RVA: 0x00008508 File Offset: 0x00007508
	public n()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "EAN-13";
		this.u = 2f;
		this.v = 12;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00008854 File Offset: 0x00007854
	private new string a(string A_0, string A_1)
	{
		string text = "";
		if (A_0 != null && A_1 != null)
		{
			for (int i = 0; i < A_0.Length; i++)
			{
				if (i >= A_1.Length)
				{
					break;
				}
				if (A_1[i] == 'A')
				{
					text += base.b((short)A_0[i], this.a);
				}
				else
				{
					text += base.b((short)A_0[i], this.b);
				}
			}
		}
		return text;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000088F4 File Offset: 0x000078F4
	public override string a(string A_0)
	{
		string text = base.c(A_0);
		if (text.Length < 13)
		{
			return "";
		}
		string text2 = "";
		int length = text2.Length;
		if (this.o)
		{
			text2 += "09";
			this.j.Add(new r(length, text2.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(0, 1)));
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 100));
			length = text2.Length;
		}
		text2 += base.b(short.MaxValue, this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 50));
			length = text2.Length;
		}
		int num = (int)Convert.ToInt16(text[0].ToString());
		text2 += this.a(text.Substring(1, 6), this.d[num]);
		if (this.o)
		{
			this.j.Add(new r(length, text2.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(1, 6)));
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 100));
			length = text2.Length;
		}
		text2 += base.b(32765, this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 50));
			length = text2.Length;
		}
		text2 += base.g(text.Substring(7, 6), this.c);
		if (this.o)
		{
			this.j.Add(new r(length, text2.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(7, 6)));
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 100));
			length = text2.Length;
		}
		text2 += base.b(32766, this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 50));
		}
		return text2;
	}

	// Token: 0x04000088 RID: 136
	public new p[] a = new p[]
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

	// Token: 0x04000089 RID: 137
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
		new p(32766, "1110"),
		new p(32765, "011111")
	};

	// Token: 0x0400008A RID: 138
	private new p[] c = new p[]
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

	// Token: 0x0400008B RID: 139
	private new string[] d = new string[]
	{
		"AAAAAA",
		"AABABB",
		"AABBAB",
		"AABBBA",
		"ABAABB",
		"ABBAAB",
		"ABBBAA",
		"ABABAB",
		"ABABBA",
		"ABBABA"
	};
}
