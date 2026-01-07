using System;
using System.IO;
using System.Text;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002A RID: 42
	internal class MySqlStream
	{
		// Token: 0x0600020F RID: 527 RVA: 0x000109EB File Offset: 0x0000F9EB
		public MySqlStream(Encoding encoding)
		{
			this.maxPacketSize = ulong.MaxValue;
			this.maxBlockSize = int.MaxValue;
			this.encoding = encoding;
			this.bufferStream = new MemoryStream();
			this.byteBuffer = new byte[1];
			this.peekByte = -1;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00010A2C File Offset: 0x0000FA2C
		public MySqlStream(Stream baseStream, Encoding encoding, bool compress) : this(encoding)
		{
			this.inStream = new BufferedStream(baseStream);
			this.outStream = new BufferedStream(baseStream);
			if (compress)
			{
				this.inStream = new CompressedStream(this.inStream);
				this.outStream = new CompressedStream(this.outStream);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00010A7D File Offset: 0x0000FA7D
		public void Close()
		{
			this.inStream.Close();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00010A8A File Offset: 0x0000FA8A
		public bool IsLastPacket
		{
			get
			{
				return this.isLastPacket;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00010A92 File Offset: 0x0000FA92
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00010A9A File Offset: 0x0000FA9A
		public DBVersion Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00010AA3 File Offset: 0x0000FAA3
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00010AAB File Offset: 0x0000FAAB
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00010AB4 File Offset: 0x0000FAB4
		public MemoryStream InternalBuffer
		{
			get
			{
				return this.bufferStream;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00010ABC File Offset: 0x0000FABC
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00010AC4 File Offset: 0x0000FAC4
		public byte SequenceByte
		{
			get
			{
				return this.sequenceByte;
			}
			set
			{
				this.sequenceByte = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00010ACD File Offset: 0x0000FACD
		public bool HasMoreData
		{
			get
			{
				return this.inLength > 0UL && (this.inLength == (ulong)((long)this.maxBlockSize) || this.inPos < this.inLength);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00010AFA File Offset: 0x0000FAFA
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00010B02 File Offset: 0x0000FB02
		public int MaxBlockSize
		{
			get
			{
				return this.maxBlockSize;
			}
			set
			{
				this.maxBlockSize = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00010B0B File Offset: 0x0000FB0B
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00010B13 File Offset: 0x0000FB13
		public ulong MaxPacketSize
		{
			get
			{
				return this.maxPacketSize;
			}
			set
			{
				this.maxPacketSize = value;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00010B1C File Offset: 0x0000FB1C
		public void OpenPacket()
		{
			if (this.HasMoreData)
			{
				this.SkipBytes((int)(this.inLength - this.inPos));
			}
			this.LoadPacket();
			int num = this.PeekByte();
			if (num == 255)
			{
				this.ReadByte();
				int errno = this.ReadInteger(2);
				string text = this.ReadString();
				if (text.StartsWith("#"))
				{
					text.Substring(1, 5);
					text = text.Substring(6);
				}
				throw new MySqlException(text, errno);
			}
			this.isLastPacket = (num == 254 && this.inLength < 9UL);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00010BB4 File Offset: 0x0000FBB4
		public void LoadPacket()
		{
			try
			{
				int num = this.inStream.ReadByte();
				int num2 = this.inStream.ReadByte();
				int num3 = this.inStream.ReadByte();
				int num4 = this.inStream.ReadByte();
				if (num == -1 || num2 == -1 || num3 == -1 || num4 == -1)
				{
					throw new MySqlException(Resources.ConnectionBroken, true, null);
				}
				this.sequenceByte = (byte)(num4 + 1);
				this.inLength = (ulong)((long)(num + (num2 << 8) + (num3 << 16)));
				this.inPos = 0UL;
			}
			catch (IOException inner)
			{
				throw new MySqlException(Resources.ReadFromStreamFailed, true, inner);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00010C58 File Offset: 0x0000FC58
		public void SkipPacket()
		{
			byte[] array = new byte[1024];
			while (this.inPos < this.inLength)
			{
				int count = (int)Math.Min((ulong)((long)array.Length), this.inLength - this.inPos);
				this.Read(array, 0, count);
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00010CA4 File Offset: 0x0000FCA4
		public void SendEntirePacketDirectly(byte[] buffer, int count)
		{
			buffer[0] = (byte)(count & 255);
			buffer[1] = (byte)(count >> 8 & 255);
			buffer[2] = (byte)(count >> 16 & 255);
			int num = 3;
			byte b;
			this.sequenceByte = (b = this.sequenceByte) + 1;
			buffer[num] = b;
			this.outStream.Write(buffer, 0, count + 4);
			this.outStream.Flush();
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00010D08 File Offset: 0x0000FD08
		public void StartOutput(ulong length, bool resetSequence)
		{
			this.outLength = (this.outPos = 0UL);
			if (length > 0UL)
			{
				if (length > this.maxPacketSize)
				{
					throw new MySqlException(Resources.QueryTooLarge, 1153);
				}
				this.outLength = length;
			}
			if (resetSequence)
			{
				this.sequenceByte = 0;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00010D58 File Offset: 0x0000FD58
		private void WriteHeader()
		{
			int num = (int)Math.Min(this.outLength - this.outPos, (ulong)((long)this.maxBlockSize));
			this.outStream.WriteByte((byte)(num & 255));
			this.outStream.WriteByte((byte)(num >> 8 & 255));
			this.outStream.WriteByte((byte)(num >> 16 & 255));
			Stream stream = this.outStream;
			byte value;
			this.sequenceByte = (value = this.sequenceByte) + 1;
			stream.WriteByte(value);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00010DDB File Offset: 0x0000FDDB
		public void SendEmptyPacket()
		{
			this.outLength = 0UL;
			this.outPos = 0UL;
			this.WriteHeader();
			this.outStream.Flush();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00010E00 File Offset: 0x0000FE00
		public int ReadNBytes()
		{
			byte b = (byte)this.ReadByte();
			if (b < 1 || b > 4)
			{
				throw new MySqlException(Resources.IncorrectTransmission);
			}
			return this.ReadInteger((int)b);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00010E2F File Offset: 0x0000FE2F
		public void SkipBytes(int len)
		{
			while (len-- > 0)
			{
				this.ReadByte();
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00010E44 File Offset: 0x0000FE44
		public int ReadByte()
		{
			int result;
			if (this.peekByte != -1)
			{
				result = this.PeekByte();
				this.peekByte = -1;
				this.inPos += 1UL;
			}
			else
			{
				int num = this.Read(this.byteBuffer, 0, 1);
				if (num <= 0)
				{
					return -1;
				}
				result = (int)this.byteBuffer[0];
			}
			return result;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00010E98 File Offset: 0x0000FE98
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			while (count > 0)
			{
				if (this.peekByte != -1)
				{
					buffer[offset++] = (byte)this.ReadByte();
					count--;
					num++;
				}
				else
				{
					if (this.inPos == this.inLength)
					{
						if (this.inLength < (ulong)((long)this.maxBlockSize))
						{
							return 0;
						}
						this.LoadPacket();
					}
					int count2 = Math.Min(count, (int)(this.inLength - this.inPos));
					try
					{
						int num2 = this.inStream.Read(buffer, offset, count2);
						if (num2 == 0)
						{
							break;
						}
						count -= num2;
						offset += num2;
						num += num2;
						this.inPos += (ulong)((long)num2);
					}
					catch (IOException inner)
					{
						throw new MySqlException(Resources.ReadFromStreamFailed, true, inner);
					}
				}
			}
			return num;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00010F64 File Offset: 0x0000FF64
		public int PeekByte()
		{
			if (this.peekByte == -1)
			{
				this.peekByte = this.ReadByte();
				this.inPos -= 1UL;
			}
			return this.peekByte;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00010F90 File Offset: 0x0000FF90
		public void WriteByte(byte value)
		{
			this.byteBuffer[0] = value;
			this.Write(this.byteBuffer, 0, 1);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00010FAC File Offset: 0x0000FFAC
		public void Write(byte[] buffer, int offset, int count)
		{
			if (this.outLength == 0UL)
			{
				this.bufferStream.Write(buffer, offset, count);
				return;
			}
			int num = 0;
			while (count > 0)
			{
				int num2 = (int)Math.Min(this.outLength - this.outPos, (ulong)((long)count));
				num2 = Math.Min(this.maxBlockSize - (int)(this.outPos % (ulong)((long)this.maxBlockSize)), num2);
				if (this.outPos % (ulong)((long)this.maxBlockSize) == 0UL)
				{
					this.WriteHeader();
				}
				try
				{
					this.outStream.Write(buffer, num, num2);
				}
				catch (IOException inner)
				{
					throw new MySqlException(Resources.WriteToStreamFailed, true, inner);
				}
				this.outPos += (ulong)((long)num2);
				num += num2;
				count -= num2;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00011074 File Offset: 0x00010074
		public void Write(byte[] buffer)
		{
			this.Write(buffer, 0, buffer.Length);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00011084 File Offset: 0x00010084
		public void Flush()
		{
			if (this.outLength == 0UL)
			{
				if (this.bufferStream.Length > 0L)
				{
					byte[] buffer = this.bufferStream.GetBuffer();
					this.StartOutput((ulong)this.bufferStream.Length, false);
					this.Write(buffer, 0, (int)this.bufferStream.Length);
				}
				this.bufferStream.SetLength(0L);
				this.bufferStream.Position = 0L;
			}
			try
			{
				this.outStream.Flush();
			}
			catch (IOException inner)
			{
				throw new MySqlException(Resources.WriteToStreamFailed, true, inner);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00011124 File Offset: 0x00010124
		public long ReadFieldLength()
		{
			byte b = (byte)this.ReadByte();
			switch (b)
			{
			case 251:
				return -1L;
			case 252:
				return (long)this.ReadInteger(2);
			case 253:
				return (long)this.ReadInteger(3);
			case 254:
				return (long)this.ReadInteger(8);
			default:
				return (long)((ulong)b);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001117C File Offset: 0x0001017C
		public ulong ReadLong(int numbytes)
		{
			ulong num = 0UL;
			int num2 = 1;
			for (int i = 0; i < numbytes; i++)
			{
				int num3 = this.ReadByte();
				num += (ulong)((long)(num3 * num2));
				num2 *= 256;
			}
			return num;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000111B1 File Offset: 0x000101B1
		public int ReadInteger(int numbytes)
		{
			return (int)this.ReadLong(numbytes);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000111BC File Offset: 0x000101BC
		public void WriteInteger(long v, int numbytes)
		{
			long num = v;
			for (int i = 0; i < numbytes; i++)
			{
				this.WriteByte((byte)(num & 255L));
				num >>= 8;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000111EC File Offset: 0x000101EC
		public int ReadPackedInteger()
		{
			byte result = (byte)this.ReadByte();
			switch (result)
			{
			case 251:
				return -1;
			case 252:
				return this.ReadInteger(2);
			case 253:
				return this.ReadInteger(3);
			case 254:
				return this.ReadInteger(4);
			default:
				return (int)result;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0001123C File Offset: 0x0001023C
		public void WriteLength(long length)
		{
			if (length < 251L)
			{
				this.WriteByte((byte)length);
				return;
			}
			if (length < 65536L)
			{
				this.WriteByte(252);
				this.WriteInteger(length, 2);
				return;
			}
			if (length < 16777216L)
			{
				this.WriteByte(253);
				this.WriteInteger(length, 3);
				return;
			}
			this.WriteByte(254);
			this.WriteInteger(length, 4);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000112A8 File Offset: 0x000102A8
		public void WriteLenString(string s)
		{
			byte[] bytes = this.encoding.GetBytes(s);
			this.WriteLength((long)bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000112D8 File Offset: 0x000102D8
		public void WriteStringNoNull(string v)
		{
			byte[] bytes = this.encoding.GetBytes(v);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000112FD File Offset: 0x000102FD
		public void WriteString(string v)
		{
			this.WriteStringNoNull(v);
			this.WriteByte(0);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00011310 File Offset: 0x00010310
		public string ReadLenString()
		{
			long length = (long)this.ReadPackedInteger();
			return this.ReadString(length);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0001132C File Offset: 0x0001032C
		public string ReadString(long length)
		{
			if (length == 0L)
			{
				return string.Empty;
			}
			byte[] array = new byte[length];
			this.Read(array, 0, (int)length);
			return this.encoding.GetString(array, 0, array.Length);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00011368 File Offset: 0x00010368
		public string ReadString()
		{
			MemoryStream memoryStream = new MemoryStream();
			int num = this.ReadByte();
			while (num != 0 && num != -1)
			{
				memoryStream.WriteByte((byte)num);
				num = this.ReadByte();
			}
			return this.encoding.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}

		// Token: 0x040001DC RID: 476
		private byte sequenceByte;

		// Token: 0x040001DD RID: 477
		private int peekByte;

		// Token: 0x040001DE RID: 478
		private Encoding encoding;

		// Token: 0x040001DF RID: 479
		private DBVersion version;

		// Token: 0x040001E0 RID: 480
		private MemoryStream bufferStream;

		// Token: 0x040001E1 RID: 481
		private int maxBlockSize;

		// Token: 0x040001E2 RID: 482
		private ulong maxPacketSize;

		// Token: 0x040001E3 RID: 483
		private Stream inStream;

		// Token: 0x040001E4 RID: 484
		private ulong inLength;

		// Token: 0x040001E5 RID: 485
		private ulong inPos;

		// Token: 0x040001E6 RID: 486
		private Stream outStream;

		// Token: 0x040001E7 RID: 487
		private ulong outLength;

		// Token: 0x040001E8 RID: 488
		private ulong outPos;

		// Token: 0x040001E9 RID: 489
		private bool isLastPacket;

		// Token: 0x040001EA RID: 490
		private byte[] byteBuffer;
	}
}
