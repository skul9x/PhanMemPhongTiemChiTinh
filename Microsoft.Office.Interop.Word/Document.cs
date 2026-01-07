using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E1 RID: 481
	[Guid("0002096B-0000-0000-C000-000000000046")]
	[CoClass(typeof(DocumentClass))]
	[ComImport]
	public interface Document : _Document, DocumentEvents2_Event
	{
	}
}
