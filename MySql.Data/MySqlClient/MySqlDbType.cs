using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000011 RID: 17
	public enum MySqlDbType
	{
		// Token: 0x0400009A RID: 154
		Decimal,
		// Token: 0x0400009B RID: 155
		Byte,
		// Token: 0x0400009C RID: 156
		Int16,
		// Token: 0x0400009D RID: 157
		Int24 = 9,
		// Token: 0x0400009E RID: 158
		Int32 = 3,
		// Token: 0x0400009F RID: 159
		Int64 = 8,
		// Token: 0x040000A0 RID: 160
		Float = 4,
		// Token: 0x040000A1 RID: 161
		Double,
		// Token: 0x040000A2 RID: 162
		Timestamp = 7,
		// Token: 0x040000A3 RID: 163
		Date = 10,
		// Token: 0x040000A4 RID: 164
		Time,
		// Token: 0x040000A5 RID: 165
		DateTime,
		// Token: 0x040000A6 RID: 166
		[Obsolete("The Datetime enum value is obsolete.  Please use DateTime.")]
		Datetime = 12,
		// Token: 0x040000A7 RID: 167
		Year,
		// Token: 0x040000A8 RID: 168
		Newdate,
		// Token: 0x040000A9 RID: 169
		VarString,
		// Token: 0x040000AA RID: 170
		Bit,
		// Token: 0x040000AB RID: 171
		NewDecimal = 246,
		// Token: 0x040000AC RID: 172
		Enum,
		// Token: 0x040000AD RID: 173
		Set,
		// Token: 0x040000AE RID: 174
		TinyBlob,
		// Token: 0x040000AF RID: 175
		MediumBlob,
		// Token: 0x040000B0 RID: 176
		LongBlob,
		// Token: 0x040000B1 RID: 177
		Blob,
		// Token: 0x040000B2 RID: 178
		VarChar,
		// Token: 0x040000B3 RID: 179
		String,
		// Token: 0x040000B4 RID: 180
		Geometry,
		// Token: 0x040000B5 RID: 181
		UByte = 501,
		// Token: 0x040000B6 RID: 182
		UInt16,
		// Token: 0x040000B7 RID: 183
		UInt24 = 509,
		// Token: 0x040000B8 RID: 184
		UInt32 = 503,
		// Token: 0x040000B9 RID: 185
		UInt64 = 508,
		// Token: 0x040000BA RID: 186
		Binary = 600,
		// Token: 0x040000BB RID: 187
		VarBinary,
		// Token: 0x040000BC RID: 188
		TinyText = 749,
		// Token: 0x040000BD RID: 189
		MediumText,
		// Token: 0x040000BE RID: 190
		LongText,
		// Token: 0x040000BF RID: 191
		Text
	}
}
