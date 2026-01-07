using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E7 RID: 743
	[TypeLibType(4096)]
	[Guid("00024466-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface Speech
	{
		// Token: 0x06003DD4 RID: 15828
		[DispId(2017)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakAsync, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakXML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Purge);

		// Token: 0x17001F1A RID: 7962
		// (get) Token: 0x06003DD5 RID: 15829
		// (set) Token: 0x06003DD6 RID: 15830
		[DispId(168)]
		XlSpeakDirection Direction { [DispId(168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F1B RID: 7963
		// (get) Token: 0x06003DD7 RID: 15831
		// (set) Token: 0x06003DD8 RID: 15832
		[DispId(2235)]
		bool SpeakCellOnEnter { [DispId(2235)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2235)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
