using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000C3 RID: 195
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal abstract class VB6File
	{
		// Token: 0x0600068F RID: 1679 RVA: 0x00033274 File Offset: 0x00032274
		protected VB6File()
		{
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0003327C File Offset: 0x0003227C
		protected VB6File(string sPath, OpenAccess access, OpenShare share, int lRecordLen)
		{
			if (access != OpenAccess.Read && access != OpenAccess.ReadWrite && access != OpenAccess.Write)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Access"
				}));
			}
			this.m_access = access;
			if (share != OpenShare.Shared && share != OpenShare.LockRead && share != OpenShare.LockReadWrite && share != OpenShare.LockWrite)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Share"
				}));
			}
			this.m_share = share;
			this.m_lRecordLen = lRecordLen;
			this.m_sFullPath = new FileInfo(sPath).FullName;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00033314 File Offset: 0x00032314
		internal string GetAbsolutePath()
		{
			return this.m_sFullPath;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00033328 File Offset: 0x00032328
		internal virtual void OpenFile()
		{
			try
			{
				if (File.Exists(this.m_sFullPath))
				{
					this.m_file = new FileStream(this.m_sFullPath, FileMode.Open, (FileAccess)this.m_access, (FileShare)this.m_share);
				}
				else
				{
					this.m_file = new FileStream(this.m_sFullPath, FileMode.Create, (FileAccess)this.m_access, (FileShare)this.m_share);
				}
			}
			catch (SecurityException ex)
			{
				throw ExceptionUtils.VbMakeException(53);
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0003339C File Offset: 0x0003239C
		internal virtual void CloseFile()
		{
			this.CloseTheFile();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000333A4 File Offset: 0x000323A4
		protected void CloseTheFile()
		{
			if (this.m_sw != null)
			{
				this.m_sw.Close();
				this.m_sw = null;
			}
			if (this.m_sr != null)
			{
				this.m_sr.Close();
				this.m_sr = null;
			}
			if (this.m_file != null)
			{
				this.m_file.Close();
				this.m_file = null;
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00033404 File Offset: 0x00032404
		internal int GetColumn()
		{
			return this.m_lCurrentColumn;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00033418 File Offset: 0x00032418
		internal void SetColumn(int lColumn)
		{
			checked
			{
				if (this.m_lWidth != 0 && this.m_lCurrentColumn != 0 && lColumn + 14 > this.m_lWidth)
				{
					this.WriteLine(null);
				}
				else
				{
					this.SPC(lColumn - this.m_lCurrentColumn);
				}
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00033450 File Offset: 0x00032450
		internal int GetWidth()
		{
			return this.m_lWidth;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00033464 File Offset: 0x00032464
		internal void SetWidth(int RecordWidth)
		{
			if (RecordWidth < 0 || RecordWidth > 255)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			this.m_lWidth = RecordWidth;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00033480 File Offset: 0x00032480
		internal virtual void WriteLine(string s)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0003348C File Offset: 0x0003248C
		internal virtual void WriteString(string s)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00033498 File Offset: 0x00032498
		internal virtual bool EOF()
		{
			return this.m_eof;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000334AC File Offset: 0x000324AC
		internal long LOF()
		{
			return this.m_file.Length;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000334C4 File Offset: 0x000324C4
		internal virtual long LOC()
		{
			checked
			{
				if (this.m_lRecordLen == -1 || this.GetMode() != OpenMode.Random)
				{
					return this.m_position + 1L;
				}
				if (this.m_lRecordLen == 0)
				{
					throw ExceptionUtils.VbMakeException(51);
				}
				long position = this.m_position;
				if (position == 0L)
				{
					return 0L;
				}
				return this.m_position / unchecked((long)this.m_lRecordLen) + 1L;
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00033520 File Offset: 0x00032520
		internal virtual StreamReader GetStreamReader()
		{
			return this.m_sr;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00033534 File Offset: 0x00032534
		internal void SetRecord(long RecordNumber)
		{
			if (this.m_lRecordLen == 0)
			{
				return;
			}
			if (RecordNumber == 0L)
			{
				return;
			}
			checked
			{
				long num;
				if (this.m_lRecordLen == -1)
				{
					if (RecordNumber == -1L)
					{
						return;
					}
					num = RecordNumber - 1L;
				}
				else if (RecordNumber == -1L)
				{
					num = this.GetPos();
					if (num == 0L)
					{
						this.m_lRecordStart = 0L;
						return;
					}
					if (num % unchecked((long)this.m_lRecordLen) == 0L)
					{
						this.m_lRecordStart = num;
						return;
					}
					num = unchecked((long)this.m_lRecordLen) * (num / unchecked((long)this.m_lRecordLen) + 1L);
				}
				else if (RecordNumber != 0L)
				{
					if (this.m_lRecordLen == -1)
					{
						num = RecordNumber;
					}
					else
					{
						num = (RecordNumber - 1L) * unchecked((long)this.m_lRecordLen);
					}
				}
				this.SeekOffset(num);
				this.m_lRecordStart = num;
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000335DC File Offset: 0x000325DC
		internal virtual void Seek(long BaseOnePosition)
		{
			if (BaseOnePosition <= 0L)
			{
				throw ExceptionUtils.VbMakeException(63);
			}
			long num = checked(BaseOnePosition - 1L);
			if (num > this.m_file.Length)
			{
				this.m_file.SetLength(num);
			}
			this.m_file.Position = num;
			this.m_position = num;
			this.m_eof = (this.m_position >= this.m_file.Length);
			if (this.m_sr != null)
			{
				this.m_sr.DiscardBufferedData();
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00033658 File Offset: 0x00032658
		internal virtual long Seek()
		{
			return checked(this.m_position + 1L);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00033670 File Offset: 0x00032670
		internal void SeekOffset(long offset)
		{
			this.m_position = offset;
			this.m_file.Position = offset;
			if (this.m_sr != null)
			{
				this.m_sr.DiscardBufferedData();
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00033698 File Offset: 0x00032698
		internal long GetPos()
		{
			return this.m_position;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000336AC File Offset: 0x000326AC
		internal virtual void Lock()
		{
			this.m_file.Lock(0L, 2147483647L);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x000336C4 File Offset: 0x000326C4
		internal virtual void Unlock()
		{
			this.m_file.Unlock(0L, 2147483647L);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000336DC File Offset: 0x000326DC
		internal virtual void Lock(long Record)
		{
			if (this.m_lRecordLen == -1)
			{
				this.m_file.Lock(checked(Record - 1L), 1L);
			}
			else
			{
				this.m_file.Lock(checked((Record - 1L) * unchecked((long)this.m_lRecordLen)), (long)this.m_lRecordLen);
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00033718 File Offset: 0x00032718
		internal virtual void Unlock(long Record)
		{
			if (this.m_lRecordLen == -1)
			{
				this.m_file.Unlock(checked(Record - 1L), 1L);
			}
			else
			{
				this.m_file.Unlock(checked((Record - 1L) * unchecked((long)this.m_lRecordLen)), (long)this.m_lRecordLen);
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00033754 File Offset: 0x00032754
		internal virtual void Lock(long RecordStart, long RecordEnd)
		{
			checked
			{
				if (this.m_lRecordLen == -1)
				{
					this.m_file.Lock(RecordStart - 1L, RecordEnd - RecordStart + 1L);
				}
				else
				{
					this.m_file.Lock((RecordStart - 1L) * unchecked((long)this.m_lRecordLen), (RecordEnd - RecordStart + 1L) * unchecked((long)this.m_lRecordLen));
				}
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000337A8 File Offset: 0x000327A8
		internal virtual void Unlock(long RecordStart, long RecordEnd)
		{
			checked
			{
				if (this.m_lRecordLen == -1)
				{
					this.m_file.Unlock(RecordStart - 1L, RecordEnd - RecordStart + 1L);
				}
				else
				{
					this.m_file.Unlock((RecordStart - 1L) * unchecked((long)this.m_lRecordLen), (RecordEnd - RecordStart + 1L) * unchecked((long)this.m_lRecordLen));
				}
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000337FC File Offset: 0x000327FC
		internal string LineInput()
		{
			this.ValidateReadable();
			string text = this.m_sr.ReadLine();
			if (text == null)
			{
				text = "";
			}
			checked
			{
				this.m_position += unchecked((long)(checked(this.m_Encoding.GetByteCount(text) + 2)));
				this.m_eof = this.CheckEOF(this.m_sr.Peek());
				return text;
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00033858 File Offset: 0x00032858
		internal virtual bool CanInput()
		{
			return false;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00033868 File Offset: 0x00032868
		internal virtual bool CanWrite()
		{
			return false;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00033878 File Offset: 0x00032878
		protected virtual void InputObject(ref object Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00033884 File Offset: 0x00032884
		protected virtual string InputStr()
		{
			this.ValidateReadable();
			int num = this.SkipWhiteSpaceEOF();
			checked
			{
				string result;
				if (num == 34)
				{
					num = this.m_sr.Read();
					this.m_position += 1L;
					result = this.ReadInField(1);
				}
				else
				{
					result = this.ReadInField(2);
				}
				this.SkipTrailingWhiteSpace();
				return result;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000338D8 File Offset: 0x000328D8
		protected virtual object InputNum(VariantType vt)
		{
			this.ValidateReadable();
			this.SkipWhiteSpaceEOF();
			string text = this.ReadInField(3);
			object result = text;
			this.SkipTrailingWhiteSpace();
			return result;
		}

		// Token: 0x060006B0 RID: 1712
		public abstract OpenMode GetMode();

		// Token: 0x060006B1 RID: 1713 RVA: 0x00033904 File Offset: 0x00032904
		internal string InputString(int lLen)
		{
			this.ValidateReadable();
			StringBuilder stringBuilder = new StringBuilder(lLen);
			OpenMode mode = this.GetMode();
			checked
			{
				for (int i = 1; i <= lLen; i++)
				{
					int num;
					if (mode == OpenMode.Binary)
					{
						num = this.m_br.Read();
						this.m_position += 1L;
						if (num == -1)
						{
							break;
						}
					}
					else
					{
						if (mode != OpenMode.Input)
						{
							throw ExceptionUtils.VbMakeException(54);
						}
						num = this.m_sr.Read();
						this.m_position += 1L;
						if (num == -1 | num == 26)
						{
							this.m_eof = true;
							throw ExceptionUtils.VbMakeException(62);
						}
					}
					if (num != 0)
					{
						stringBuilder.Append(Strings.ChrW(num));
					}
				}
				if (mode == OpenMode.Binary)
				{
					this.m_eof = (this.m_br.PeekChar() == -1);
				}
				else
				{
					this.m_eof = this.CheckEOF(this.m_sr.Peek());
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000339EC File Offset: 0x000329EC
		internal void SPC(int iCount)
		{
			if (iCount <= 0)
			{
				return;
			}
			int num = this.GetColumn();
			int width = this.GetWidth();
			checked
			{
				if (width != 0)
				{
					if (iCount >= width)
					{
						iCount %= width;
					}
					if (iCount + num > width)
					{
						iCount -= width - num;
						goto IL_38;
					}
				}
				iCount += num;
				if (iCount >= num)
				{
					goto IL_41;
				}
				IL_38:
				this.WriteLine(null);
				num = 0;
				IL_41:
				if (iCount > num)
				{
					string s = new string(' ', iCount - num);
					this.WriteString(s);
				}
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00033A50 File Offset: 0x00032A50
		internal void Tab(int Column)
		{
			if (Column < 1)
			{
				Column = 1;
			}
			checked
			{
				Column--;
				int num = this.GetColumn();
				int width = this.GetWidth();
				if (width != 0 && Column >= width)
				{
					Column %= width;
				}
				if (Column < num)
				{
					this.WriteLine(null);
					num = 0;
				}
				if (Column > num)
				{
					string s = new string(' ', Column - num);
					this.WriteString(s);
				}
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00033AA8 File Offset: 0x00032AA8
		internal void SetPrintMode()
		{
			OpenMode mode = this.GetMode();
			if (mode == OpenMode.Input || mode == OpenMode.Binary || mode == OpenMode.Random)
			{
				throw ExceptionUtils.VbMakeException(54);
			}
			this.m_bPrint = true;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00033AD8 File Offset: 0x00032AD8
		internal static VT VTType(object VarName)
		{
			if (VarName == null)
			{
				return VT.Variant;
			}
			return VB6File.VTFromComType(VarName.GetType());
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00033AF8 File Offset: 0x00032AF8
		internal static VT VTFromComType(Type typ)
		{
			if (typ == null)
			{
				return VT.Variant;
			}
			if (typ.IsArray)
			{
				typ = typ.GetElementType();
				if (typ.IsArray)
				{
					return (VT)8204;
				}
				VT vt = VB6File.VTFromComType(typ);
				if ((vt & VT.Array) != VT.Empty)
				{
					return (VT)8204;
				}
				return vt | VT.Array;
			}
			else
			{
				if (typ.IsEnum)
				{
					typ = Enum.GetUnderlyingType(typ);
				}
				if (typ == null)
				{
					return VT.Empty;
				}
				switch (Type.GetTypeCode(typ))
				{
				case TypeCode.DBNull:
					return VT.DBNull;
				case TypeCode.Boolean:
					return VT.Boolean;
				case TypeCode.Char:
					return VT.Char;
				case TypeCode.Byte:
					return VT.Byte;
				case TypeCode.Int16:
					return VT.Short;
				case TypeCode.Int32:
					return VT.Integer;
				case TypeCode.Int64:
					return VT.Long;
				case TypeCode.Single:
					return VT.Single;
				case TypeCode.Double:
					return VT.Double;
				case TypeCode.Decimal:
					return VT.Decimal;
				case TypeCode.DateTime:
					return VT.Date;
				case TypeCode.String:
					return VT.String;
				}
				if (typ == typeof(Missing))
				{
					return VT.Error;
				}
				if (typ == typeof(Exception) || typ.IsSubclassOf(typeof(Exception)))
				{
					return VT.Error;
				}
				if (typ.IsValueType)
				{
					return VT.Structure;
				}
				return VT.Variant;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00033C0C File Offset: 0x00032C0C
		internal void PutFixedArray(long RecordNumber, Array arr, Type ElementType, int FixedStringLength = -1, int FirstBound = -1, int SecondBound = -1)
		{
			this.SetRecord(RecordNumber);
			if (ElementType == null)
			{
				ElementType = arr.GetType().GetElementType();
			}
			this.PutArrayData(arr, ElementType, FixedStringLength, FirstBound, SecondBound);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00033C34 File Offset: 0x00032C34
		internal void PutDynamicArray(long RecordNumber, Array arr, bool ContainedInVariant = true, int FixedStringLength = -1)
		{
			int num;
			int upperBound;
			if (arr == null)
			{
				num = 0;
			}
			else
			{
				num = arr.Rank;
				upperBound = arr.GetUpperBound(0);
			}
			int secondBound;
			if (num == 1)
			{
				secondBound = -1;
			}
			else if (num == 2)
			{
				secondBound = arr.GetUpperBound(1);
			}
			else if (num != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_UnsupportedArrayDimensions"));
			}
			this.SetRecord(RecordNumber);
			checked
			{
				if (ContainedInVariant)
				{
					VT vt = VB6File.VTType(arr);
					this.m_bw.Write((short)vt);
					this.m_position += 2L;
					if ((vt & VT.Array) == VT.Empty)
					{
						throw ExceptionUtils.VbMakeException(458);
					}
				}
				this.PutArrayDesc(arr);
				if (num != 0)
				{
					this.PutArrayData(arr, arr.GetType().GetElementType(), FixedStringLength, upperBound, secondBound);
				}
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00033CE4 File Offset: 0x00032CE4
		internal void LengthCheck(int Length)
		{
			if (this.m_lRecordLen == -1)
			{
				return;
			}
			if (Length > this.m_lRecordLen)
			{
				throw ExceptionUtils.VbMakeException(59);
			}
			if (checked(this.GetPos() + unchecked((long)Length) > this.m_lRecordStart + unchecked((long)this.m_lRecordLen)))
			{
				throw ExceptionUtils.VbMakeException(59);
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00033D24 File Offset: 0x00032D24
		internal void PutFixedLengthString(long RecordNumber, string s, int lengthToWrite)
		{
			char character = ' ';
			if (s == null)
			{
				s = "";
			}
			if (Operators.CompareString(s, "", false) == 0)
			{
				character = '\0';
			}
			int byteCount = this.m_Encoding.GetByteCount(s);
			checked
			{
				if (byteCount > lengthToWrite)
				{
					if (byteCount == s.Length)
					{
						s = Strings.Left(s, lengthToWrite);
					}
					else
					{
						byte[] bytes = this.m_Encoding.GetBytes(s);
						s = this.m_Encoding.GetString(bytes, 0, lengthToWrite);
						byteCount = this.m_Encoding.GetByteCount(s);
						if (byteCount > lengthToWrite)
						{
							for (int i = lengthToWrite - 1; i >= 0; i += -1)
							{
								bytes[i] = 0;
								s = this.m_Encoding.GetString(bytes, 0, lengthToWrite);
								byteCount = this.m_Encoding.GetByteCount(s);
								if (byteCount <= lengthToWrite)
								{
									break;
								}
							}
						}
					}
				}
				if (byteCount < lengthToWrite)
				{
					s += Strings.StrDup(lengthToWrite - byteCount, character);
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(lengthToWrite);
				this.m_sw.Write(s);
				this.m_position += unchecked((long)lengthToWrite);
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00033E14 File Offset: 0x00032E14
		internal void PutVariantString(long RecordNumber, string s)
		{
			if (s == null)
			{
				s = "";
			}
			int byteCount = this.m_Encoding.GetByteCount(s);
			this.SetRecord(RecordNumber);
			checked
			{
				this.LengthCheck(byteCount + 2 + 2);
				this.m_bw.Write(8);
				this.m_bw.Write((short)byteCount);
				if (byteCount != 0)
				{
					this.m_sw.Write(s);
				}
				this.m_position += unchecked((long)(checked(byteCount + 2 + 2)));
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00033E88 File Offset: 0x00032E88
		internal void PutString(long RecordNumber, string s)
		{
			if (s == null)
			{
				s = "";
			}
			int byteCount = this.m_Encoding.GetByteCount(s);
			this.SetRecord(RecordNumber);
			this.LengthCheck(byteCount);
			if (byteCount != 0)
			{
				this.m_sw.Write(s);
			}
			checked
			{
				this.m_position += unchecked((long)byteCount);
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00033EDC File Offset: 0x00032EDC
		internal void PutStringWithLength(long RecordNumber, string s)
		{
			if (s == null)
			{
				s = "";
			}
			int byteCount = this.m_Encoding.GetByteCount(s);
			this.SetRecord(RecordNumber);
			checked
			{
				this.LengthCheck(byteCount + 2);
				this.m_bw.Write((short)byteCount);
				if (byteCount != 0)
				{
					this.m_sw.Write(s);
				}
				this.m_position += unchecked((long)(checked(byteCount + 2)));
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00033F40 File Offset: 0x00032F40
		internal void PutDate(long RecordNumber, DateTime dt, bool ContainedInVariant = false)
		{
			int num = 8;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(7);
				}
				double value = dt.ToOADate();
				this.m_bw.Write(value);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00033F98 File Offset: 0x00032F98
		internal void PutShort(long RecordNumber, short i, bool ContainedInVariant = false)
		{
			int num = 2;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(2);
				}
				this.m_bw.Write(i);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00033FE8 File Offset: 0x00032FE8
		internal void PutInteger(long RecordNumber, int l, bool ContainedInVariant = false)
		{
			int num = 4;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(3);
				}
				this.m_bw.Write(l);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00034038 File Offset: 0x00033038
		internal void PutLong(long RecordNumber, long l, bool ContainedInVariant = false)
		{
			int num = 8;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(20);
				}
				this.m_bw.Write(l);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00034088 File Offset: 0x00033088
		internal void PutByte(long RecordNumber, byte byt, bool ContainedInVariant = false)
		{
			int num = 1;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(17);
				}
				this.m_bw.Write(byt);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000340D8 File Offset: 0x000330D8
		internal void PutChar(long RecordNumber, char ch, bool ContainedInVariant = false)
		{
			int num = 2;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(18);
				}
				this.m_bw.Write(ch);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00034128 File Offset: 0x00033128
		internal void PutSingle(long RecordNumber, float sng, bool ContainedInVariant = false)
		{
			int num = 4;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(4);
				}
				this.m_bw.Write(sng);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00034178 File Offset: 0x00033178
		internal void PutDouble(long RecordNumber, double dbl, bool ContainedInVariant = false)
		{
			int num = 8;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(5);
				}
				this.m_bw.Write(dbl);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000341C8 File Offset: 0x000331C8
		internal void PutEmpty(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			this.LengthCheck(2);
			this.m_bw.Write(0);
			checked
			{
				this.m_position += 2L;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000341F4 File Offset: 0x000331F4
		internal void PutBoolean(long RecordNumber, bool b, bool ContainedInVariant = false)
		{
			int num = 2;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(11);
				}
				if (b)
				{
					this.m_bw.Write(-1);
				}
				else
				{
					this.m_bw.Write(0);
				}
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00034254 File Offset: 0x00033254
		internal void PutDecimal(long RecordNumber, decimal dec, bool ContainedInVariant = false)
		{
			int num = 16;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(14);
				}
				int[] bits = decimal.GetBits(dec);
				byte value = (byte)((bits[3] & int.MaxValue) / 65536);
				int value2 = bits[0];
				int value3 = bits[1];
				int value4 = bits[2];
				byte value5;
				if ((bits[3] & -2147483648) != 0)
				{
					value5 = 128;
				}
				this.m_bw.Write(14);
				this.m_bw.Write(value);
				this.m_bw.Write(value5);
				this.m_bw.Write(value4);
				this.m_bw.Write(value2);
				this.m_bw.Write(value3);
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00034320 File Offset: 0x00033320
		internal void PutCurrency(long RecordNumber, decimal dec, bool ContainedInVariant = false)
		{
			int num = 16;
			checked
			{
				if (ContainedInVariant)
				{
					num += 2;
				}
				this.SetRecord(RecordNumber);
				this.LengthCheck(num);
				if (ContainedInVariant)
				{
					this.m_bw.Write(6);
				}
				this.m_bw.Write(decimal.ToOACurrency(dec));
				this.m_position += unchecked((long)num);
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00034374 File Offset: 0x00033374
		internal void PutRecord(long RecordNumber, ValueType o)
		{
			if (o == null)
			{
				throw new NullReferenceException();
			}
			this.SetRecord(RecordNumber);
			PutHandler putHandler = new PutHandler(this);
			IRecordEnum recordEnum = putHandler;
			if (recordEnum == null)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			StructUtils.EnumerateUDT(o, recordEnum, false);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x000343B0 File Offset: 0x000333B0
		internal Type ComTypeFromVT(VT vtype)
		{
			switch (vtype)
			{
			case VT.Empty:
				return null;
			case VT.DBNull:
				return typeof(DBNull);
			case VT.Short:
				return typeof(short);
			case VT.Integer:
				return typeof(int);
			case VT.Single:
				return typeof(float);
			case VT.Double:
				return typeof(double);
			case VT.Date:
				return typeof(DateTime);
			case VT.String:
				return typeof(string);
			case VT.Error:
				return typeof(Exception);
			case VT.Boolean:
				return typeof(bool);
			case VT.Variant:
				return typeof(object);
			case VT.Decimal:
				return typeof(decimal);
			case VT.Byte:
				return typeof(byte);
			case VT.Char:
				return typeof(char);
			case VT.Long:
				return typeof(long);
			}
			throw ExceptionUtils.VbMakeException(458);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000344C4 File Offset: 0x000334C4
		internal void GetFixedArray(long RecordNumber, ref Array arr, Type FieldType, int FirstBound = -1, int SecondBound = -1, int FixedStringLength = -1)
		{
			checked
			{
				if (SecondBound == -1)
				{
					arr = Array.CreateInstance(FieldType, FirstBound + 1);
				}
				else
				{
					arr = Array.CreateInstance(FieldType, FirstBound + 1, SecondBound + 1);
				}
				this.SetRecord(RecordNumber);
				this.GetArrayData(arr, FieldType, FirstBound, SecondBound, FixedStringLength);
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00034500 File Offset: 0x00033500
		internal void GetDynamicArray(ref Array arr, Type t, int FixedStringLength = -1)
		{
			arr = this.GetArrayDesc(t);
			int rank = arr.Rank;
			int upperBound = arr.GetUpperBound(0);
			int secondBound;
			if (rank == 1)
			{
				secondBound = -1;
			}
			else
			{
				secondBound = arr.GetUpperBound(1);
			}
			this.GetArrayData(arr, t, upperBound, secondBound, FixedStringLength);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00034544 File Offset: 0x00033544
		private void PutArrayDesc(Array arr)
		{
			checked
			{
				short num;
				if (arr == null)
				{
					num = 0;
				}
				else
				{
					num = (short)arr.Rank;
				}
				this.m_bw.Write(num);
				this.m_position += 2L;
				if (num == 0)
				{
					return;
				}
				int num2 = 0;
				int num3 = (int)(num - 1);
				for (int i = num2; i <= num3; i++)
				{
					this.m_bw.Write(arr.GetLength(i));
					this.m_bw.Write(arr.GetLowerBound(i));
					this.m_position += 8L;
				}
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000345C4 File Offset: 0x000335C4
		internal Array GetArrayDesc(Type typ)
		{
			int num = (int)this.m_br.ReadInt16();
			checked
			{
				this.m_position += 2L;
				if (num == 0)
				{
					return Array.CreateInstance(typ, 0);
				}
				int[] array = new int[num - 1 + 1];
				int[] array2 = new int[num - 1 + 1];
				int num2 = 0;
				int num3 = num - 1;
				for (int i = num2; i <= num3; i++)
				{
					array[i] = this.m_br.ReadInt32();
					array2[i] = this.m_br.ReadInt32();
					this.m_position += 8L;
				}
				return Array.CreateInstance(typ, array, array2);
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00034658 File Offset: 0x00033658
		internal virtual string GetLengthPrefixedString(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			if (this.EOF())
			{
				return "";
			}
			return this.ReadString();
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00034680 File Offset: 0x00033680
		internal virtual string GetFixedLengthString(long RecordNumber, int ByteLength)
		{
			this.SetRecord(RecordNumber);
			return this.ReadString(ByteLength);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0003469C File Offset: 0x0003369C
		protected string ReadString(int ByteLength)
		{
			if (ByteLength == 0)
			{
				return null;
			}
			byte[] bytes = this.m_br.ReadBytes(ByteLength);
			checked
			{
				this.m_position += unchecked((long)ByteLength);
				return this.m_Encoding.GetString(bytes);
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000346D8 File Offset: 0x000336D8
		protected string ReadString()
		{
			int num = (int)this.m_br.ReadInt16();
			checked
			{
				this.m_position += 2L;
				if (num == 0)
				{
					return null;
				}
				this.LengthCheck(num);
				return this.ReadString(num);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00034714 File Offset: 0x00033714
		internal DateTime GetDate(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			double d = this.m_br.ReadDouble();
			checked
			{
				this.m_position += 8L;
				return DateTime.FromOADate(d);
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0003474C File Offset: 0x0003374C
		internal short GetShort(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			short result = this.m_br.ReadInt16();
			checked
			{
				this.m_position += 2L;
				return result;
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0003477C File Offset: 0x0003377C
		internal int GetInteger(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			int result = this.m_br.ReadInt32();
			checked
			{
				this.m_position += 4L;
				return result;
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000347AC File Offset: 0x000337AC
		internal long GetLong(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			long result = this.m_br.ReadInt64();
			checked
			{
				this.m_position += 8L;
				return result;
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x000347DC File Offset: 0x000337DC
		internal byte GetByte(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			byte result = this.m_br.ReadByte();
			checked
			{
				this.m_position += 1L;
				return result;
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0003480C File Offset: 0x0003380C
		internal char GetChar(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			char result = this.m_br.ReadChar();
			checked
			{
				this.m_position += 1L;
				return result;
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0003483C File Offset: 0x0003383C
		internal float GetSingle(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			float result = this.m_br.ReadSingle();
			checked
			{
				this.m_position += 4L;
				return result;
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0003486C File Offset: 0x0003386C
		internal double GetDouble(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			double result = this.m_br.ReadDouble();
			checked
			{
				this.m_position += 8L;
				return result;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0003489C File Offset: 0x0003389C
		internal decimal GetDecimal(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			int num = (int)this.m_br.ReadInt16();
			byte scale = this.m_br.ReadByte();
			byte b = this.m_br.ReadByte();
			int hi = this.m_br.ReadInt32();
			int lo = this.m_br.ReadInt32();
			int mid = this.m_br.ReadInt32();
			checked
			{
				this.m_position += 16L;
				bool isNegative;
				if (b != 0)
				{
					isNegative = true;
				}
				decimal result = new decimal(lo, mid, hi, isNegative, scale);
				return result;
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00034924 File Offset: 0x00033924
		internal decimal GetCurrency(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			long cy = this.m_br.ReadInt64();
			checked
			{
				this.m_position += 8L;
				return decimal.FromOACurrency(cy);
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0003495C File Offset: 0x0003395C
		internal bool GetBoolean(long RecordNumber)
		{
			this.SetRecord(RecordNumber);
			short num = this.m_br.ReadInt16();
			checked
			{
				this.m_position += 2L;
				return num != 0;
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00034994 File Offset: 0x00033994
		internal void GetRecord(long RecordNumber, ref ValueType o, bool ContainedInVariant = false)
		{
			if (o == null)
			{
				throw new NullReferenceException();
			}
			this.SetRecord(RecordNumber);
			GetHandler getHandler = new GetHandler(this);
			IRecordEnum recordEnum = getHandler;
			if (recordEnum == null)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			StructUtils.EnumerateUDT(o, recordEnum, true);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000349D0 File Offset: 0x000339D0
		internal void PutArrayData(Array arr, Type typ, int FixedStringLength, int FirstBound, int SecondBound)
		{
			string text = null;
			char[] buffer = null;
			int num;
			int num2;
			if (arr == null)
			{
				num = -1;
				num2 = -1;
			}
			else if (arr.GetUpperBound(0) > FirstBound)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_ArrayDimensionsDontMatch"));
			}
			if (typ == null)
			{
				typ = arr.GetType().GetElementType();
			}
			VT vt = VB6File.VTFromComType(typ);
			int num3;
			int num4;
			if (SecondBound == -1)
			{
				num3 = 0;
				num4 = FirstBound;
				if (arr != null)
				{
					num = arr.GetUpperBound(0);
				}
			}
			else
			{
				num3 = SecondBound;
				num4 = FirstBound;
				if (arr != null)
				{
					if (arr.Rank != 2 || arr.GetUpperBound(1) != SecondBound)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_ArrayDimensionsDontMatch"));
					}
					num = arr.GetUpperBound(0);
					num2 = arr.GetUpperBound(1);
				}
			}
			if (vt == VT.String)
			{
				if (FixedStringLength == 0)
				{
					object obj;
					if (SecondBound == -1)
					{
						obj = arr.GetValue(0);
					}
					else
					{
						obj = arr.GetValue(0, 0);
					}
					if (obj != null)
					{
						FixedStringLength = obj.ToString().Length;
					}
				}
				if (FixedStringLength == 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidFixedLengthString"));
				}
				if (FixedStringLength > 0)
				{
					text = Strings.StrDup(FixedStringLength, ' ');
					buffer = text.ToCharArray();
				}
			}
			int byteLength = this.GetByteLength(vt);
			checked
			{
				if (SecondBound == -1 && byteLength > 0 && num4 == num)
				{
					int num5 = byteLength * (num4 + 1);
					if (this.GetPos() + unchecked((long)num5) <= this.m_lRecordStart + unchecked((long)this.m_lRecordLen))
					{
						byte[] array = new byte[num5 - 1 + 1];
						Buffer.BlockCopy(arr, 0, array, 0, num5);
						this.m_bw.Write(array);
						this.m_position += unchecked((long)num5);
						return;
					}
				}
				int num6 = 0;
				int num7 = num3;
				for (int i = num6; i <= num7; i++)
				{
					int num8 = 0;
					int num9 = num4;
					int j = num8;
					while (j <= num9)
					{
						object obj;
						try
						{
							if (SecondBound == -1)
							{
								if (j > num)
								{
									obj = null;
								}
								else
								{
									obj = arr.GetValue(j);
								}
							}
							else if (j > num || i > num2)
							{
								obj = null;
							}
							else
							{
								obj = arr.GetValue(j, i);
							}
						}
						catch (IndexOutOfRangeException ex)
						{
							obj = 0;
						}
						switch (vt)
						{
						case VT.Empty:
						case VT.DBNull:
							break;
						case VT.Short:
							this.LengthCheck(2);
							this.m_bw.Write(ShortType.FromObject(obj));
							this.m_position += 2L;
							break;
						case VT.Integer:
							this.LengthCheck(4);
							this.m_bw.Write(IntegerType.FromObject(obj));
							this.m_position += 4L;
							break;
						case VT.Single:
							this.LengthCheck(4);
							this.m_bw.Write(SingleType.FromObject(obj));
							this.m_position += 4L;
							break;
						case VT.Double:
							this.LengthCheck(8);
							this.m_bw.Write(DoubleType.FromObject(obj));
							this.m_position += 8L;
							break;
						case VT.Currency:
						case (VT)9:
						case (VT)13:
						case (VT)15:
						case (VT)16:
						case (VT)19:
						case (VT)21:
						case (VT)22:
						case (VT)23:
						case (VT)24:
						case (VT)25:
						case (VT)26:
						case (VT)27:
						case (VT)28:
						case (VT)29:
						case (VT)30:
						case (VT)31:
						case (VT)32:
						case (VT)33:
						case (VT)34:
						case (VT)35:
							goto IL_58E;
						case VT.Date:
							this.LengthCheck(8);
							this.m_bw.Write(DateType.FromObject(obj).ToOADate());
							this.m_position += 8L;
							break;
						case VT.String:
						{
							string text2;
							int num10;
							if (obj == null)
							{
								if (FixedStringLength > 0)
								{
									text2 = text;
									num10 = FixedStringLength;
								}
								else
								{
									text2 = "";
									num10 = 0;
								}
							}
							else
							{
								text2 = obj.ToString();
								num10 = this.m_Encoding.GetByteCount(text2);
								if (FixedStringLength > 0 && num10 > FixedStringLength)
								{
									if (num10 == text2.Length)
									{
										text2 = Strings.Left(text2, FixedStringLength);
										num10 = FixedStringLength;
									}
									else
									{
										byte[] bytes = this.m_Encoding.GetBytes(text2);
										text2 = this.m_Encoding.GetString(bytes, 0, FixedStringLength);
										num10 = this.m_Encoding.GetByteCount(text2);
									}
								}
							}
							if (num10 > 32767)
							{
								throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("FileIO_StringLengthExceeded")), 5);
							}
							if (FixedStringLength > 0)
							{
								this.LengthCheck(FixedStringLength);
								this.m_sw.Write(text2);
								if (num10 < FixedStringLength)
								{
									this.m_sw.Write(buffer, 0, FixedStringLength - num10);
								}
								this.m_position += unchecked((long)FixedStringLength);
							}
							else
							{
								this.LengthCheck(num10 + 2);
								this.m_bw.Write((short)num10);
								this.m_sw.Write(text2);
								this.m_position += unchecked((long)(checked(2 + num10)));
							}
							break;
						}
						case VT.Error:
							throw ExceptionUtils.VbMakeException(13);
						case VT.Boolean:
						{
							this.LengthCheck(2);
							bool flag = BooleanType.FromObject(obj);
							if (flag)
							{
								this.m_bw.Write(-1);
							}
							else
							{
								this.m_bw.Write(0);
							}
							this.m_position += 2L;
							break;
						}
						case VT.Variant:
							this.PutObject(obj, 0L, true);
							break;
						case VT.Decimal:
							this.LengthCheck(8);
							this.m_bw.Write(decimal.ToOACurrency(DecimalType.FromObject(obj)));
							this.m_position += 8L;
							break;
						case VT.Byte:
							this.LengthCheck(1);
							this.m_bw.Write(ByteType.FromObject(obj));
							this.m_position += 1L;
							break;
						case VT.Char:
							this.LengthCheck(2);
							this.m_bw.Write(CharType.FromObject(obj));
							this.m_position += 2L;
							break;
						case VT.Long:
							this.LengthCheck(8);
							this.m_bw.Write(LongType.FromObject(obj));
							this.m_position += 8L;
							break;
						case VT.Structure:
							this.PutObject(obj, 0L, false);
							break;
						default:
							goto IL_58E;
						}
						j++;
						continue;
						IL_58E:
						if ((vt & VT.Array) != VT.Empty)
						{
							throw ExceptionUtils.VbMakeException(13);
						}
						throw ExceptionUtils.VbMakeException(458);
					}
				}
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00034FB8 File Offset: 0x00033FB8
		internal void GetArrayData(Array arr, Type typ, int FirstBound = -1, int SecondBound = -1, int FixedStringLength = -1)
		{
			object value = null;
			if (arr == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_ArrayNotInitialized"));
			}
			if (typ == null)
			{
				typ = arr.GetType().GetElementType();
			}
			VT vt = VB6File.VTFromComType(typ);
			int num;
			int num2;
			if (SecondBound == -1)
			{
				num = 0;
				num2 = FirstBound;
			}
			else
			{
				num = SecondBound;
				num2 = FirstBound;
			}
			int byteLength = this.GetByteLength(vt);
			checked
			{
				if (SecondBound == -1 && byteLength > 0 && num2 == arr.GetUpperBound(0))
				{
					int num3 = byteLength * (num2 + 1);
					if (num3 <= arr.Length * byteLength)
					{
						Buffer.BlockCopy(this.m_br.ReadBytes(num3), 0, arr, 0, num3);
						this.m_position += unchecked((long)num3);
						return;
					}
				}
				int num4 = 0;
				int num5 = num;
				for (int i = num4; i <= num5; i++)
				{
					int num6 = 0;
					int num7 = num2;
					int j = num6;
					while (j <= num7)
					{
						switch (vt)
						{
						case VT.Empty:
						case VT.DBNull:
							break;
						case VT.Short:
							value = this.m_br.ReadInt16();
							this.m_position += 2L;
							break;
						case VT.Integer:
							value = this.m_br.ReadInt32();
							this.m_position += 4L;
							break;
						case VT.Single:
							value = this.m_br.ReadSingle();
							this.m_position += 4L;
							break;
						case VT.Double:
							value = this.m_br.ReadDouble();
							this.m_position += 8L;
							break;
						case VT.Currency:
						case (VT)9:
						case (VT)13:
						case (VT)15:
						case (VT)16:
						case (VT)19:
						case (VT)21:
						case (VT)22:
						case (VT)23:
						case (VT)24:
						case (VT)25:
						case (VT)26:
						case (VT)27:
						case (VT)28:
						case (VT)29:
						case (VT)30:
						case (VT)31:
						case (VT)32:
						case (VT)33:
						case (VT)34:
						case (VT)35:
							goto IL_353;
						case VT.Date:
							value = DateTime.FromOADate(this.m_br.ReadDouble());
							this.m_position += 8L;
							break;
						case VT.String:
							if (FixedStringLength >= 0)
							{
								value = this.ReadString(FixedStringLength);
							}
							else
							{
								value = this.ReadString();
							}
							break;
						case VT.Error:
							break;
						case VT.Boolean:
							value = (this.m_br.ReadInt16() != 0);
							this.m_position += 2L;
							break;
						case VT.Variant:
							if (SecondBound == -1)
							{
								value = arr.GetValue(j);
							}
							else
							{
								value = arr.GetValue(j, i);
							}
							this.GetObject(ref value, 0L, true);
							break;
						case VT.Decimal:
						{
							long cy = this.m_br.ReadInt64();
							this.m_position += 8L;
							value = decimal.FromOACurrency(cy);
							break;
						}
						case VT.Byte:
							value = this.m_br.ReadByte();
							this.m_position += 1L;
							break;
						case VT.Char:
							value = this.m_br.ReadChar();
							this.m_position += 1L;
							break;
						case VT.Long:
							value = this.m_br.ReadInt64();
							this.m_position += 8L;
							break;
						case VT.Structure:
							if (SecondBound == -1)
							{
								value = arr.GetValue(j);
							}
							else
							{
								value = arr.GetValue(j, i);
							}
							this.GetObject(ref value, 0L, false);
							break;
						default:
							goto IL_353;
						}
						try
						{
							IL_3AA:
							if (SecondBound == -1)
							{
								arr.SetValue(value, j);
							}
							else
							{
								arr.SetValue(value, j, i);
							}
						}
						catch (IndexOutOfRangeException ex)
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_ArrayDimensionsDontMatch"));
						}
						j++;
						continue;
						IL_353:
						if ((vt & VT.Array) == VT.Empty)
						{
							throw ExceptionUtils.VbMakeException(458);
						}
						vt ^= VT.Array;
						if (vt == VT.Variant)
						{
							throw ExceptionUtils.VbMakeException(13);
						}
						if (vt > VT.Variant && vt != VT.Byte && vt != VT.Decimal && vt != VT.Char && vt != VT.Long)
						{
							throw ExceptionUtils.VbMakeException(458);
						}
						goto IL_3AA;
					}
				}
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000353C8 File Offset: 0x000343C8
		private int GetByteLength(VT vtype)
		{
			switch (vtype)
			{
			case VT.Short:
				return 2;
			case VT.Integer:
				return 4;
			case VT.Single:
				return 4;
			case VT.Double:
				return 8;
			case VT.Byte:
				return 1;
			case VT.Long:
				return 8;
			}
			return -1;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00035438 File Offset: 0x00034438
		private void PrintTab(TabInfo ti)
		{
			checked
			{
				if (ti.Column == -1)
				{
					int num = this.GetColumn();
					num += 14 - num % 14;
					this.SetColumn(num);
				}
				else
				{
					this.Tab((int)ti.Column);
				}
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00035478 File Offset: 0x00034478
		private string AddSpaces(string s)
		{
			string negativeSign = Thread.CurrentThread.CurrentCulture.NumberFormat.NegativeSign;
			if (negativeSign.Length == 1)
			{
				if (s[0] == negativeSign[0])
				{
					return s + " ";
				}
			}
			else if (Operators.CompareString(Strings.Left(s, negativeSign.Length), negativeSign, false) == 0)
			{
				return s + " ";
			}
			return " " + s + " ";
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x000354F4 File Offset: 0x000344F4
		internal void PrintLine(params object[] Output)
		{
			this.Print(Output);
			this.WriteLine(null);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00035504 File Offset: 0x00034504
		internal void Print(params object[] Output)
		{
			this.SetPrintMode();
			checked
			{
				if (Output != null)
				{
					if (Output.Length == 0)
					{
						return;
					}
					int upperBound = Output.GetUpperBound(0);
					int num = -1;
					int num2 = 0;
					int num3 = upperBound;
					int i = num2;
					while (i <= num3)
					{
						object obj = Output[i];
						Type type;
						if (obj == null)
						{
							type = null;
						}
						else
						{
							type = obj.GetType();
							if (type.IsEnum)
							{
								type = Enum.GetUnderlyingType(type);
							}
						}
						if (obj == null)
						{
						}
						string s;
						if (type == null)
						{
							s = "";
							goto IL_260;
						}
						switch (Type.GetTypeCode(type))
						{
						case TypeCode.DBNull:
							s = "Null";
							goto IL_260;
						case TypeCode.Boolean:
							s = StringType.FromBoolean(BooleanType.FromObject(obj));
							goto IL_260;
						case TypeCode.Char:
							s = StringType.FromChar(CharType.FromObject(obj));
							goto IL_260;
						case TypeCode.Byte:
							s = this.AddSpaces(StringType.FromByte(ByteType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Int16:
							s = this.AddSpaces(StringType.FromShort(ShortType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Int32:
							s = this.AddSpaces(StringType.FromInteger(IntegerType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Int64:
							s = this.AddSpaces(StringType.FromLong(LongType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Single:
							s = this.AddSpaces(StringType.FromSingle(SingleType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Double:
							s = this.AddSpaces(StringType.FromDouble(DoubleType.FromObject(obj)));
							goto IL_260;
						case TypeCode.Decimal:
							s = this.AddSpaces(StringType.FromDecimal(DecimalType.FromObject(obj)));
							goto IL_260;
						case TypeCode.DateTime:
							s = StringType.FromDate(DateType.FromObject(obj)) + " ";
							goto IL_260;
						case TypeCode.String:
							s = obj.ToString();
							goto IL_260;
						}
						if (type == typeof(TabInfo))
						{
							object obj2 = obj;
							TabInfo tabInfo;
							this.PrintTab((obj2 != null) ? ((TabInfo)obj2) : tabInfo);
							num = i;
						}
						else if (type == typeof(SpcInfo))
						{
							object obj3 = obj;
							SpcInfo spcInfo;
							this.SPC((int)((obj3 != null) ? ((SpcInfo)obj3) : spcInfo).Count);
							num = i;
						}
						else
						{
							if (type == typeof(Missing))
							{
								s = "Error 448";
								goto IL_260;
							}
							throw new ArgumentException(Utils.GetResourceString("Argument_UnsupportedIOType1", new string[]
							{
								Utils.VBFriendlyName(type)
							}));
						}
						IL_287:
						i++;
						continue;
						IL_260:
						if (num != i - 1)
						{
							int column = this.GetColumn();
							this.SetColumn(column + (14 - column % 14));
						}
						this.WriteString(s);
						goto IL_287;
					}
				}
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000357A4 File Offset: 0x000347A4
		internal void WriteLineHelper(params object[] Output)
		{
			this.InternalWriteHelper(Output);
			this.WriteLine(null);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x000357B4 File Offset: 0x000347B4
		internal void WriteHelper(params object[] Output)
		{
			this.InternalWriteHelper(Output);
			this.WriteString(",");
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000357C8 File Offset: 0x000347C8
		private void InternalWriteHelper(params object[] Output)
		{
			Type typeFromHandle = typeof(SpcInfo);
			Type type = typeFromHandle;
			NumberFormatInfo numberFormat = Utils.GetInvariantCultureInfo().NumberFormat;
			int num = 0;
			int upperBound = Output.GetUpperBound(0);
			checked
			{
				for (int i = num; i <= upperBound; i++)
				{
					object obj = Output[i];
					if (obj == null)
					{
						this.WriteString("#ERROR 448#");
					}
					else
					{
						if (type != typeFromHandle)
						{
							this.WriteString(",");
						}
						type = obj.GetType();
						if (type == typeFromHandle)
						{
							object obj2 = obj;
							SpcInfo spcInfo;
							this.SPC((int)((obj2 != null) ? ((SpcInfo)obj2) : spcInfo).Count);
						}
						else if (type == typeof(TabInfo))
						{
							object obj3 = obj;
							TabInfo tabInfo;
							TabInfo ti = (obj3 != null) ? ((TabInfo)obj3) : tabInfo;
							if (ti.Column >= 0)
							{
								this.PrintTab(ti);
							}
						}
						else if (type == typeof(Missing))
						{
							this.WriteString("#ERROR 448#");
						}
						else
						{
							switch (Type.GetTypeCode(type))
							{
							case TypeCode.DBNull:
								this.WriteString("#NULL#");
								goto IL_27F;
							case TypeCode.Boolean:
								if (BooleanType.FromObject(obj))
								{
									this.WriteString("#TRUE#");
									goto IL_27F;
								}
								this.WriteString("#FALSE#");
								goto IL_27F;
							case TypeCode.Char:
								this.WriteString(StringType.FromChar(CharType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.Byte:
								this.WriteString(StringType.FromByte(ByteType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.Int16:
								this.WriteString(StringType.FromShort(ShortType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.Int32:
								this.WriteString(StringType.FromInteger(IntegerType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.Int64:
								this.WriteString(StringType.FromLong(LongType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.Single:
								this.WriteString(this.IOStrFromSingle(SingleType.FromObject(obj), numberFormat));
								goto IL_27F;
							case TypeCode.Double:
								this.WriteString(this.IOStrFromDouble(DoubleType.FromObject(obj), numberFormat));
								goto IL_27F;
							case TypeCode.Decimal:
								this.WriteString(this.IOStrFromDecimal(DecimalType.FromObject(obj), numberFormat));
								goto IL_27F;
							case TypeCode.DateTime:
								this.WriteString(this.FormatUniversalDate(DateType.FromObject(obj)));
								goto IL_27F;
							case TypeCode.String:
								this.WriteString(this.GetQuotedString(obj.ToString()));
								goto IL_27F;
							}
							if (!(obj is char[]) || ((Array)obj).Rank != 1)
							{
								throw ExceptionUtils.VbMakeException(5);
							}
							this.WriteString(new string(CharArrayType.FromObject(obj)));
						}
					}
					IL_27F:;
				}
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00035A60 File Offset: 0x00034A60
		private string IOStrFromSingle(float Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString(null, NumberFormat);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00035A78 File Offset: 0x00034A78
		private string IOStrFromDouble(double Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString(null, NumberFormat);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00035A90 File Offset: 0x00034A90
		private string IOStrFromDecimal(decimal Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString("G29", NumberFormat);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00035AAC File Offset: 0x00034AAC
		internal string FormatUniversalDate(DateTime dt)
		{
			string format = "T";
			bool flag;
			if (dt.Year != 0 || dt.Month != 1 || dt.Day != 1)
			{
				flag = true;
				format = "d";
			}
			if (checked(dt.Hour + dt.Minute + dt.Second) != 0 && flag)
			{
				format = "F";
			}
			return dt.ToString(format, FileSystem.m_WriteDateFormatInfo);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00035B18 File Offset: 0x00034B18
		protected string GetQuotedString(string Value)
		{
			return "\"" + Value.Replace("\"", "\"\"") + "\"";
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00035B44 File Offset: 0x00034B44
		protected void ValidateRec(long RecordNumber)
		{
			if (RecordNumber < 1L)
			{
				throw ExceptionUtils.VbMakeException(63);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00035B54 File Offset: 0x00034B54
		internal virtual void GetObject(ref object Value, long RecordNumber = 0L, bool ContainedInVariant = true)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00035B60 File Offset: 0x00034B60
		internal virtual void Get(ref ValueType Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00035B6C File Offset: 0x00034B6C
		internal virtual void Get(ref Array Value, long RecordNumber = 0L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00035B78 File Offset: 0x00034B78
		internal virtual void Get(ref bool Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00035B84 File Offset: 0x00034B84
		internal virtual void Get(ref byte Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00035B90 File Offset: 0x00034B90
		internal virtual void Get(ref short Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00035B9C File Offset: 0x00034B9C
		internal virtual void Get(ref int Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00035BA8 File Offset: 0x00034BA8
		internal virtual void Get(ref long Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00035BB4 File Offset: 0x00034BB4
		internal virtual void Get(ref char Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00035BC0 File Offset: 0x00034BC0
		internal virtual void Get(ref float Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00035BCC File Offset: 0x00034BCC
		internal virtual void Get(ref double Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00035BD8 File Offset: 0x00034BD8
		internal virtual void Get(ref decimal Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00035BE4 File Offset: 0x00034BE4
		internal virtual void Get(ref string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00035BF0 File Offset: 0x00034BF0
		internal virtual void Get(ref DateTime Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00035BFC File Offset: 0x00034BFC
		internal virtual void PutObject(object Value, long RecordNumber = 0L, bool ContainedInVariant = true)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00035C08 File Offset: 0x00034C08
		internal virtual void Put(object Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00035C14 File Offset: 0x00034C14
		internal virtual void Put(ValueType Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00035C20 File Offset: 0x00034C20
		internal virtual void Put(Array Value, long RecordNumber = 0L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00035C2C File Offset: 0x00034C2C
		internal virtual void Put(bool Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00035C38 File Offset: 0x00034C38
		internal virtual void Put(byte Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00035C44 File Offset: 0x00034C44
		internal virtual void Put(short Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00035C50 File Offset: 0x00034C50
		internal virtual void Put(int Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00035C5C File Offset: 0x00034C5C
		internal virtual void Put(long Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00035C68 File Offset: 0x00034C68
		internal virtual void Put(char Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00035C74 File Offset: 0x00034C74
		internal virtual void Put(float Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00035C80 File Offset: 0x00034C80
		internal virtual void Put(double Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00035C8C File Offset: 0x00034C8C
		internal virtual void Put(decimal Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00035C98 File Offset: 0x00034C98
		internal virtual void Put(string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00035CA4 File Offset: 0x00034CA4
		internal virtual void Put(DateTime Value, long RecordNumber = 0L)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00035CB0 File Offset: 0x00034CB0
		internal virtual void Input(ref object obj)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00035CBC File Offset: 0x00034CBC
		internal virtual void Input(ref bool Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00035CC8 File Offset: 0x00034CC8
		internal virtual void Input(ref byte Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00035CD4 File Offset: 0x00034CD4
		internal virtual void Input(ref short Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00035CE0 File Offset: 0x00034CE0
		internal virtual void Input(ref int Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00035CEC File Offset: 0x00034CEC
		internal virtual void Input(ref long Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00035CF8 File Offset: 0x00034CF8
		internal virtual void Input(ref char Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00035D04 File Offset: 0x00034D04
		internal virtual void Input(ref float Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00035D10 File Offset: 0x00034D10
		internal virtual void Input(ref double Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00035D1C File Offset: 0x00034D1C
		internal virtual void Input(ref decimal Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00035D28 File Offset: 0x00034D28
		internal virtual void Input(ref string Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00035D34 File Offset: 0x00034D34
		internal virtual void Input(ref DateTime Value)
		{
			throw ExceptionUtils.VbMakeException(54);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00035D40 File Offset: 0x00034D40
		protected int SkipWhiteSpace()
		{
			int num = this.m_sr.Peek();
			checked
			{
				if (this.CheckEOF(num))
				{
					this.m_eof = true;
				}
				else
				{
					while (this.IntlIsSpace(num) || num == 9)
					{
						this.m_sr.Read();
						this.m_position += 1L;
						num = this.m_sr.Peek();
						if (this.CheckEOF(num))
						{
							this.m_eof = true;
							break;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00035DB4 File Offset: 0x00034DB4
		private string GetFileInTerm(short iTermType)
		{
			switch (iTermType)
			{
			case 0:
				return "\r";
			case 1:
				return "\"";
			case 2:
				return ",\r";
			case 3:
				return " ,\t\r";
			case 6:
				return " ,\t\r";
			}
			throw ExceptionUtils.VbMakeException(5);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00035E18 File Offset: 0x00034E18
		protected bool IntlIsSpace(int lch)
		{
			return lch == 32 | lch == 12288;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00035E34 File Offset: 0x00034E34
		protected bool IntlIsDoubleQuote(int lch)
		{
			return lch == 34;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00035E48 File Offset: 0x00034E48
		protected bool IntlIsComma(int lch)
		{
			return lch == 44;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00035E5C File Offset: 0x00034E5C
		protected int SkipWhiteSpaceEOF()
		{
			int num = this.SkipWhiteSpace();
			if (this.CheckEOF(num))
			{
				throw ExceptionUtils.VbMakeException(62);
			}
			return num;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00035E84 File Offset: 0x00034E84
		protected void SkipTrailingWhiteSpace()
		{
			int num = this.m_sr.Peek();
			if (this.CheckEOF(num))
			{
				this.m_eof = true;
				return;
			}
			if (!this.IntlIsSpace(num))
			{
				if (!this.IntlIsDoubleQuote(num))
				{
					if (num != 9)
					{
						goto IL_B4;
					}
				}
			}
			num = this.m_sr.Read();
			checked
			{
				this.m_position += 1L;
				num = this.m_sr.Peek();
				if (this.CheckEOF(num))
				{
					this.m_eof = true;
					return;
				}
				while (this.IntlIsSpace(num) || num == 9)
				{
					this.m_sr.Read();
					this.m_position += 1L;
					num = this.m_sr.Peek();
					if (this.CheckEOF(num))
					{
						this.m_eof = true;
						return;
					}
				}
				IL_B4:
				if (num == 13)
				{
					num = this.m_sr.Read();
					this.m_position += 1L;
					if (this.CheckEOF(num))
					{
						this.m_eof = true;
						return;
					}
					if (this.m_sr.Peek() == 10)
					{
						num = this.m_sr.Read();
						this.m_position += 1L;
					}
				}
				else if (this.IntlIsComma(num))
				{
					num = this.m_sr.Read();
					this.m_position += 1L;
				}
				num = this.m_sr.Peek();
				if (this.CheckEOF(num))
				{
					this.m_eof = true;
					return;
				}
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00035FE4 File Offset: 0x00034FE4
		protected string ReadInField(short iTermType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string fileInTerm = this.GetFileInTerm(iTermType);
			int num = this.m_sr.Peek();
			checked
			{
				if (this.CheckEOF(num))
				{
					this.m_eof = true;
				}
				else
				{
					while (fileInTerm.IndexOf(Strings.ChrW(num)) == -1)
					{
						num = this.m_sr.Read();
						this.m_position += 1L;
						if (num != 0)
						{
							stringBuilder.Append(Strings.ChrW(num));
						}
						num = this.m_sr.Peek();
						if (this.CheckEOF(num))
						{
							this.m_eof = true;
							break;
						}
					}
				}
				string result;
				if (iTermType == 2 || iTermType == 3)
				{
					result = Strings.RTrim(stringBuilder.ToString());
				}
				else
				{
					result = stringBuilder.ToString();
				}
				return result;
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00036094 File Offset: 0x00035094
		protected bool CheckEOF(int lChar)
		{
			return lChar == -1 || lChar == 26;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x000360B0 File Offset: 0x000350B0
		private void ValidateReadable()
		{
			if (this.m_access != OpenAccess.ReadWrite && this.m_access != OpenAccess.Read)
			{
				NullReferenceException ex = new NullReferenceException();
				throw new NullReferenceException(ex.Message, new IOException(Utils.GetResourceString("FileOpenedNoRead")));
			}
		}

		// Token: 0x04000503 RID: 1283
		internal int m_lCurrentColumn;

		// Token: 0x04000504 RID: 1284
		internal int m_lWidth;

		// Token: 0x04000505 RID: 1285
		internal int m_lRecordLen;

		// Token: 0x04000506 RID: 1286
		internal long m_lRecordStart;

		// Token: 0x04000507 RID: 1287
		internal string m_sFullPath;

		// Token: 0x04000508 RID: 1288
		internal OpenShare m_share;

		// Token: 0x04000509 RID: 1289
		internal OpenAccess m_access;

		// Token: 0x0400050A RID: 1290
		internal bool m_eof;

		// Token: 0x0400050B RID: 1291
		internal long m_position;

		// Token: 0x0400050C RID: 1292
		internal FileStream m_file;

		// Token: 0x0400050D RID: 1293
		internal bool m_fAppend;

		// Token: 0x0400050E RID: 1294
		internal bool m_bPrint;

		// Token: 0x0400050F RID: 1295
		protected StreamWriter m_sw;

		// Token: 0x04000510 RID: 1296
		protected StreamReader m_sr;

		// Token: 0x04000511 RID: 1297
		protected BinaryWriter m_bw;

		// Token: 0x04000512 RID: 1298
		protected BinaryReader m_br;

		// Token: 0x04000513 RID: 1299
		protected Encoding m_Encoding;

		// Token: 0x04000514 RID: 1300
		protected const int lchTab = 9;

		// Token: 0x04000515 RID: 1301
		protected const int lchCR = 13;

		// Token: 0x04000516 RID: 1302
		protected const int lchLF = 10;

		// Token: 0x04000517 RID: 1303
		protected const int lchSpace = 32;

		// Token: 0x04000518 RID: 1304
		protected const int lchIntlSpace = 12288;

		// Token: 0x04000519 RID: 1305
		protected const int lchDoubleQuote = 34;

		// Token: 0x0400051A RID: 1306
		protected const int lchPound = 35;

		// Token: 0x0400051B RID: 1307
		protected const int lchComma = 44;

		// Token: 0x0400051C RID: 1308
		protected const int EOF_INDICATOR = -1;

		// Token: 0x0400051D RID: 1309
		protected const int EOF_CHAR = 26;

		// Token: 0x0400051E RID: 1310
		protected const short FIN_NUMTERMCHAR = 6;

		// Token: 0x0400051F RID: 1311
		protected const short FIN_LINEINP = 0;

		// Token: 0x04000520 RID: 1312
		protected const short FIN_QSTRING = 1;

		// Token: 0x04000521 RID: 1313
		protected const short FIN_STRING = 2;

		// Token: 0x04000522 RID: 1314
		protected const short FIN_NUMBER = 3;
	}
}
