using System;

namespace System.Data.SQLite
{
	// Token: 0x02000012 RID: 18
	public class SQLiteFunctionEx : SQLiteFunction
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000ADADF File Offset: 0x000A8EDF
		protected CollationSequence GetCollationSequence()
		{
			return this._base.GetCollationSequence(this, this._context);
		}
	}
}
