using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200015E RID: 350
	[Guid("000209A9-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface InlineShapes : IEnumerable
	{
		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06000EDB RID: 3803
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06000EDC RID: 3804
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06000EDD RID: 3805
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06000EDE RID: 3806
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EDF RID: 3807
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000EE0 RID: 3808
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape Item([In] int Index);

		// Token: 0x06000EE1 RID: 3809
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EE2 RID: 3810
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EE3 RID: 3811
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddOLEControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EE4 RID: 3812
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape New([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000EE5 RID: 3813
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddHorizontalLine([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EE6 RID: 3814
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddHorizontalLineStandard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EE7 RID: 3815
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddPictureBullet([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);
	}
}
