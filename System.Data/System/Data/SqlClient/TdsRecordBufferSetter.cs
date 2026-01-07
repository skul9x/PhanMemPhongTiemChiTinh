using System;
using System.Data.SqlTypes;
using System.Diagnostics;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000234 RID: 564
	internal class TdsRecordBufferSetter : SmiRecordBuffer
	{
		// Token: 0x060022E3 RID: 8931 RVA: 0x000F1808 File Offset: 0x000F0C08
		internal TdsRecordBufferSetter(TdsParserStateObject stateObj, SmiMetaData md)
		{
			this._fieldSetters = new TdsValueSetter[md.FieldMetaData.Count];
			for (int i = 0; i < md.FieldMetaData.Count; i++)
			{
				this._fieldSetters[i] = new TdsValueSetter(stateObj, md.FieldMetaData[i]);
			}
			this._stateObj = stateObj;
			this._metaData = md;
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000F1870 File Offset: 0x000F0C70
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000F1880 File Offset: 0x000F0C80
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000F1890 File Offset: 0x000F0C90
		public override void Close(SmiEventSink eventSink)
		{
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000F18A0 File Offset: 0x000F0CA0
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._fieldSetters[ordinal].SetDBNull();
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000F18BC File Offset: 0x000F0CBC
		public override void SetBoolean(SmiEventSink sink, int ordinal, bool value)
		{
			this._fieldSetters[ordinal].SetBoolean(value);
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000F18D8 File Offset: 0x000F0CD8
		public override void SetByte(SmiEventSink sink, int ordinal, byte value)
		{
			this._fieldSetters[ordinal].SetByte(value);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000F18F4 File Offset: 0x000F0CF4
		public override int SetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._fieldSetters[ordinal].SetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x000F1918 File Offset: 0x000F0D18
		public override void SetBytesLength(SmiEventSink sink, int ordinal, long length)
		{
			this._fieldSetters[ordinal].SetBytesLength(length);
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x000F1934 File Offset: 0x000F0D34
		public override int SetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._fieldSetters[ordinal].SetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000F1958 File Offset: 0x000F0D58
		public override void SetCharsLength(SmiEventSink sink, int ordinal, long length)
		{
			this._fieldSetters[ordinal].SetCharsLength(length);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000F1974 File Offset: 0x000F0D74
		public override void SetString(SmiEventSink sink, int ordinal, string value, int offset, int length)
		{
			this._fieldSetters[ordinal].SetString(value, offset, length);
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000F1994 File Offset: 0x000F0D94
		public override void SetInt16(SmiEventSink sink, int ordinal, short value)
		{
			this._fieldSetters[ordinal].SetInt16(value);
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000F19B0 File Offset: 0x000F0DB0
		public override void SetInt32(SmiEventSink sink, int ordinal, int value)
		{
			this._fieldSetters[ordinal].SetInt32(value);
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000F19CC File Offset: 0x000F0DCC
		public override void SetInt64(SmiEventSink sink, int ordinal, long value)
		{
			this._fieldSetters[ordinal].SetInt64(value);
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000F19E8 File Offset: 0x000F0DE8
		public override void SetSingle(SmiEventSink sink, int ordinal, float value)
		{
			this._fieldSetters[ordinal].SetSingle(value);
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000F1A04 File Offset: 0x000F0E04
		public override void SetDouble(SmiEventSink sink, int ordinal, double value)
		{
			this._fieldSetters[ordinal].SetDouble(value);
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000F1A20 File Offset: 0x000F0E20
		public override void SetSqlDecimal(SmiEventSink sink, int ordinal, SqlDecimal value)
		{
			this._fieldSetters[ordinal].SetSqlDecimal(value);
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000F1A3C File Offset: 0x000F0E3C
		public override void SetDateTime(SmiEventSink sink, int ordinal, DateTime value)
		{
			this._fieldSetters[ordinal].SetDateTime(value);
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000F1A58 File Offset: 0x000F0E58
		public override void SetGuid(SmiEventSink sink, int ordinal, Guid value)
		{
			this._fieldSetters[ordinal].SetGuid(value);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000F1A74 File Offset: 0x000F0E74
		public override void SetTimeSpan(SmiEventSink sink, int ordinal, TimeSpan value)
		{
			this._fieldSetters[ordinal].SetTimeSpan(value);
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000F1A90 File Offset: 0x000F0E90
		public override void SetDateTimeOffset(SmiEventSink sink, int ordinal, DateTimeOffset value)
		{
			this._fieldSetters[ordinal].SetDateTimeOffset(value);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000F1AAC File Offset: 0x000F0EAC
		public override void SetVariantMetaData(SmiEventSink sink, int ordinal, SmiMetaData metaData)
		{
			this._fieldSetters[ordinal].SetVariantType(metaData);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000F1AC8 File Offset: 0x000F0EC8
		internal override void NewElement(SmiEventSink sink)
		{
			this._stateObj.WriteByte(1);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000F1AE4 File Offset: 0x000F0EE4
		internal override void EndElements(SmiEventSink sink)
		{
			this._stateObj.WriteByte(0);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000F1B00 File Offset: 0x000F0F00
		[Conditional("DEBUG")]
		private void CheckWritingToColumn(int ordinal)
		{
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x000F1B10 File Offset: 0x000F0F10
		[Conditional("DEBUG")]
		private void SkipPossibleDefaultedColumns(int targetColumn)
		{
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000F1B20 File Offset: 0x000F0F20
		[Conditional("DEBUG")]
		internal void CheckSettingColumn(int ordinal)
		{
		}

		// Token: 0x0400152B RID: 5419
		private TdsValueSetter[] _fieldSetters;

		// Token: 0x0400152C RID: 5420
		private TdsParserStateObject _stateObj;

		// Token: 0x0400152D RID: 5421
		private SmiMetaData _metaData;
	}
}
