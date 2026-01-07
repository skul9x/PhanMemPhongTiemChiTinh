using System;
using System.Runtime.Serialization;

namespace C1.C1Zip.ZLib
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	internal class ZStreamException : ApplicationException
	{
		// Token: 0x06000819 RID: 2073 RVA: 0x00040104 File Offset: 0x0003C904
		internal ZStreamException()
		{
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0004010C File Offset: 0x0003C90C
		internal ZStreamException(string msg) : base(msg)
		{
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00040118 File Offset: 0x0003C918
		internal ZStreamException(string msg, Exception x) : base(msg, x)
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00040124 File Offset: 0x0003C924
		internal ZStreamException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
		}
	}
}
