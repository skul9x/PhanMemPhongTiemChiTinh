using System;
using GemBox.Spreadsheet;

// Token: 0x0200003B RID: 59
internal class bf
{
	// Token: 0x0600023F RID: 575 RVA: 0x00012B00 File Offset: 0x00011B00
	public bf(ExcelFile A_0, string A_1, IoOperation A_2)
	{
		this.a = A_0;
		this.b = A_1;
		this.c = A_2;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00012B1D File Offset: 0x00011B1D
	public ExcelFile c()
	{
		return this.a;
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00012B25 File Offset: 0x00011B25
	public string b()
	{
		return this.b;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00012B2D File Offset: 0x00011B2D
	public IoOperation a()
	{
		return this.c;
	}

	// Token: 0x040001A6 RID: 422
	private ExcelFile a;

	// Token: 0x040001A7 RID: 423
	private string b;

	// Token: 0x040001A8 RID: 424
	private IoOperation c;
}
