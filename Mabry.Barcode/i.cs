using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200000F RID: 15
internal class i : ak
{
	// Token: 0x0600006F RID: 111 RVA: 0x00003FC0 File Offset: 0x00002FC0
	public i()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "Code 11";
		this.u = 2.25f;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000040E8 File Offset: 0x000030E8
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, ak.a.b) + base.g(A_0, this.a) + base.a(32766, ak.a.b);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00004120 File Offset: 0x00003120
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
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
		long num = 0L;
		for (int i = 0; i < text.Length; i++)
		{
			int num2 = (int)base.b(text[text.Length - i - 1], this.a);
			if (num2 != -1)
			{
				num += (long)((i % 10 + 1) * num2);
			}
		}
		text += base.a((int)((short)(num % 11L)), this.a);
		if (text.Length >= 10)
		{
			num = 0L;
			for (int i = 0; i < text.Length; i++)
			{
				int num2 = (int)base.b(text[text.Length - i - 1]);
				if (num2 != -1)
				{
					num += (long)((i % 9 + 1) * num2);
				}
			}
			text += base.b((int)((short)(num % 11L)));
		}
		return text;
	}

	// Token: 0x04000068 RID: 104
	public new p[] a = new p[]
	{
		new p('0', "111131", 0),
		new p('1', "211121", 1),
		new p('2', "121121", 2),
		new p('3', "221111", 3),
		new p('4', "112121", 4),
		new p('5', "212111", 5),
		new p('6', "122111", 6),
		new p('7', "111221", 7),
		new p('8', "211211", 8),
		new p('9', "311111", 9),
		new p('-', "113111", 10),
		new p(short.MaxValue, "112211"),
		new p(32766, "11221")
	};
}
