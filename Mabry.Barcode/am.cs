using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200001E RID: 30
internal class am : ak
{
	// Token: 0x0600009D RID: 157 RVA: 0x00008B84 File Offset: 0x00007B84
	public am()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "EAN-8";
		this.u = 2f;
		this.v = 7;
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00008D90 File Offset: 0x00007D90
	public override string a(string A_0)
	{
		string text = base.c(A_0);
		if (text.Length != 8)
		{
			return "";
		}
		string text2 = "";
		int length = text2.Length;
		text2 += base.b(short.MaxValue, this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 50));
			length = text2.Length;
		}
		text2 += base.g(text.Substring(0, 4), this.a);
		if (this.o)
		{
			this.j.Add(new r(length, text2.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(0, 4)));
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 100));
			length = text2.Length;
		}
		text2 += base.b(32765, this.a);
		if (this.o)
		{
			this.i.Add(new aa(length, text2.Length - 1, aa.a.b, 50));
			length = text2.Length;
		}
		text2 += base.g(text.Substring(4, 4), this.b);
		if (this.o)
		{
			this.j.Add(new r(length, text2.Length - 1, Barcode.TextAlignment.BottomCenter, text.Substring(4, 4)));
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

	// Token: 0x0400008C RID: 140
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

	// Token: 0x0400008D RID: 141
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
}
