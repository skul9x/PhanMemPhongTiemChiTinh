using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000021 RID: 33
internal class ab : n
{
	// Token: 0x060000A3 RID: 163 RVA: 0x00009418 File Offset: 0x00008418
	public ab()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "ISBN";
		this.u = 2f;
		this.v = 12;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000945C File Offset: 0x0000845C
	public override string b(string A_0)
	{
		string text;
		if (A_0 == null)
		{
			text = "";
		}
		else
		{
			if (A_0.Length != 9)
			{
				if (A_0.Length != 10)
				{
					if (A_0.Length >= 12 && A_0.Length <= 13 && A_0.Substring(0, 3) == "978")
					{
						text = A_0;
						goto IL_12;
					}
					text = "";
					goto IL_12;
				}
			}
			text = "978" + A_0;
		}
		IL_12:
		if (text.Length >= 12)
		{
			text = text.Substring(0, 12);
			int num = 0;
			for (int i = 0; i < text.Length; i++)
			{
				if ((i & 1) == 0)
				{
					num += (int)Convert.ToInt16(text[i].ToString());
				}
				else
				{
					num += (int)(3 * Convert.ToInt16(text[i].ToString()));
				}
			}
			text += ((10 - num % 10) % 10).ToString();
		}
		return text;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00009590 File Offset: 0x00008590
	public override string a(string A_0)
	{
		string text = base.a(A_0);
		if (this.o && A_0.Length >= 12)
		{
			string text2 = A_0.Substring(3, 9);
			int num = 0;
			for (int i = 0; i < 9; i++)
			{
				if (i >= text2.Length)
				{
					break;
				}
				num += (10 - i) * (int)Convert.ToInt16(text2[i].ToString());
			}
			text2 = string.Concat(new string[]
			{
				"ISBN ",
				text2.Substring(0, 1),
				"-",
				text2.Substring(1),
				"-"
			});
			num = (11 - num % 11) % 11;
			if (num == 10)
			{
				text2 += "X";
			}
			else
			{
				text2 += num.ToString();
			}
			this.i.Add(new aa(2, text.Length - 1, aa.a.a, 100));
			this.j.Add(new r(2, text.Length - 1, Barcode.TextAlignment.TopCenter, text2));
		}
		return text;
	}
}
