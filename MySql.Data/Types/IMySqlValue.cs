using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000004 RID: 4
	internal interface IMySqlValue
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21
		bool IsNull { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22
		MySqlDbType MySqlDbType { get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23
		DbType DbType { get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24
		object Value { get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000019 RID: 25
		Type SystemType { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001A RID: 26
		string MySqlTypeName { get; }

		// Token: 0x0600001B RID: 27
		void WriteValue(MySqlStream stream, bool binary, object value, int length);

		// Token: 0x0600001C RID: 28
		IMySqlValue ReadValue(MySqlStream stream, long length, bool isNull);

		// Token: 0x0600001D RID: 29
		void SkipValue(MySqlStream stream);
	}
}
