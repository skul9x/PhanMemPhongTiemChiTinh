using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000162 RID: 354
	[Guid("000209E0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface HangulHanjaConversionDictionaries : IEnumerable
	{
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06000EFE RID: 3838
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06000EFF RID: 3839
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06000F00 RID: 3840
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F01 RID: 3841
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06000F02 RID: 3842
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06000F03 RID: 3843
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06000F04 RID: 3844
		// (set) Token: 0x06000F05 RID: 3845
		[DispId(3)]
		Dictionary ActiveCustomDictionary { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06000F06 RID: 3846
		[DispId(4)]
		Dictionary BuiltinDictionary { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000F07 RID: 3847
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000F08 RID: 3848
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000F09 RID: 3849
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();
	}
}
