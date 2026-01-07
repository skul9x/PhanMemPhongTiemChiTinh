using System;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	// Token: 0x0200032E RID: 814
	internal sealed class DataRecordInternal : DbDataRecord, ICustomTypeDescriptor
	{
		// Token: 0x06003326 RID: 13094 RVA: 0x0013C434 File Offset: 0x0013B834
		internal DataRecordInternal(SchemaInfo[] schemaInfo, object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._schemaInfo = schemaInfo;
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x0013C464 File Offset: 0x0013B864
		internal DataRecordInternal(object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x0013C48C File Offset: 0x0013B88C
		internal void SetSchemaInfo(SchemaInfo[] schemaInfo)
		{
			this._schemaInfo = schemaInfo;
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x0013C4A0 File Offset: 0x0013B8A0
		public override int FieldCount
		{
			get
			{
				return this._schemaInfo.Length;
			}
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x0013C4B8 File Offset: 0x0013B8B8
		public override int GetValues(object[] values)
		{
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = (values.Length < this._schemaInfo.Length) ? values.Length : this._schemaInfo.Length;
			for (int i = 0; i < num; i++)
			{
				values[i] = this._values[i];
			}
			return num;
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x0013C508 File Offset: 0x0013B908
		public override string GetName(int i)
		{
			return this._schemaInfo[i].name;
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x0013C528 File Offset: 0x0013B928
		public override object GetValue(int i)
		{
			return this._values[i];
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0013C540 File Offset: 0x0013B940
		public override string GetDataTypeName(int i)
		{
			return this._schemaInfo[i].typeName;
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x0013C560 File Offset: 0x0013B960
		public override Type GetFieldType(int i)
		{
			return this._schemaInfo[i].type;
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x0013C580 File Offset: 0x0013B980
		public override int GetOrdinal(string name)
		{
			return this._fieldNameLookup.GetOrdinal(name);
		}

		// Token: 0x17000828 RID: 2088
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x17000829 RID: 2089
		public override object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x0013C5CC File Offset: 0x0013B9CC
		public override bool GetBoolean(int i)
		{
			return (bool)this._values[i];
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x0013C5E8 File Offset: 0x0013B9E8
		public override byte GetByte(int i)
		{
			return (byte)this._values[i];
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x0013C604 File Offset: 0x0013BA04
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			byte[] array = (byte[])this._values[i];
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(length, bufferIndex, "bufferIndex");
					}
					if (dataIndex < 0L || dataIndex >= (long)num)
					{
						throw ADP.InvalidSourceBufferIndex(length, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x0013C6E8 File Offset: 0x0013BAE8
		public override char GetChar(int i)
		{
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			return array[0];
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x0013C710 File Offset: 0x0013BB10
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
					}
					if (num2 < 0 || num2 >= num)
					{
						throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x0013C7FC File Offset: 0x0013BBFC
		public override Guid GetGuid(int i)
		{
			return (Guid)this._values[i];
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x0013C818 File Offset: 0x0013BC18
		public override short GetInt16(int i)
		{
			return (short)this._values[i];
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x0013C834 File Offset: 0x0013BC34
		public override int GetInt32(int i)
		{
			return (int)this._values[i];
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x0013C850 File Offset: 0x0013BC50
		public override long GetInt64(int i)
		{
			return (long)this._values[i];
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0013C86C File Offset: 0x0013BC6C
		public override float GetFloat(int i)
		{
			return (float)this._values[i];
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x0013C888 File Offset: 0x0013BC88
		public override double GetDouble(int i)
		{
			return (double)this._values[i];
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x0013C8A4 File Offset: 0x0013BCA4
		public override string GetString(int i)
		{
			return (string)this._values[i];
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x0013C8C0 File Offset: 0x0013BCC0
		public override decimal GetDecimal(int i)
		{
			return (decimal)this._values[i];
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0013C8DC File Offset: 0x0013BCDC
		public override DateTime GetDateTime(int i)
		{
			return (DateTime)this._values[i];
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0013C8F8 File Offset: 0x0013BCF8
		public override bool IsDBNull(int i)
		{
			object obj = this._values[i];
			return obj == null || Convert.IsDBNull(obj);
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x0013C91C File Offset: 0x0013BD1C
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0013C930 File Offset: 0x0013BD30
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0013C940 File Offset: 0x0013BD40
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x0013C950 File Offset: 0x0013BD50
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x0013C960 File Offset: 0x0013BD60
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0013C970 File Offset: 0x0013BD70
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0013C980 File Offset: 0x0013BD80
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x0013C990 File Offset: 0x0013BD90
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0013C9A4 File Offset: 0x0013BDA4
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0013C9B8 File Offset: 0x0013BDB8
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0013C9CC File Offset: 0x0013BDCC
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			if (this._propertyDescriptors == null)
			{
				this._propertyDescriptors = new PropertyDescriptorCollection(null);
			}
			return this._propertyDescriptors;
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x0013C9F4 File Offset: 0x0013BDF4
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04001DFA RID: 7674
		private SchemaInfo[] _schemaInfo;

		// Token: 0x04001DFB RID: 7675
		private object[] _values;

		// Token: 0x04001DFC RID: 7676
		private PropertyDescriptorCollection _propertyDescriptors;

		// Token: 0x04001DFD RID: 7677
		private FieldNameLookup _fieldNameLookup;
	}
}
