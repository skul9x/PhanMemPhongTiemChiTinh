using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000019 RID: 25
	[Guid("EAA7C309-BBEC-49D5-821D-64D966CB667F")]
	[TypeLibType(4160)]
	[DefaultMember("Verbs")]
	[ComImport]
	public interface FolderItems3 : FolderItems2
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009F RID: 159
		[DispId(1610743808)]
		int Count { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A0 RID: 160
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A1 RID: 161
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060000A2 RID: 162
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItem Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object index);

		// Token: 0x060000A3 RID: 163
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000A4 RID: 164
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeVerbEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs);

		// Token: 0x060000A5 RID: 165
		[DispId(1610874880)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Filter([In] int grfFlags, [MarshalAs(UnmanagedType.BStr)] [In] string bstrFileSpec);

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A6 RID: 166
		[DispId(0)]
		[IndexerName("Verbs")]
		FolderItemVerbs Verbs { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
