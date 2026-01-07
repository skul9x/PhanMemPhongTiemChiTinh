using System;

namespace System.Data.SQLite
{
	// Token: 0x0200002C RID: 44
	public enum SQLiteErrorCode
	{
		// Token: 0x040000AF RID: 175
		Ok,
		// Token: 0x040000B0 RID: 176
		Error,
		// Token: 0x040000B1 RID: 177
		Internal,
		// Token: 0x040000B2 RID: 178
		Perm,
		// Token: 0x040000B3 RID: 179
		Abort,
		// Token: 0x040000B4 RID: 180
		Busy,
		// Token: 0x040000B5 RID: 181
		Locked,
		// Token: 0x040000B6 RID: 182
		NoMem,
		// Token: 0x040000B7 RID: 183
		ReadOnly,
		// Token: 0x040000B8 RID: 184
		Interrupt,
		// Token: 0x040000B9 RID: 185
		IOErr,
		// Token: 0x040000BA RID: 186
		Corrupt,
		// Token: 0x040000BB RID: 187
		NotFound,
		// Token: 0x040000BC RID: 188
		Full,
		// Token: 0x040000BD RID: 189
		CantOpen,
		// Token: 0x040000BE RID: 190
		Protocol,
		// Token: 0x040000BF RID: 191
		Empty,
		// Token: 0x040000C0 RID: 192
		Schema,
		// Token: 0x040000C1 RID: 193
		TooBig,
		// Token: 0x040000C2 RID: 194
		Constraint,
		// Token: 0x040000C3 RID: 195
		Mismatch,
		// Token: 0x040000C4 RID: 196
		Misuse,
		// Token: 0x040000C5 RID: 197
		NOLFS,
		// Token: 0x040000C6 RID: 198
		Auth,
		// Token: 0x040000C7 RID: 199
		Format,
		// Token: 0x040000C8 RID: 200
		Range,
		// Token: 0x040000C9 RID: 201
		NotADatabase,
		// Token: 0x040000CA RID: 202
		Row = 100,
		// Token: 0x040000CB RID: 203
		Done
	}
}
