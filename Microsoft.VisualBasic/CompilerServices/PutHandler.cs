using System;
using System.ComponentModel;
using System.Reflection;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000C1 RID: 193
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class PutHandler : IRecordEnum
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x00032AA0 File Offset: 0x00031AA0
		public PutHandler(VB6File oFile)
		{
			this.m_oFile = oFile;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00032AB0 File Offset: 0x00031AB0
		public bool Callback(FieldInfo field_info, ref object vValue)
		{
			Type fieldType = field_info.FieldType;
			if (fieldType == null)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedFieldType2", new string[]
				{
					field_info.Name,
					"Empty"
				})), 5);
			}
			bool result;
			if (fieldType.IsArray)
			{
				int fixedStringLength = -1;
				object[] customAttributes = field_info.GetCustomAttributes(typeof(VBFixedArrayAttribute), false);
				VBFixedArrayAttribute vbfixedArrayAttribute;
				if (customAttributes != null && customAttributes.Length != 0)
				{
					vbfixedArrayAttribute = (VBFixedArrayAttribute)customAttributes[0];
				}
				else
				{
					vbfixedArrayAttribute = null;
				}
				Type elementType = fieldType.GetElementType();
				if (elementType == typeof(string))
				{
					customAttributes = field_info.GetCustomAttributes(typeof(VBFixedStringAttribute), false);
					if (customAttributes == null || customAttributes.Length == 0)
					{
						fixedStringLength = -1;
					}
					else
					{
						fixedStringLength = ((VBFixedStringAttribute)customAttributes[0]).Length;
					}
				}
				if (vbfixedArrayAttribute == null)
				{
					this.m_oFile.PutDynamicArray(0L, (Array)vValue, false, fixedStringLength);
				}
				else
				{
					this.m_oFile.PutFixedArray(0L, (Array)vValue, elementType, fixedStringLength, vbfixedArrayAttribute.FirstBound, vbfixedArrayAttribute.SecondBound);
				}
			}
			else
			{
				switch (Type.GetTypeCode(fieldType))
				{
				case TypeCode.DBNull:
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedFieldType2", new string[]
					{
						field_info.Name,
						"DBNull"
					})), 5);
				case TypeCode.Boolean:
					this.m_oFile.PutBoolean(0L, BooleanType.FromObject(vValue), false);
					return result;
				case TypeCode.Char:
					this.m_oFile.PutChar(0L, CharType.FromObject(vValue), false);
					return result;
				case TypeCode.Byte:
					this.m_oFile.PutByte(0L, ByteType.FromObject(vValue), false);
					return result;
				case TypeCode.Int16:
					this.m_oFile.PutShort(0L, ShortType.FromObject(vValue), false);
					return result;
				case TypeCode.Int32:
					this.m_oFile.PutInteger(0L, IntegerType.FromObject(vValue), false);
					return result;
				case TypeCode.Int64:
					this.m_oFile.PutLong(0L, LongType.FromObject(vValue), false);
					return result;
				case TypeCode.Single:
					this.m_oFile.PutSingle(0L, SingleType.FromObject(vValue), false);
					return result;
				case TypeCode.Double:
					this.m_oFile.PutDouble(0L, DoubleType.FromObject(vValue), false);
					return result;
				case TypeCode.Decimal:
					this.m_oFile.PutDecimal(0L, DecimalType.FromObject(vValue), false);
					return result;
				case TypeCode.DateTime:
					this.m_oFile.PutDate(0L, DateType.FromObject(vValue), false);
					return result;
				case TypeCode.String:
				{
					string s;
					if (vValue != null)
					{
						s = vValue.ToString();
					}
					else
					{
						s = null;
					}
					object[] customAttributes2 = field_info.GetCustomAttributes(typeof(VBFixedStringAttribute), false);
					if (customAttributes2 == null || customAttributes2.Length == 0)
					{
						this.m_oFile.PutStringWithLength(0L, s);
						return result;
					}
					VBFixedStringAttribute vbfixedStringAttribute = (VBFixedStringAttribute)customAttributes2[0];
					int num = vbfixedStringAttribute.Length;
					if (num == 0)
					{
						num = -1;
					}
					this.m_oFile.PutFixedLengthString(0L, s, num);
					return result;
				}
				}
				if (fieldType == typeof(object))
				{
					this.m_oFile.PutObject(vValue, 0L, true);
				}
				else
				{
					if (fieldType == typeof(Exception))
					{
						throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedFieldType2", new string[]
						{
							field_info.Name,
							"Exception"
						})), 5);
					}
					if (fieldType == typeof(Missing))
					{
						throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedFieldType2", new string[]
						{
							field_info.Name,
							"Missing"
						})), 5);
					}
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedFieldType2", new string[]
					{
						field_info.Name,
						fieldType.Name
					})), 5);
				}
			}
			return result;
		}

		// Token: 0x04000501 RID: 1281
		public VB6File m_oFile;
	}
}
