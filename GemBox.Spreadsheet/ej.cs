using System;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x020000DC RID: 220
internal class ej : d4
{
	// Token: 0x06000781 RID: 1921 RVA: 0x00038207 File Offset: 0x00037207
	public ej(string A_0)
	{
		this.a = A_0;
		this.b = af.a;
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x0003821D File Offset: 0x0003721D
	public ej()
	{
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00038228 File Offset: 0x00037228
	protected void a(BinaryReader A_0, ref int A_1, ref int A_2)
	{
		ushort num = 0;
		uint num2 = 0U;
		this.a(A_0, ref A_1, ref A_2, ref num, ref num2);
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x00038248 File Offset: 0x00037248
	protected void a(BinaryReader A_0, ref int A_1, ref int A_2, ref ushort A_3, ref uint A_4)
	{
		if (A_2 > 0 || (A_3 == 0 && A_4 == 0U))
		{
			this.b = (af)A_0.ReadByte();
			A_1--;
		}
		if (A_3 == 0 && (byte)(this.b & af.c) != 0)
		{
			A_3 = A_0.ReadUInt16();
			A_1 -= 2;
		}
		if (A_4 == 0U && (byte)(this.b & af.b) != 0)
		{
			A_4 = A_0.ReadUInt32();
			A_1 -= 4;
		}
		char[] array = new char[A_2];
		if ((byte)(this.b & af.a) != 0)
		{
			int num = 0;
			while (A_2 > 0)
			{
				if (A_1 <= 0)
				{
					break;
				}
				array[num] = (char)((int)A_0.ReadByte() + 256 * (int)A_0.ReadByte());
				A_1 -= 2;
				A_2--;
				num++;
			}
		}
		else
		{
			int num = 0;
			while (A_2 > 0 && A_1 > 0)
			{
				array[num] = (char)A_0.ReadByte();
				A_1--;
				A_2--;
				num++;
			}
		}
		this.a = new string(array, 0, array.Length - A_2);
		while (A_3 > 0)
		{
			if (A_1 <= 0)
			{
				break;
			}
			A_0.ReadUInt32();
			A_1 -= 4;
			A_3 -= 1;
		}
		while (A_4 > 0U && A_1 > 0)
		{
			A_0.ReadByte();
			A_1--;
			A_4 -= 1U;
		}
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0003837C File Offset: 0x0003737C
	public override int e()
	{
		int num = 1;
		if ((byte)(this.b & af.a) != 0)
		{
			num += this.a.Length * 2;
		}
		else
		{
			num += this.a.Length;
		}
		return num;
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x000383B8 File Offset: 0x000373B8
	public override void b(BinaryWriter A_0)
	{
		A_0.Write((byte)this.b);
		if ((byte)(this.b & af.a) != 0)
		{
			foreach (char c in this.a)
			{
				A_0.Write((byte)(c % 'Ā'));
				A_0.Write((byte)(c / 'Ā'));
			}
			return;
		}
		foreach (char c2 in this.a)
		{
			A_0.Write((byte)c2);
		}
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x00038449 File Offset: 0x00037449
	public virtual int b()
	{
		return this.a.GetHashCode() ^ this.b.GetHashCode();
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x00038468 File Offset: 0x00037468
	public virtual bool a(object A_0)
	{
		ExcelLongString excelLongString = (ExcelLongString)A_0;
		return this.a == excelLongString.a && this.b == excelLongString.b;
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x000384A0 File Offset: 0x000374A0
	public string c()
	{
		StringBuilder stringBuilder = new StringBuilder(this.a);
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			char c = stringBuilder[i];
			if (!char.IsLetterOrDigit(c) && c != ' ')
			{
				stringBuilder[i] = 'X';
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000509 RID: 1289
	public string a;

	// Token: 0x0400050A RID: 1290
	public new af b;
}
