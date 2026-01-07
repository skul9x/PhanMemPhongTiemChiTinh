using System;
using System.Collections;
using System.Data;
using System.Data.OracleClient;
using System.Globalization;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle
{
	// Token: 0x02000034 RID: 52
	public class OracleDataReaderWrapper : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00005FD4 File Offset: 0x00004FD4
		internal OracleDataReaderWrapper(OracleDataReader reader)
		{
			this.innerReader = reader;
		}

		// Token: 0x1700003C RID: 60
		public object this[int index]
		{
			get
			{
				return this.InnerReader[index];
			}
		}

		// Token: 0x1700003D RID: 61
		public object this[string name]
		{
			get
			{
				return this.InnerReader[name];
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005FFF File Offset: 0x00004FFF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.InnerReader).GetEnumerator();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000600C File Offset: 0x0000500C
		void IDisposable.Dispose()
		{
			this.InnerReader.Dispose();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006019 File Offset: 0x00005019
		public void Close()
		{
			this.InnerReader.Close();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006026 File Offset: 0x00005026
		public DataTable GetSchemaTable()
		{
			return this.InnerReader.GetSchemaTable();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006033 File Offset: 0x00005033
		public bool NextResult()
		{
			return this.InnerReader.NextResult();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006040 File Offset: 0x00005040
		public bool Read()
		{
			return this.InnerReader.Read();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000604D File Offset: 0x0000504D
		public int Depth
		{
			get
			{
				return this.InnerReader.Depth;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000605A File Offset: 0x0000505A
		public bool IsClosed
		{
			get
			{
				return this.InnerReader.IsClosed;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006067 File Offset: 0x00005067
		public int RecordsAffected
		{
			get
			{
				return this.InnerReader.RecordsAffected;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00006074 File Offset: 0x00005074
		public int FieldCount
		{
			get
			{
				return this.InnerReader.FieldCount;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006081 File Offset: 0x00005081
		public bool GetBoolean(int index)
		{
			return Convert.ToBoolean(this.InnerReader[index], CultureInfo.InvariantCulture);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006099 File Offset: 0x00005099
		public byte GetByte(int index)
		{
			return Convert.ToByte(this.InnerReader[index], CultureInfo.InvariantCulture);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000060B1 File Offset: 0x000050B1
		public long GetBytes(int ordinal, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			return this.InnerReader.GetBytes(ordinal, dataIndex, buffer, bufferIndex, length);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000060C5 File Offset: 0x000050C5
		public char GetChar(int index)
		{
			return this.InnerReader.GetChar(index);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000060D3 File Offset: 0x000050D3
		public long GetChars(int index, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			return this.InnerReader.GetChars(index, dataIndex, buffer, bufferIndex, length);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000060E7 File Offset: 0x000050E7
		public IDataReader GetData(int index)
		{
			return this.InnerReader.GetData(index);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000060F5 File Offset: 0x000050F5
		public string GetDataTypeName(int index)
		{
			return this.InnerReader.GetDataTypeName(index);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006103 File Offset: 0x00005103
		public DateTime GetDateTime(int ordinal_)
		{
			return this.InnerReader.GetDateTime(ordinal_);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006111 File Offset: 0x00005111
		public decimal GetDecimal(int index)
		{
			return this.InnerReader.GetDecimal(index);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000611F File Offset: 0x0000511F
		public double GetDouble(int index)
		{
			return this.InnerReader.GetDouble(index);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000612D File Offset: 0x0000512D
		public Type GetFieldType(int index)
		{
			return this.InnerReader.GetFieldType(index);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000613B File Offset: 0x0000513B
		public float GetFloat(int index)
		{
			return this.InnerReader.GetFloat(index);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000614C File Offset: 0x0000514C
		public Guid GetGuid(int index)
		{
			byte[] b = (byte[])this.InnerReader[index];
			return new Guid(b);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006171 File Offset: 0x00005171
		public short GetInt16(int index)
		{
			return Convert.ToInt16(this.InnerReader[index], CultureInfo.InvariantCulture);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006189 File Offset: 0x00005189
		public int GetInt32(int index)
		{
			return this.InnerReader.GetInt32(index);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006197 File Offset: 0x00005197
		public long GetInt64(int index)
		{
			return this.InnerReader.GetInt64(index);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000061A5 File Offset: 0x000051A5
		public string GetName(int index)
		{
			return this.InnerReader.GetName(index);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000061B3 File Offset: 0x000051B3
		public int GetOrdinal(string index)
		{
			return this.InnerReader.GetOrdinal(index);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000061C1 File Offset: 0x000051C1
		public string GetString(int index)
		{
			return this.InnerReader.GetString(index);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000061CF File Offset: 0x000051CF
		public object GetValue(int index)
		{
			return this.InnerReader.GetValue(index);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000061DD File Offset: 0x000051DD
		public int GetValues(object[] values)
		{
			return this.InnerReader.GetValues(values);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000061EB File Offset: 0x000051EB
		public bool IsDBNull(int index)
		{
			return this.InnerReader.IsDBNull(index);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000171 RID: 369 RVA: 0x000061F9 File Offset: 0x000051F9
		public OracleDataReader InnerReader
		{
			get
			{
				return this.innerReader;
			}
		}

		// Token: 0x04000059 RID: 89
		private readonly OracleDataReader innerReader;
	}
}
