using System;
using System.Collections.ObjectModel;
using C1.C1Excel;
using \u0090\u009F\u0004;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000005 RID: 5
	internal class \u0088\u009F\u0004 : Collection<\u009D\u008E\u0004>
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00004280 File Offset: 0x00000A80
		internal \u0088\u009F\u0004(C1XLBook book)
		{
			this.\u0001 = book;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00004290 File Offset: 0x00000A90
		public C1XLBook Book
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00004298 File Offset: 0x00000A98
		private void \u0099\u0001\u0005(XLSheet excludeSheet)
		{
			base.Clear();
			for (int i = 0; i < this.\u0001.Sheets.Count; i++)
			{
				XLSheet xlsheet = this.\u0001.Sheets[i];
				if (xlsheet != excludeSheet)
				{
					for (int j = 0; j < xlsheet.Rows.Count; j++)
					{
						XLRow xlrow = xlsheet.Rows[j];
						if (xlrow != null)
						{
							int num = (xlrow.\u000E != null) ? xlrow.\u000E.Count : 0;
							if (num != 0)
							{
								for (int k = 0; k < num; k++)
								{
									XLCell xlcell = xlrow.\u000E[k];
									if (xlcell != null && xlcell.\u0005 != null)
									{
										base.Add(xlcell.\u0005);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00004360 File Offset: 0x00000B60
		internal void \u009A\u0001\u0005(XLSheet sheet, int delta)
		{
			this.\u0099\u0001\u0005(sheet);
			for (int i = 0; i < base.Count; i++)
			{
				foreach (\u008F\u009F\u0004 u008F_u009F_u in base[i].Tokens)
				{
					u008F_u009F_u.\u009A\u0001\u0005(sheet, delta);
				}
				foreach (\u008F\u009F\u0004 u008F_u009F_u2 in base[i].SharedTokens)
				{
					u008F_u009F_u2.\u009A\u0001\u0005(sheet, delta);
				}
				base[i].Options |= \u009E\u008E\u0004.\u0001;
				base[i].Data = null;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00004408 File Offset: 0x00000C08
		internal void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (base.Count == 0)
			{
				this.\u0099\u0001\u0005(null);
			}
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].Sheet == null || sheet == base[i].Sheet)
				{
					foreach (\u008F\u009F\u0004 u008F_u009F_u in base[i].Tokens)
					{
						u008F_u009F_u.\u009B\u0001\u0005(sheet, row, delta);
					}
					foreach (\u008F\u009F\u0004 u008F_u009F_u2 in base[i].SharedTokens)
					{
						u008F_u009F_u2.\u009B\u0001\u0005(sheet, row, delta);
					}
					base[i].Options |= \u009E\u008E\u0004.\u0001;
					base[i].Data = null;
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000044D8 File Offset: 0x00000CD8
		internal void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (base.Count == 0)
			{
				this.\u0099\u0001\u0005(null);
			}
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].Sheet == null || sheet == base[i].Sheet)
				{
					foreach (\u008F\u009F\u0004 u008F_u009F_u in base[i].Tokens)
					{
						u008F_u009F_u.\u009C\u0001\u0005(sheet, col, delta);
					}
					foreach (\u008F\u009F\u0004 u008F_u009F_u2 in base[i].SharedTokens)
					{
						u008F_u009F_u2.\u009C\u0001\u0005(sheet, col, delta);
					}
					base[i].Options |= \u009E\u008E\u0004.\u0001;
					base[i].Data = null;
				}
			}
		}

		// Token: 0x04000001 RID: 1
		internal C1XLBook \u0001;
	}
}
