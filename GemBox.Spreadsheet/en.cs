using System;
using System.IO;
using System.Text;

// Token: 0x0200000A RID: 10
internal abstract class en : d4
{
	// Token: 0x0600003E RID: 62
	internal abstract int g();

	// Token: 0x0600003F RID: 63
	protected abstract int a();

	// Token: 0x06000040 RID: 64
	protected abstract void a(BinaryWriter A_0);

	// Token: 0x06000041 RID: 65
	public abstract string h();

	// Token: 0x06000042 RID: 66
	public abstract string d();

	// Token: 0x06000043 RID: 67 RVA: 0x00005064 File Offset: 0x00004064
	public override int e()
	{
		return 4 + this.a();
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00005070 File Offset: 0x00004070
	public override void b(BinaryWriter A_0)
	{
		A_0.Write((ushort)this.g());
		ushort num = (ushort)this.a();
		if (num > 8224)
		{
			A_0.Write(8224);
		}
		else
		{
			A_0.Write(num);
		}
		this.a(A_0);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x000050B8 File Offset: 0x000040B8
	protected internal virtual byte[] m()
	{
		byte[] array = new byte[this.e()];
		using (MemoryStream memoryStream = new MemoryStream(array))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, new UnicodeEncoding()))
			{
				this.a(binaryWriter);
			}
		}
		return array;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00005120 File Offset: 0x00004120
	public static en a(BinaryReader A_0, en A_1, bf A_2)
	{
		int num = (int)A_0.ReadUInt16();
		if (num == 0)
		{
			return null;
		}
		int a_ = (int)A_0.ReadUInt16();
		a6 a = eq.a(num);
		if (!eq.a(a, a_, false))
		{
			a = null;
		}
		if (a != null && a.e == "FILEPASS")
		{
			throw new Exception("Current version of GemBox.Spreadsheet can't read encrypted workbooks. You can use only simple password protection against modifying (set in MS Excel 'Save As' dialog).");
		}
		en result;
		if (a != null && a.h != "XLSRecord")
		{
			result = eq.a(a.h, a_, A_0, A_1, A_2);
		}
		else
		{
			result = new d3(num, a_, A_0);
		}
		return result;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000051A4 File Offset: 0x000041A4
	public string k(int A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = this.h();
		if (text == "Font" || text == "Format" || text == "XF" || text == "Style")
		{
			if (text == "Font" && A_0 > 3)
			{
				A_0++;
			}
			if (text == "Format")
			{
				A_0 += 164;
			}
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				"(",
				A_0,
				")"
			});
		}
		stringBuilder.AppendFormat("<Record Name=\"{0}\" Code=\"0x{1:X4}\" FormattedBody=\"{2}\" BodySize=\"{3}\" Body=\"{4}\"/>", new object[]
		{
			text,
			this.g(),
			this.d(),
			this.a(),
			cj.a(this.m())
		});
		return stringBuilder.ToString();
	}

	// Token: 0x0400001B RID: 27
	public const int a = 4;

	// Token: 0x0400001C RID: 28
	public new const int b = 8224;

	// Token: 0x0400001D RID: 29
	public const int c = 8228;

	// Token: 0x0400001E RID: 30
	public int d;
}
