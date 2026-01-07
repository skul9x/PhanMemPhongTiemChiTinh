using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x0200018E RID: 398
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class WriteStreamClosedEventArgs : EventArgs
	{
		// Token: 0x06000F48 RID: 3912 RVA: 0x0004F55F File Offset: 0x0004D75F
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public WriteStreamClosedEventArgs()
		{
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0004F567 File Offset: 0x0004D767
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Exception Error
		{
			get
			{
				return null;
			}
		}
	}
}
