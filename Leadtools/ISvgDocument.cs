using System;
using System.Runtime.Serialization;

namespace Leadtools
{
	// Token: 0x02000313 RID: 787
	public interface ISvgDocument : IDisposable, ISerializable
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000D64 RID: 3428
		IntPtr Handle { get; }
	}
}
