using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D1 RID: 465
	[TypeLibType(4112)]
	[Guid("00024466-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISpeech
	{
		// Token: 0x06002043 RID: 8259
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakAsync, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakXML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Purge);

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06002044 RID: 8260
		// (set) Token: 0x06002045 RID: 8261
		[DispId(168)]
		XlSpeakDirection Direction { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06002046 RID: 8262
		// (set) Token: 0x06002047 RID: 8263
		[DispId(2235)]
		bool SpeakCellOnEnter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
