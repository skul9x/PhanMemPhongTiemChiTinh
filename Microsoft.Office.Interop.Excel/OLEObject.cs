using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200039E RID: 926
	[CoClass(typeof(OLEObjectClass))]
	[Guid("000208A2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEObject : _OLEObject, OLEObjectEvents_Event
	{
	}
}
