using System;

namespace System.Data.SQLite
{
	// Token: 0x0200000B RID: 11
	internal struct SQLiteTypeNames
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000ABC53 File Offset: 0x000A7053
		internal SQLiteTypeNames(string newtypeName, DbType newdataType)
		{
			this.typeName = newtypeName;
			this.dataType = newdataType;
		}

		// Token: 0x0400003C RID: 60
		internal string typeName;

		// Token: 0x0400003D RID: 61
		internal DbType dataType;
	}
}
