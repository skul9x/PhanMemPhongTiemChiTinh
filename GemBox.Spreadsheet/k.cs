using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using GemBox.Spreadsheet;

// Token: 0x0200004B RID: 75
internal class k : MsoBaseRecord
{
	// Token: 0x060002CA RID: 714 RVA: 0x0001A5F6 File Offset: 0x000195F6
	public Image i()
	{
		return this.b;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0001A5FE File Offset: 0x000195FE
	public new void a(Image A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0001A607 File Offset: 0x00019607
	public byte[] f()
	{
		return this.c;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0001A60F File Offset: 0x0001960F
	public new void a(byte[] A_0)
	{
		this.c = A_0;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0001A618 File Offset: 0x00019618
	public new bool b()
	{
		return this.d;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0001A620 File Offset: 0x00019620
	public new void a(bool A_0)
	{
		this.d = A_0;
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0001A63A File Offset: 0x0001963A
	public k() : base(global::k.a, a4.a)
	{
		base.Instance = 1760;
		base.b(null);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0001A668 File Offset: 0x00019668
	public new static ImageFormat a(a2 A_0)
	{
		return ImageFormat.Png;
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x0001A680 File Offset: 0x00019680
	public override int a(BinaryReader A_0)
	{
		int num = base.a(A_0);
		A_0.ReadBytes(17);
		int count = num - 17;
		this.a(A_0.ReadBytes(count));
		try
		{
			this.a(Image.FromStream(new MemoryStream(this.f())));
		}
		catch
		{
		}
		return num;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x0001A6DC File Offset: 0x000196DC
	protected override byte[] a(b4 A_0)
	{
		dl dl = new dl();
		int a_2;
		if (this.i() != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			a2 a_ = (base.Parent as fc).f();
			this.i().Save(memoryStream, global::k.a(a_));
			this.a(memoryStream.GetBuffer());
			a_2 = (int)memoryStream.Length;
		}
		else
		{
			a_2 = this.f().Length;
		}
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(this.c);
		dl.a(array, 0, 0, array.Length);
		dl.a(0, array.Length);
		dl.a(this.c, array.Length + 1, 0, a_2);
		return dl.b();
	}

	// Token: 0x0400021A RID: 538
	private new static a6 a = eq.a("MSOFBTBSE");

	// Token: 0x0400021B RID: 539
	private new Image b;

	// Token: 0x0400021C RID: 540
	private new byte[] c;

	// Token: 0x0400021D RID: 541
	private new bool d = true;
}
