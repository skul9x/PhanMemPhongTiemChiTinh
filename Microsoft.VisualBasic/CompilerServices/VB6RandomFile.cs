using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000C6 RID: 198
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class VB6RandomFile : VB6File
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x0003684C File Offset: 0x0003584C
		public VB6RandomFile(string FileName, OpenAccess access, OpenShare share, int lRecordLen) : base(FileName, access, share, lRecordLen)
		{
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0003685C File Offset: 0x0003585C
		private void OpenFileHelper(FileMode fm, OpenAccess fa)
		{
			try
			{
				this.m_file = new FileStream(this.m_sFullPath, fm, (FileAccess)fa, (FileShare)this.m_share);
			}
			catch (FileNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(ex, 53);
			}
			catch (DirectoryNotFoundException ex2)
			{
				throw ExceptionUtils.VbMakeException(ex2, 76);
			}
			catch (SecurityException ex3)
			{
				throw ExceptionUtils.VbMakeException(ex3, 53);
			}
			catch (IOException ex4)
			{
				throw ExceptionUtils.VbMakeException(ex4, 75);
			}
			catch (UnauthorizedAccessException ex5)
			{
				throw ExceptionUtils.VbMakeException(ex5, 75);
			}
			catch (ArgumentException ex6)
			{
				throw ExceptionUtils.VbMakeException(ex6, 75);
			}
			catch (StackOverflowException ex7)
			{
				throw ex7;
			}
			catch (OutOfMemoryException ex8)
			{
				throw ex8;
			}
			catch (ThreadAbortException ex9)
			{
				throw ex9;
			}
			catch (Exception ex10)
			{
				throw ExceptionUtils.VbMakeException(51);
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0003695C File Offset: 0x0003595C
		internal override void OpenFile()
		{
			FileMode fm;
			if (File.Exists(this.m_sFullPath))
			{
				fm = FileMode.Open;
			}
			else if (this.m_access == OpenAccess.Read)
			{
				fm = FileMode.OpenOrCreate;
			}
			else
			{
				fm = FileMode.Create;
			}
			if (this.m_access == OpenAccess.Default)
			{
				this.m_access = OpenAccess.ReadWrite;
				try
				{
					this.OpenFileHelper(fm, this.m_access);
					goto IL_94;
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					this.m_access = OpenAccess.Write;
					try
					{
						this.OpenFileHelper(fm, this.m_access);
						goto IL_94;
					}
					catch (StackOverflowException ex4)
					{
						throw ex4;
					}
					catch (OutOfMemoryException ex5)
					{
						throw ex5;
					}
					catch (ThreadAbortException ex6)
					{
						throw ex6;
					}
					catch (Exception)
					{
						this.m_access = OpenAccess.Read;
						this.OpenFileHelper(fm, this.m_access);
						goto IL_94;
					}
				}
			}
			this.OpenFileHelper(fm, this.m_access);
			IL_94:
			this.m_Encoding = Utils.GetFileIOEncoding();
			Stream file = this.m_file;
			if (this.m_access == OpenAccess.Write || this.m_access == OpenAccess.ReadWrite)
			{
				this.m_sw = new StreamWriter(file, this.m_Encoding);
				this.m_sw.AutoFlush = true;
				this.m_bw = new BinaryWriter(file, this.m_Encoding);
			}
			if (this.m_access == OpenAccess.Read || this.m_access == OpenAccess.ReadWrite)
			{
				this.m_br = new BinaryReader(file, this.m_Encoding);
				if (this.GetMode() == OpenMode.Binary)
				{
					this.m_sr = new StreamReader(file, this.m_Encoding, false, 128);
				}
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00036AFC File Offset: 0x00035AFC
		internal override void CloseFile()
		{
			if (this.m_sw != null)
			{
				this.m_sw.Flush();
			}
			this.CloseTheFile();
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00036B18 File Offset: 0x00035B18
		internal override void Lock(long lStart, long lEnd)
		{
			if (lStart > lEnd)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Start"
				}));
			}
			checked
			{
				long position = (lStart - 1L) * unchecked((long)this.m_lRecordLen);
				long length = (lEnd - lStart + 1L) * unchecked((long)this.m_lRecordLen);
				this.m_file.Lock(position, length);
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00036B74 File Offset: 0x00035B74
		internal override void Unlock(long lStart, long lEnd)
		{
			if (lStart > lEnd)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Start"
				}));
			}
			checked
			{
				long position = (lStart - 1L) * unchecked((long)this.m_lRecordLen);
				long length = (lEnd - lStart + 1L) * unchecked((long)this.m_lRecordLen);
				this.m_file.Unlock(position, length);
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00036BD0 File Offset: 0x00035BD0
		public override OpenMode GetMode()
		{
			return OpenMode.Random;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00036BE0 File Offset: 0x00035BE0
		internal override StreamReader GetStreamReader()
		{
			return new StreamReader(this.m_file, this.m_Encoding);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00036C00 File Offset: 0x00035C00
		internal override bool EOF()
		{
			this.m_eof = (this.m_position >= this.m_file.Length);
			return this.m_eof;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00036C30 File Offset: 0x00035C30
		internal override long LOC()
		{
			if (this.m_lRecordLen == 0)
			{
				throw ExceptionUtils.VbMakeException(51);
			}
			long position = this.m_position;
			return checked(position + unchecked((long)this.m_lRecordLen) - 1L) / (long)this.m_lRecordLen;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00036C6C File Offset: 0x00035C6C
		internal override void Seek(long Position)
		{
			this.SetRecord(Position);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00036C78 File Offset: 0x00035C78
		internal override long Seek()
		{
			return checked(this.LOC() + 1L);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00036C90 File Offset: 0x00035C90
		internal override void GetObject(ref object Value, long RecordNumber = 0L, bool ContainedInVariant = true)
		{
			Type type = null;
			this.ValidateReadable();
			this.SetRecord(RecordNumber);
			checked
			{
				VT vt;
				if (ContainedInVariant)
				{
					vt = (VT)this.m_br.ReadInt16();
					this.m_position += 2L;
				}
				else
				{
					type = Value.GetType();
					switch (Type.GetTypeCode(type))
					{
					case TypeCode.Object:
						if (type.IsValueType)
						{
							vt = VT.Structure;
							goto IL_D7;
						}
						vt = VT.Variant;
						goto IL_D7;
					case TypeCode.Boolean:
						vt = VT.Boolean;
						goto IL_D7;
					case TypeCode.Char:
						vt = VT.Char;
						goto IL_D7;
					case TypeCode.Byte:
						vt = VT.Byte;
						goto IL_D7;
					case TypeCode.Int16:
						vt = VT.Short;
						goto IL_D7;
					case TypeCode.Int32:
						vt = VT.Integer;
						goto IL_D7;
					case TypeCode.Int64:
						vt = VT.Long;
						goto IL_D7;
					case TypeCode.Single:
						vt = VT.Single;
						goto IL_D7;
					case TypeCode.Double:
						vt = VT.Double;
						goto IL_D7;
					case TypeCode.Decimal:
						vt = VT.Decimal;
						goto IL_D7;
					case TypeCode.DateTime:
						vt = VT.Date;
						goto IL_D7;
					case TypeCode.String:
						vt = VT.String;
						goto IL_D7;
					}
					vt = VT.Variant;
				}
				IL_D7:
				if ((vt & VT.Array) != VT.Empty)
				{
					Array array = null;
					VT vtype = vt ^ VT.Array;
					this.GetDynamicArray(ref array, this.ComTypeFromVT(vtype), -1);
					Value = array;
				}
				else if (vt == VT.String)
				{
					Value = this.GetLengthPrefixedString(0L);
				}
				else if (vt == VT.Short)
				{
					Value = this.GetShort(0L);
				}
				else if (vt == VT.Integer)
				{
					Value = this.GetInteger(0L);
				}
				else if (vt == VT.Long)
				{
					Value = this.GetLong(0L);
				}
				else if (vt == VT.Byte)
				{
					Value = this.GetByte(0L);
				}
				else if (vt == VT.Date)
				{
					Value = this.GetDate(0L);
				}
				else if (vt == VT.Double)
				{
					Value = this.GetDouble(0L);
				}
				else if (vt == VT.Single)
				{
					Value = this.GetSingle(0L);
				}
				else if (vt == VT.Currency)
				{
					Value = this.GetCurrency(0L);
				}
				else if (vt == VT.Decimal)
				{
					Value = this.GetDecimal(0L);
				}
				else if (vt == VT.Boolean)
				{
					Value = this.GetBoolean(0L);
				}
				else if (vt == VT.Char)
				{
					Value = this.GetChar(0L);
				}
				else if (vt == VT.Structure)
				{
					ValueType valueType = (ValueType)Value;
					this.GetRecord(0L, ref valueType, false);
					Value = valueType;
				}
				else if (vt == VT.DBNull && ContainedInVariant)
				{
					Value = DBNull.Value;
				}
				else
				{
					if (vt == VT.DBNull)
					{
						throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
						{
							"DBNull"
						})), 5);
					}
					if (vt == VT.Empty)
					{
						Value = null;
					}
					else
					{
						if (vt == VT.Currency)
						{
							throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
							{
								"Currency"
							})), 5);
						}
						throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
						{
							type.FullName
						})), 5);
					}
				}
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00036F84 File Offset: 0x00035F84
		internal override void Get(ref ValueType Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			this.GetRecord(RecordNumber, ref Value, false);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00036F98 File Offset: 0x00035F98
		internal override void Get(ref Array Value, long RecordNumber = 0L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			this.ValidateReadable();
			if (Value == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_ArrayNotInitialized"));
			}
			Type elementType = Value.GetType().GetElementType();
			int num = -1;
			int rank = Value.Rank;
			int secondBound = -1;
			this.SetRecord(RecordNumber);
			if (this.m_file.Position >= this.m_file.Length)
			{
				return;
			}
			if (StringIsFixedLength && elementType == typeof(string))
			{
				object value;
				if (rank == 1)
				{
					value = Value.GetValue(0);
				}
				else
				{
					if (rank != 2)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_UnsupportedArrayDimensions"));
					}
					value = Value.GetValue(0, 0);
				}
				if (value == null)
				{
					num = 0;
				}
				else
				{
					num = ((string)value).Length;
				}
				if (num == 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidFixedLengthString"));
				}
			}
			if (ArrayIsDynamic)
			{
				Value = this.GetArrayDesc(elementType);
				rank = Value.Rank;
			}
			int upperBound = Value.GetUpperBound(0);
			if (rank != 1)
			{
				if (rank != 2)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_UnsupportedArrayDimensions"));
				}
				secondBound = Value.GetUpperBound(1);
			}
			if (ArrayIsDynamic)
			{
				this.GetArrayData(Value, elementType, upperBound, secondBound, num);
			}
			else
			{
				this.GetFixedArray(RecordNumber, ref Value, elementType, upperBound, secondBound, num);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000370C8 File Offset: 0x000360C8
		internal override void Get(ref bool Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetBoolean(RecordNumber);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000370DC File Offset: 0x000360DC
		internal override void Get(ref byte Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetByte(RecordNumber);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000370F0 File Offset: 0x000360F0
		internal override void Get(ref short Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetShort(RecordNumber);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00037104 File Offset: 0x00036104
		internal override void Get(ref int Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetInteger(RecordNumber);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00037118 File Offset: 0x00036118
		internal override void Get(ref long Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetLong(RecordNumber);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0003712C File Offset: 0x0003612C
		internal override void Get(ref char Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetChar(RecordNumber);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00037140 File Offset: 0x00036140
		internal override void Get(ref float Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetSingle(RecordNumber);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00037154 File Offset: 0x00036154
		internal override void Get(ref double Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetDouble(RecordNumber);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00037168 File Offset: 0x00036168
		internal override void Get(ref decimal Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetCurrency(RecordNumber);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00037180 File Offset: 0x00036180
		internal override void Get(ref string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			this.ValidateReadable();
			if (StringIsFixedLength)
			{
				int byteLength;
				if (Value == null)
				{
					byteLength = 0;
				}
				else
				{
					byteLength = this.m_Encoding.GetByteCount(Value);
				}
				Value = this.GetFixedLengthString(RecordNumber, byteLength);
			}
			else
			{
				Value = this.GetLengthPrefixedString(RecordNumber);
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x000371C4 File Offset: 0x000361C4
		internal override void Get(ref DateTime Value, long RecordNumber = 0L)
		{
			this.ValidateReadable();
			Value = this.GetDate(RecordNumber);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000371DC File Offset: 0x000361DC
		internal override void PutObject(object Value, long RecordNumber = 0L, bool ContainedInVariant = true)
		{
			this.ValidateWriteable();
			if (Value == null)
			{
				this.PutEmpty(RecordNumber);
				return;
			}
			Type type = Value.GetType();
			if (type == null)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
				{
					"Empty"
				})), 5);
			}
			if (type.IsArray)
			{
				this.PutDynamicArray(RecordNumber, (Array)Value, true, -1);
				return;
			}
			if (type.IsEnum)
			{
				type = Enum.GetUnderlyingType(type);
			}
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.DBNull:
				this.PutShort(RecordNumber, 1, false);
				return;
			case TypeCode.Boolean:
				this.PutBoolean(RecordNumber, BooleanType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Char:
				this.PutChar(RecordNumber, CharType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Byte:
				this.PutByte(RecordNumber, ByteType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Int16:
				this.PutShort(RecordNumber, ShortType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Int32:
				this.PutInteger(RecordNumber, IntegerType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Int64:
				this.PutLong(RecordNumber, LongType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Single:
				this.PutSingle(RecordNumber, SingleType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Double:
				this.PutDouble(RecordNumber, DoubleType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.Decimal:
				this.PutDecimal(RecordNumber, DecimalType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.DateTime:
				this.PutDate(RecordNumber, DateType.FromObject(Value), ContainedInVariant);
				return;
			case TypeCode.String:
				this.PutVariantString(RecordNumber, Value.ToString());
				return;
			}
			if (type == typeof(Missing))
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
				{
					"Missing"
				})), 5);
			}
			if (type.IsValueType && !ContainedInVariant)
			{
				this.PutRecord(RecordNumber, (ValueType)Value);
				return;
			}
			if (ContainedInVariant && type.IsValueType)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PutObjectOfValueType1", new string[]
				{
					Utils.VBFriendlyName(type, Value)
				})), 5);
			}
			throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
			{
				Utils.VBFriendlyName(type, Value)
			})), 5);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00037400 File Offset: 0x00036400
		internal override void Put(ValueType Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutRecord(RecordNumber, Value);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00037410 File Offset: 0x00036410
		internal override void Put(Array Value, long RecordNumber = 0L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			this.ValidateWriteable();
			if (Value == null)
			{
				this.PutEmpty(RecordNumber);
				return;
			}
			int upperBound = Value.GetUpperBound(0);
			int secondBound = -1;
			int fixedStringLength = -1;
			if (Value.Rank == 2)
			{
				secondBound = Value.GetUpperBound(1);
			}
			if (StringIsFixedLength)
			{
				fixedStringLength = 0;
			}
			Type elementType = Value.GetType().GetElementType();
			if (ArrayIsDynamic)
			{
				this.PutDynamicArray(RecordNumber, Value, false, fixedStringLength);
			}
			else
			{
				this.PutFixedArray(RecordNumber, Value, elementType, fixedStringLength, upperBound, secondBound);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00037478 File Offset: 0x00036478
		internal override void Put(bool Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutBoolean(RecordNumber, Value, false);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0003748C File Offset: 0x0003648C
		internal override void Put(byte Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutByte(RecordNumber, Value, false);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000374A0 File Offset: 0x000364A0
		internal override void Put(short Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutShort(RecordNumber, Value, false);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x000374B4 File Offset: 0x000364B4
		internal override void Put(int Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutInteger(RecordNumber, Value, false);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000374C8 File Offset: 0x000364C8
		internal override void Put(long Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutLong(RecordNumber, Value, false);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x000374DC File Offset: 0x000364DC
		internal override void Put(char Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutChar(RecordNumber, Value, false);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x000374F0 File Offset: 0x000364F0
		internal override void Put(float Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutSingle(RecordNumber, Value, false);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00037504 File Offset: 0x00036504
		internal override void Put(double Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutDouble(RecordNumber, Value, false);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00037518 File Offset: 0x00036518
		internal override void Put(decimal Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutCurrency(RecordNumber, Value, false);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0003752C File Offset: 0x0003652C
		internal override void Put(string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			this.ValidateWriteable();
			if (StringIsFixedLength)
			{
				this.PutString(RecordNumber, Value);
			}
			else
			{
				this.PutStringWithLength(RecordNumber, Value);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0003754C File Offset: 0x0003654C
		internal override void Put(DateTime Value, long RecordNumber = 0L)
		{
			this.ValidateWriteable();
			this.PutDate(RecordNumber, Value, false);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00037560 File Offset: 0x00036560
		protected void ValidateWriteable()
		{
			if (this.m_access != OpenAccess.ReadWrite && this.m_access != OpenAccess.Write)
			{
				throw ExceptionUtils.VbMakeExceptionEx(75, Utils.GetResourceString("FileOpenedNoWrite"));
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00037588 File Offset: 0x00036588
		protected void ValidateReadable()
		{
			if (this.m_access != OpenAccess.ReadWrite && this.m_access != OpenAccess.Read)
			{
				throw ExceptionUtils.VbMakeExceptionEx(75, Utils.GetResourceString("FileOpenedNoRead"));
			}
		}
	}
}
