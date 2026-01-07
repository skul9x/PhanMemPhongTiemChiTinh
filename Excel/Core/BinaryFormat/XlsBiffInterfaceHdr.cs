using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000019 RID: 25
	internal class XlsBiffInterfaceHdr : XlsBiffRecord
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002C88 File Offset: 0x00000E88
		internal XlsBiffInterfaceHdr(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002C93 File Offset: 0x00000E93
		public ushort CodePage
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}
	}
}
