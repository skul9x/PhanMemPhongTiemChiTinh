using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000091 RID: 145
	[Guid("55F88896-7708-11D1-ACEB-006008961DA5")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ICommandBarComboBoxEvents
	{
		// Token: 0x06000536 RID: 1334
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Change([MarshalAs(UnmanagedType.Interface)] [In] CommandBarComboBox Ctrl);
	}
}
