using System;
using System.Text;
using Excel.Exceptions;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000028 RID: 40
	internal class XlsDirectoryEntry
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000035EB File Offset: 0x000017EB
		public XlsDirectoryEntry(byte[] bytes, XlsHeader header)
		{
			if (bytes.Length < 128)
			{
				throw new BiffRecordException("Directory Entry error: Array is too small.");
			}
			this.m_bytes = bytes;
			this.m_header = header;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003618 File Offset: 0x00001818
		public string EntryName
		{
			get
			{
				string @string = Encoding.Unicode.GetString(this.m_bytes, 0, (int)this.EntryLength);
				char[] trimChars = new char[1];
				return @string.TrimEnd(trimChars);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003649 File Offset: 0x00001849
		public ushort EntryLength
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, 64);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003658 File Offset: 0x00001858
		public STGTY EntryType
		{
			get
			{
				return (STGTY)Buffer.GetByte(this.m_bytes, 66);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00003667 File Offset: 0x00001867
		public DECOLOR EntryColor
		{
			get
			{
				return (DECOLOR)Buffer.GetByte(this.m_bytes, 67);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003676 File Offset: 0x00001876
		public uint LeftSiblingSid
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 68);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00003685 File Offset: 0x00001885
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000368D File Offset: 0x0000188D
		public XlsDirectoryEntry LeftSibling
		{
			get
			{
				return this.m_leftSibling;
			}
			set
			{
				if (this.m_leftSibling == null)
				{
					this.m_leftSibling = value;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000369E File Offset: 0x0000189E
		public uint RightSiblingSid
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 72);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000036AD File Offset: 0x000018AD
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000036B5 File Offset: 0x000018B5
		public XlsDirectoryEntry RightSibling
		{
			get
			{
				return this.m_rightSibling;
			}
			set
			{
				if (this.m_rightSibling == null)
				{
					this.m_rightSibling = value;
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000036C6 File Offset: 0x000018C6
		public uint ChildSid
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 76);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000036D5 File Offset: 0x000018D5
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000036DD File Offset: 0x000018DD
		public XlsDirectoryEntry Child
		{
			get
			{
				return this.m_child;
			}
			set
			{
				if (this.m_child == null)
				{
					this.m_child = value;
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000036F0 File Offset: 0x000018F0
		public Guid ClassId
		{
			get
			{
				byte[] array = new byte[16];
				Buffer.BlockCopy(this.m_bytes, 80, array, 0, 16);
				return new Guid(array);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000371C File Offset: 0x0000191C
		public uint UserFlags
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 96);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000372B File Offset: 0x0000192B
		public DateTime CreationTime
		{
			get
			{
				return DateTime.FromFileTime(BitConverter.ToInt64(this.m_bytes, 100));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600009C RID: 156 RVA: 0x0000373F File Offset: 0x0000193F
		public DateTime LastWriteTime
		{
			get
			{
				return DateTime.FromFileTime(BitConverter.ToInt64(this.m_bytes, 108));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003753 File Offset: 0x00001953
		public uint StreamFirstSector
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 116);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003762 File Offset: 0x00001962
		public uint StreamSize
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 120);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003771 File Offset: 0x00001971
		public bool IsEntryMiniStream
		{
			get
			{
				return this.StreamSize < this.m_header.MiniStreamCutoff;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003786 File Offset: 0x00001986
		public uint PropType
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 124);
			}
		}

		// Token: 0x040000C9 RID: 201
		public const int Length = 128;

		// Token: 0x040000CA RID: 202
		private readonly byte[] m_bytes;

		// Token: 0x040000CB RID: 203
		private XlsDirectoryEntry m_child;

		// Token: 0x040000CC RID: 204
		private XlsDirectoryEntry m_leftSibling;

		// Token: 0x040000CD RID: 205
		private XlsDirectoryEntry m_rightSibling;

		// Token: 0x040000CE RID: 206
		private XlsHeader m_header;
	}
}
