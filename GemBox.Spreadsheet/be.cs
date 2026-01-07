using System;
using System.Collections;
using GemBox.Spreadsheet;

// Token: 0x0200001B RID: 27
internal class be : el
{
	// Token: 0x060000DD RID: 221 RVA: 0x00006871 File Offset: 0x00005871
	public be(ExcelFile A_0, int A_1) : base(A_1)
	{
		this.a = new d0(this, true, A_0.DefaultFontName, A_0.DefaultFontSize);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00006894 File Offset: 0x00005894
	public new void a()
	{
		Queue queue = base.c();
		while (queue.Count > 0)
		{
			((CellStyle)queue.Dequeue()).c();
		}
	}
}
