using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000010 RID: 16
	internal class XlsBiffDimensions : XlsBiffRecord
	{
		// Token: 0x0600002B RID: 43 RVA: 0x000027C3 File Offset: 0x000009C3
		internal XlsBiffDimensions(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000027D5 File Offset: 0x000009D5
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000027DD File Offset: 0x000009DD
		public bool IsV8
		{
			get
			{
				return this.isV8;
			}
			set
			{
				this.isV8 = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000027E6 File Offset: 0x000009E6
		public uint FirstRow
		{
			get
			{
				if (!this.isV8)
				{
					return (uint)base.ReadUInt16(0);
				}
				return base.ReadUInt32(0);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000027FF File Offset: 0x000009FF
		public uint LastRow
		{
			get
			{
				if (!this.isV8)
				{
					return (uint)base.ReadUInt16(2);
				}
				return base.ReadUInt32(4);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002818 File Offset: 0x00000A18
		public ushort FirstColumn
		{
			get
			{
				if (!this.isV8)
				{
					return base.ReadUInt16(4);
				}
				return base.ReadUInt16(8);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002831 File Offset: 0x00000A31
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002850 File Offset: 0x00000A50
		public ushort LastColumn
		{
			get
			{
				if (!this.isV8)
				{
					return base.ReadUInt16(6);
				}
				return (ushort)((base.ReadUInt16(9) >> 8) + 1);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x040000A9 RID: 169
		private bool isV8 = true;
	}
}
