using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000100 RID: 256
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[Guid("00020936-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoTextEntry
	{
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600098D RID: 2445
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600098E RID: 2446
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600098F RID: 2447
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000990 RID: 2448
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000991 RID: 2449
		// (set) Token: 0x06000992 RID: 2450
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000993 RID: 2451
		[DispId(3)]
		string StyleName { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000994 RID: 2452
		// (set) Token: 0x06000995 RID: 2453
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000996 RID: 2454
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000997 RID: 2455
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Insert([MarshalAs(UnmanagedType.Interface)] [In] Range Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RichText);
	}
}
