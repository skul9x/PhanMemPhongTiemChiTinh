using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200001B RID: 27
internal class ad : ak
{
	// Token: 0x06000094 RID: 148 RVA: 0x000082E0 File Offset: 0x000072E0
	public ad()
	{
		this.d = this.a.a;
		this.g = Barcode.ChecksumStyles.None;
		this.h = "Interleaved 2 of 5";
		this.u = 2f;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00008360 File Offset: 0x00007360
	public override string a(string A_0)
	{
		string text = base.c(A_0);
		if (text.Length % 2 == 1)
		{
			text = "0" + text;
		}
		string text2 = "";
		for (int i = 0; i < text.Length; i += 2)
		{
			string text3 = this.h(text[i]);
			string text4 = this.h(text[i + 1]);
			for (int j = 0; j < text3.Length; j += 2)
			{
				text2 += text3[j];
				text2 += text4[j];
			}
		}
		return base.a(short.MaxValue, this.b, ak.a.b) + text2 + base.a(32766, this.b, ak.a.b);
	}

	// Token: 0x04000086 RID: 134
	private new u a = new u();

	// Token: 0x04000087 RID: 135
	public new p[] b = new p[]
	{
		new p(short.MaxValue, "1111"),
		new p(32766, "211")
	};
}
