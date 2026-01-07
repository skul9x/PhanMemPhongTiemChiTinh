using System;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x02000079 RID: 121
internal class co : e6
{
	// Token: 0x06000443 RID: 1091 RVA: 0x0002500C File Offset: 0x0002400C
	public co(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(co.a, A_0, A_1)
	{
		e6 e = A_2 as e6;
		if (e != null && e.a != null)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.m()))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream, new UnicodeEncoding()))
				{
					this.a = new ExcelLongStrings(binaryReader, A_0, e.a);
				}
			}
		}
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00025098 File Offset: 0x00024098
	public co(ExcelLongStrings A_0) : base(co.a)
	{
		this.a = A_0;
		base.e(new object[]
		{
			A_0
		});
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x000250C9 File Offset: 0x000240C9
	public override string d()
	{
		if (this.a != null)
		{
			return this.a.ToString();
		}
		return "Unknown data";
	}

	// Token: 0x0400036C RID: 876
	private new static a6 a = eq.a("Continue");
}
