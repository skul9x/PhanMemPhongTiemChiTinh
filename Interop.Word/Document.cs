using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000196 RID: 406
	[CoClass(typeof(DocumentClass))]
	[Guid("0002096B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Document : _Document, DocumentEvents_Event
	{
	}
}
