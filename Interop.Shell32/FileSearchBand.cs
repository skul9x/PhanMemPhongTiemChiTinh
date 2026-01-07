using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000030 RID: 48
	[CoClass(typeof(FileSearchBandClass))]
	[Guid("2D91EEA1-9932-11D2-BE86-00A0C9A83DA1")]
	[ComImport]
	public interface FileSearchBand : IFileSearchBand
	{
	}
}
