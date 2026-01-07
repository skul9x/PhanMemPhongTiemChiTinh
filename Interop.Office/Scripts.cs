using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000065 RID: 101
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0340-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Scripts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060002F7 RID: 759
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060002F8 RID: 760
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060002F9 RID: 761
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060002FA RID: 762
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002FB RID: 763
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060002FC RID: 764
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060002FD RID: 765
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Add([IDispatchConstant] [MarshalAs(UnmanagedType.IDispatch)] [In] [Optional] object Anchor, [In] MsoScriptLocation Location = MsoScriptLocation.msoScriptLocationInBody, [In] MsoScriptLanguage Language = MsoScriptLanguage.msoScriptLanguageVisualBasic, [MarshalAs(UnmanagedType.BStr)] [In] string Id = "", [MarshalAs(UnmanagedType.BStr)] [In] string Extended = "", [MarshalAs(UnmanagedType.BStr)] [In] string ScriptText = "");

		// Token: 0x060002FE RID: 766
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
