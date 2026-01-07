using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B1 RID: 177
	[DefaultMember("Item")]
	[Guid("10022406-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface NameList : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000861 RID: 2145
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000862 RID: 2146
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000863 RID: 2147
		// (set) Token: 0x06000864 RID: 2148
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000865 RID: 2149
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000866 RID: 2150
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000867 RID: 2151
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000868 RID: 2152
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000869 RID: 2153
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600086A RID: 2154
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int FindName([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
