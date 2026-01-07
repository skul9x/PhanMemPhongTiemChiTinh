using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000025 RID: 37
	internal struct MySqlBit : IMySqlValue
	{
		// Token: 0x060001DA RID: 474 RVA: 0x0000DEE3 File Offset: 0x0000CEE3
		public MySqlBit(bool isnull)
		{
			this.mValue = 0UL;
			this.isNull = isnull;
			this.buffer = new byte[8];
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000DF00 File Offset: 0x0000CF00
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000DF08 File Offset: 0x0000CF08
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Bit;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000DF0C File Offset: 0x0000CF0C
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt64;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000DF10 File Offset: 0x0000CF10
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000DF1D File Offset: 0x0000CF1D
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000DF29 File Offset: 0x0000CF29
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIT";
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000DF30 File Offset: 0x0000CF30
		public void WriteValue(MySqlStream stream, bool binary, object value, int length)
		{
			ulong value2 = Convert.ToUInt64(value);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value2));
				return;
			}
			stream.WriteStringNoNull(value2.ToString());
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000DF64 File Offset: 0x0000CF64
		public IMySqlValue ReadValue(MySqlStream stream, long length, bool isNull)
		{
			this.isNull = isNull;
			if (isNull)
			{
				return this;
			}
			if (this.buffer == null)
			{
				this.buffer = new byte[8];
			}
			if (length == -1L)
			{
				length = stream.ReadFieldLength();
			}
			Array.Clear(this.buffer, 0, this.buffer.Length);
			for (long num = length - 1L; num >= 0L; num -= 1L)
			{
				this.buffer[(int)(checked((IntPtr)num))] = (byte)stream.ReadByte();
			}
			this.mValue = BitConverter.ToUInt64(this.buffer, 0);
			return this;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000DFFC File Offset: 0x0000CFFC
		public void SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000E018 File Offset: 0x0000D018
		public static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIT";
			dataRow["ProviderDbType"] = MySqlDbType.Bit;
			dataRow["ColumnSize"] = 64;
			dataRow["CreateFormat"] = "BIT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = typeof(ulong).ToString();
			dataRow["IsAutoincrementable"] = false;
			dataRow["IsBestMatch"] = true;
			dataRow["IsCaseSensitive"] = false;
			dataRow["IsFixedLength"] = false;
			dataRow["IsFixedPrecisionScale"] = true;
			dataRow["IsLong"] = false;
			dataRow["IsNullable"] = true;
			dataRow["IsSearchable"] = true;
			dataRow["IsSearchableWithLike"] = false;
			dataRow["IsUnsigned"] = false;
			dataRow["MaximumScale"] = 0;
			dataRow["MinimumScale"] = 0;
			dataRow["IsConcurrencyType"] = DBNull.Value;
			dataRow["IsLiteralsSupported"] = false;
			dataRow["LiteralPrefix"] = null;
			dataRow["LiteralSuffix"] = null;
			dataRow["NativeDataType"] = null;
			dsTable.Rows.Add(dataRow);
		}

		// Token: 0x040001A3 RID: 419
		private ulong mValue;

		// Token: 0x040001A4 RID: 420
		private bool isNull;

		// Token: 0x040001A5 RID: 421
		private byte[] buffer;
	}
}
