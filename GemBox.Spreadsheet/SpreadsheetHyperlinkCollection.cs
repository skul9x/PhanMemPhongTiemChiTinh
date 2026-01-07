using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000190 RID: 400
	public sealed class SpreadsheetHyperlinkCollection : IEnumerable<SpreadsheetHyperlink>
	{
		// Token: 0x06000CFA RID: 3322 RVA: 0x000490E8 File Offset: 0x000480E8
		internal SpreadsheetHyperlinkCollection(ExcelWorksheet A_0)
		{
			this.b = new List<SpreadsheetHyperlink>();
			base..ctor();
			this.a = A_0;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00049104 File Offset: 0x00048104
		internal SpreadsheetHyperlinkCollection(ExcelWorksheet A_0, SpreadsheetHyperlinkCollection A_1)
		{
			Action<SpreadsheetHyperlink> action = null;
			this.b = new List<SpreadsheetHyperlink>();
			base..ctor();
			this.a = A_0;
			List<SpreadsheetHyperlink> list = A_1.b;
			if (action == null)
			{
				action = new Action<SpreadsheetHyperlink>(this.a);
			}
			list.ForEach(action);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00049147 File Offset: 0x00048147
		internal void b(SpreadsheetHyperlink A_0)
		{
			this.b.Add(A_0);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00049155 File Offset: 0x00048155
		public int Count
		{
			get
			{
				return this.b.Count;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00049162 File Offset: 0x00048162
		public void Clear()
		{
			this.b.Clear();
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0004916F File Offset: 0x0004816F
		public void RemoveAt(int index)
		{
			this.b.RemoveAt(index);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0004917D File Offset: 0x0004817D
		internal void c(SpreadsheetHyperlink A_0)
		{
			this.b.Remove(A_0);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0004918C File Offset: 0x0004818C
		public IEnumerator<SpreadsheetHyperlink> GetEnumerator()
		{
			return this.b.GetEnumerator();
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0004919E File Offset: 0x0004819E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x000491A6 File Offset: 0x000481A6
		[CompilerGenerated]
		private void a(SpreadsheetHyperlink A_0)
		{
			this.b.Add(new SpreadsheetHyperlink(A_0));
		}

		// Token: 0x04000858 RID: 2136
		private readonly ExcelWorksheet a;

		// Token: 0x04000859 RID: 2137
		private readonly List<SpreadsheetHyperlink> b;
	}
}
