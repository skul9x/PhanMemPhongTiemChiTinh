using System;
using System.ComponentModel;
using System.IO;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000BE RID: 190
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class VB6BinaryFile : VB6RandomFile
	{
		// Token: 0x06000673 RID: 1651 RVA: 0x00032778 File Offset: 0x00031778
		public VB6BinaryFile(string FileName, OpenAccess access, OpenShare share) : base(FileName, access, share, -1)
		{
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00032784 File Offset: 0x00031784
		internal override void Lock(long lStart, long lEnd)
		{
			if (lStart > lEnd)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Start"
				}));
			}
			long num;
			if (this.m_lRecordLen == -1)
			{
				num = 1L;
			}
			else
			{
				num = (long)this.m_lRecordLen;
			}
			checked
			{
				long position = (lStart - 1L) * num;
				long length = (lEnd - lStart + 1L) * num;
				this.m_file.Lock(position, length);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000327E8 File Offset: 0x000317E8
		internal override void Unlock(long lStart, long lEnd)
		{
			if (lStart > lEnd)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Start"
				}));
			}
			long num;
			if (this.m_lRecordLen == -1)
			{
				num = 1L;
			}
			else
			{
				num = (long)this.m_lRecordLen;
			}
			checked
			{
				long position = (lStart - 1L) * num;
				long length = (lEnd - lStart + 1L) * num;
				this.m_file.Unlock(position, length);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0003284C File Offset: 0x0003184C
		public override OpenMode GetMode()
		{
			return OpenMode.Binary;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0003285C File Offset: 0x0003185C
		internal override long Seek()
		{
			return checked(this.m_position + 1L);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00032874 File Offset: 0x00031874
		internal override void Seek(long BaseOnePosition)
		{
			if (BaseOnePosition <= 0L)
			{
				throw ExceptionUtils.VbMakeException(63);
			}
			long position = checked(BaseOnePosition - 1L);
			this.m_file.Position = position;
			this.m_position = position;
			if (this.m_sr != null)
			{
				this.m_sr.DiscardBufferedData();
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000328BC File Offset: 0x000318BC
		internal override long LOC()
		{
			return this.m_position;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000328D0 File Offset: 0x000318D0
		internal override bool CanInput()
		{
			return true;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000328E0 File Offset: 0x000318E0
		internal override bool CanWrite()
		{
			return true;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000328F0 File Offset: 0x000318F0
		internal override void Input(ref object Value)
		{
			Value = this.InputStr();
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x000328FC File Offset: 0x000318FC
		internal override void Input(ref string Value)
		{
			Value = this.InputStr();
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00032908 File Offset: 0x00031908
		internal override void Input(ref char Value)
		{
			string text = this.InputStr();
			if (text.Length > 0)
			{
				Value = text[0];
			}
			else
			{
				Value = '\0';
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00032934 File Offset: 0x00031934
		internal override void Input(ref bool Value)
		{
			Value = BooleanType.FromString(this.InputStr());
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00032944 File Offset: 0x00031944
		internal override void Input(ref byte Value)
		{
			Value = ByteType.FromObject(this.InputNum(VariantType.Byte));
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00032958 File Offset: 0x00031958
		internal override void Input(ref short Value)
		{
			Value = ShortType.FromObject(this.InputNum(VariantType.Short));
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00032968 File Offset: 0x00031968
		internal override void Input(ref int Value)
		{
			Value = IntegerType.FromObject(this.InputNum(VariantType.Integer));
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00032978 File Offset: 0x00031978
		internal override void Input(ref long Value)
		{
			Value = LongType.FromObject(this.InputNum(VariantType.Long));
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0003298C File Offset: 0x0003198C
		internal override void Input(ref float Value)
		{
			Value = SingleType.FromObject(this.InputNum(VariantType.Single));
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0003299C File Offset: 0x0003199C
		internal override void Input(ref double Value)
		{
			Value = DoubleType.FromObject(this.InputNum(VariantType.Double));
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000329AC File Offset: 0x000319AC
		internal override void Input(ref decimal Value)
		{
			Value = DecimalType.FromObject(this.InputNum(VariantType.Decimal));
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000329C4 File Offset: 0x000319C4
		internal override void Input(ref DateTime Value)
		{
			Value = DateType.FromString(this.InputStr(), Utils.GetCultureInfo());
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000329DC File Offset: 0x000319DC
		internal override void Put(string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			this.ValidateWriteable();
			this.PutString(RecordNumber, Value);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000329EC File Offset: 0x000319EC
		internal override void Get(ref string Value, long RecordNumber = 0L, bool StringIsFixedLength = false)
		{
			this.ValidateReadable();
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

		// Token: 0x0600068A RID: 1674 RVA: 0x00032A20 File Offset: 0x00031A20
		protected override string InputStr()
		{
			if (this.m_access != OpenAccess.ReadWrite && this.m_access != OpenAccess.Read)
			{
				NullReferenceException ex = new NullReferenceException();
				throw new NullReferenceException(ex.Message, new IOException(Utils.GetResourceString("FileOpenedNoRead")));
			}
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
	}
}
