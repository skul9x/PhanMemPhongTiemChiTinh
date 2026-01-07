using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x020001DA RID: 474
	public class CodecsLoadSvgAsyncCompletedEventArgs : CodecsAsyncCompletedEventArgs
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x00003DBC File Offset: 0x000031BC
		public CodecsLoadSvgAsyncCompletedEventArgs(ISvgDocument document, Uri uri, Stream stream, string fileName, Exception error, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState) : base(uri, stream, fileName, error, cancelled, userState)
		{
			this._document = document;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00003DA0 File Offset: 0x000031A0
		private CodecsLoadSvgAsyncCompletedEventArgs() : base(null, null, null, null, false, null)
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00003CFC File Offset: 0x000030FC
		public ISvgDocument Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x04000630 RID: 1584
		private ISvgDocument _document;
	}
}
