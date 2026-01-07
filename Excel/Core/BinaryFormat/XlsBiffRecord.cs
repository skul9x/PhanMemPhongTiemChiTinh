using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000008 RID: 8
	internal class XlsBiffRecord
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		protected XlsBiffRecord(byte[] bytes, uint offset, ExcelBinaryReader reader)
		{
			if ((long)bytes.Length - (long)((ulong)offset) < 4L)
			{
				throw new ArgumentException("Error: Buffer size is less than minimum BIFF record size.");
			}
			this.m_bytes = bytes;
			this.reader = reader;
			this.m_readoffset = (int)(4U + offset);
			if (reader.ReadOption == ReadOption.Strict && (long)bytes.Length < (long)((ulong)offset + (ulong)((long)this.Size)))
			{
				throw new ArgumentException("BIFF Stream error: Buffer size is less than entry length.");
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002133 File Offset: 0x00000333
		internal byte[] Bytes
		{
			get
			{
				return this.m_bytes;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000213B File Offset: 0x0000033B
		internal int Offset
		{
			get
			{
				return this.m_readoffset - 4;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002145 File Offset: 0x00000345
		public BIFFRECORDTYPE ID
		{
			get
			{
				return (BIFFRECORDTYPE)BitConverter.ToUInt16(this.m_bytes, this.m_readoffset - 4);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000215A File Offset: 0x0000035A
		public ushort RecordSize
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, this.m_readoffset - 2);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000216F File Offset: 0x0000036F
		public int Size
		{
			get
			{
				return (int)(4 + this.RecordSize);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000217C File Offset: 0x0000037C
		public static XlsBiffRecord GetRecord(byte[] bytes, uint offset, ExcelBinaryReader reader)
		{
			if ((ulong)offset >= (ulong)((long)bytes.Length))
			{
				return null;
			}
			uint num = (uint)BitConverter.ToUInt16(bytes, (int)offset);
			BIFFRECORDTYPE biffrecordtype = (BIFFRECORDTYPE)num;
			if (biffrecordtype <= BIFFRECORDTYPE.BOOKBOOL)
			{
				if (biffrecordtype <= BIFFRECORDTYPE.UNCALCED)
				{
					if (biffrecordtype <= BIFFRECORDTYPE.FORMAT_V23)
					{
						switch (biffrecordtype)
						{
						case BIFFRECORDTYPE.BLANK_OLD:
						case BIFFRECORDTYPE.BOOLERR_OLD:
							goto IL_216;
						case BIFFRECORDTYPE.INTEGER_OLD:
							goto IL_23A;
						case BIFFRECORDTYPE.NUMBER_OLD:
							goto IL_243;
						case BIFFRECORDTYPE.LABEL_OLD:
							goto IL_228;
						case BIFFRECORDTYPE.FORMULA_OLD:
							goto IL_25E;
						case (BIFFRECORDTYPE)7:
						case (BIFFRECORDTYPE)8:
							goto IL_2EE;
						case BIFFRECORDTYPE.BOF_V2:
							break;
						case BIFFRECORDTYPE.EOF:
							return new XlsBiffEOF(bytes, offset, reader);
						default:
							if (biffrecordtype != BIFFRECORDTYPE.FORMAT_V23)
							{
								goto IL_2EE;
							}
							goto IL_267;
						}
					}
					else
					{
						if (biffrecordtype == BIFFRECORDTYPE.RECORD1904)
						{
							return new XlsBiffSimpleValueRecord(bytes, offset, reader);
						}
						switch (biffrecordtype)
						{
						case BIFFRECORDTYPE.CONTINUE:
							return new XlsBiffContinue(bytes, offset, reader);
						case BIFFRECORDTYPE.WINDOW1:
							return new XlsBiffWindow1(bytes, offset, reader);
						case (BIFFRECORDTYPE)62:
						case (BIFFRECORDTYPE)63:
						case (BIFFRECORDTYPE)65:
							goto IL_2EE;
						case BIFFRECORDTYPE.BACKUP:
							return new XlsBiffSimpleValueRecord(bytes, offset, reader);
						case BIFFRECORDTYPE.CODEPAGE:
							return new XlsBiffSimpleValueRecord(bytes, offset, reader);
						default:
							if (biffrecordtype != BIFFRECORDTYPE.UNCALCED)
							{
								goto IL_2EE;
							}
							return new XlsBiffUncalced(bytes, offset, reader);
						}
					}
				}
				else if (biffrecordtype <= BIFFRECORDTYPE.HIDEOBJ)
				{
					if (biffrecordtype == BIFFRECORDTYPE.BOUNDSHEET)
					{
						return new XlsBiffBoundSheet(bytes, offset, reader);
					}
					if (biffrecordtype != BIFFRECORDTYPE.HIDEOBJ)
					{
						goto IL_2EE;
					}
					return new XlsBiffSimpleValueRecord(bytes, offset, reader);
				}
				else
				{
					if (biffrecordtype == BIFFRECORDTYPE.FNGROUPCOUNT)
					{
						return new XlsBiffSimpleValueRecord(bytes, offset, reader);
					}
					switch (biffrecordtype)
					{
					case BIFFRECORDTYPE.MULRK:
						return new XlsBiffMulRKCell(bytes, offset, reader);
					case BIFFRECORDTYPE.MULBLANK:
						return new XlsBiffMulBlankCell(bytes, offset, reader);
					default:
						switch (biffrecordtype)
						{
						case BIFFRECORDTYPE.RSTRING:
							goto IL_228;
						case BIFFRECORDTYPE.DBCELL:
							return new XlsBiffDbCell(bytes, offset, reader);
						case (BIFFRECORDTYPE)216:
						case (BIFFRECORDTYPE)217:
							goto IL_2EE;
						case BIFFRECORDTYPE.BOOKBOOL:
							return new XlsBiffSimpleValueRecord(bytes, offset, reader);
						default:
							goto IL_2EE;
						}
						break;
					}
				}
			}
			else if (biffrecordtype <= BIFFRECORDTYPE.RK)
			{
				if (biffrecordtype <= BIFFRECORDTYPE.LABELSST)
				{
					if (biffrecordtype == BIFFRECORDTYPE.INTERFACEHDR)
					{
						return new XlsBiffInterfaceHdr(bytes, offset, reader);
					}
					switch (biffrecordtype)
					{
					case BIFFRECORDTYPE.SST:
						return new XlsBiffSST(bytes, offset, reader);
					case BIFFRECORDTYPE.LABELSST:
						return new XlsBiffLabelSSTCell(bytes, offset, reader);
					default:
						goto IL_2EE;
					}
				}
				else
				{
					if (biffrecordtype == BIFFRECORDTYPE.USESELFS)
					{
						return new XlsBiffSimpleValueRecord(bytes, offset, reader);
					}
					switch (biffrecordtype)
					{
					case BIFFRECORDTYPE.DIMENSIONS:
						return new XlsBiffDimensions(bytes, offset, reader);
					case BIFFRECORDTYPE.BLANK:
					case BIFFRECORDTYPE.BOOLERR:
						goto IL_216;
					case BIFFRECORDTYPE.INTEGER:
						goto IL_23A;
					case BIFFRECORDTYPE.NUMBER:
						goto IL_243;
					case BIFFRECORDTYPE.LABEL:
						goto IL_228;
					case (BIFFRECORDTYPE)518:
					case (BIFFRECORDTYPE)522:
						goto IL_2EE;
					case BIFFRECORDTYPE.STRING:
						return new XlsBiffFormulaString(bytes, offset, reader);
					case BIFFRECORDTYPE.ROW:
						return new XlsBiffRow(bytes, offset, reader);
					case BIFFRECORDTYPE.BOF_V3:
						break;
					case BIFFRECORDTYPE.INDEX:
						return new XlsBiffIndex(bytes, offset, reader);
					default:
						if (biffrecordtype != BIFFRECORDTYPE.RK)
						{
							goto IL_2EE;
						}
						return new XlsBiffRKCell(bytes, offset, reader);
					}
				}
			}
			else if (biffrecordtype <= BIFFRECORDTYPE.BOF_V4)
			{
				if (biffrecordtype == BIFFRECORDTYPE.FORMULA)
				{
					goto IL_25E;
				}
				if (biffrecordtype != BIFFRECORDTYPE.BOF_V4)
				{
					goto IL_2EE;
				}
			}
			else
			{
				if (biffrecordtype == BIFFRECORDTYPE.FORMAT)
				{
					goto IL_267;
				}
				if (biffrecordtype == BIFFRECORDTYPE.QUICKTIP)
				{
					return new XlsBiffQuickTip(bytes, offset, reader);
				}
				if (biffrecordtype != BIFFRECORDTYPE.BOF)
				{
					goto IL_2EE;
				}
			}
			return new XlsBiffBOF(bytes, offset, reader);
			IL_216:
			return new XlsBiffBlankCell(bytes, offset, reader);
			IL_228:
			return new XlsBiffLabelCell(bytes, offset, reader);
			IL_23A:
			return new XlsBiffIntegerCell(bytes, offset, reader);
			IL_243:
			return new XlsBiffNumberCell(bytes, offset, reader);
			IL_25E:
			return new XlsBiffFormulaCell(bytes, offset, reader);
			IL_267:
			return new XlsBiffFormatString(bytes, offset, reader);
			IL_2EE:
			return new XlsBiffRecord(bytes, offset, reader);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002480 File Offset: 0x00000680
		public bool IsCell
		{
			get
			{
				bool result = false;
				BIFFRECORDTYPE id = this.ID;
				if (id <= BIFFRECORDTYPE.LABELSST)
				{
					switch (id)
					{
					case BIFFRECORDTYPE.MULRK:
					case BIFFRECORDTYPE.MULBLANK:
						break;
					default:
						if (id != BIFFRECORDTYPE.LABELSST)
						{
							return result;
						}
						break;
					}
				}
				else
				{
					switch (id)
					{
					case BIFFRECORDTYPE.BLANK:
					case BIFFRECORDTYPE.NUMBER:
					case BIFFRECORDTYPE.BOOLERR:
						break;
					case BIFFRECORDTYPE.INTEGER:
					case BIFFRECORDTYPE.LABEL:
						return result;
					default:
						if (id != BIFFRECORDTYPE.RK && id != BIFFRECORDTYPE.FORMULA)
						{
							return result;
						}
						break;
					}
				}
				result = true;
				return result;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000024EF File Offset: 0x000006EF
		public byte ReadByte(int offset)
		{
			return Buffer.GetByte(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002504 File Offset: 0x00000704
		public ushort ReadUInt16(int offset)
		{
			return BitConverter.ToUInt16(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002519 File Offset: 0x00000719
		public uint ReadUInt32(int offset)
		{
			return BitConverter.ToUInt32(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000252E File Offset: 0x0000072E
		public ulong ReadUInt64(int offset)
		{
			return BitConverter.ToUInt64(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002543 File Offset: 0x00000743
		public short ReadInt16(int offset)
		{
			return BitConverter.ToInt16(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002558 File Offset: 0x00000758
		public int ReadInt32(int offset)
		{
			return BitConverter.ToInt32(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000256D File Offset: 0x0000076D
		public long ReadInt64(int offset)
		{
			return BitConverter.ToInt64(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002584 File Offset: 0x00000784
		public byte[] ReadArray(int offset, int size)
		{
			byte[] array = new byte[size];
			Buffer.BlockCopy(this.m_bytes, this.m_readoffset + offset, array, 0, size);
			return array;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025AF File Offset: 0x000007AF
		public float ReadFloat(int offset)
		{
			return BitConverter.ToSingle(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025C4 File Offset: 0x000007C4
		public double ReadDouble(int offset)
		{
			return BitConverter.ToDouble(this.m_bytes, this.m_readoffset + offset);
		}

		// Token: 0x0400009B RID: 155
		protected byte[] m_bytes;

		// Token: 0x0400009C RID: 156
		protected readonly ExcelBinaryReader reader;

		// Token: 0x0400009D RID: 157
		protected int m_readoffset;
	}
}
