using System;

namespace System.IO.Compression
{
	/// <summary> Specifies whether to compress or decompress the underlying stream.</summary>
	// Token: 0x02000417 RID: 1047
	[__DynamicallyInvokable]
	public enum CompressionMode
	{
		/// <summary>Decompresses the underlying stream.</summary>
		// Token: 0x04002148 RID: 8520
		[__DynamicallyInvokable]
		Decompress,
		/// <summary>Compresses the underlying stream.</summary>
		// Token: 0x04002149 RID: 8521
		[__DynamicallyInvokable]
		Compress
	}
}
