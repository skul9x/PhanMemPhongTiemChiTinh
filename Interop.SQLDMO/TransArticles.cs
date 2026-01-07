using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200017B RID: 379
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10030203-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface TransArticles : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06001A57 RID: 6743
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06001A58 RID: 6744
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06001A59 RID: 6745
		// (set) Token: 0x06001A5A RID: 6746
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06001A5B RID: 6747
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001A5C RID: 6748
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_TransArticle Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001A5D RID: 6749
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06001A5E RID: 6750
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001A5F RID: 6751
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_TransArticle ItemByID([In] int ID);

		// Token: 0x06001A60 RID: 6752
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _TransArticle Object);

		// Token: 0x06001A61 RID: 6753
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001A62 RID: 6754
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
