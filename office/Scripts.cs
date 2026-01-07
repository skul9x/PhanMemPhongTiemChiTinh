using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000065 RID: 101
	[Guid("000C0340-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Scripts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000305 RID: 773
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000306 RID: 774
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000307 RID: 775
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000308 RID: 776
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000309 RID: 777
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600030A RID: 778
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600030B RID: 779
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Add([IDispatchConstant] [MarshalAs(UnmanagedType.IDispatch)] [In] [Optional] object Anchor, [In] MsoScriptLocation Location = MsoScriptLocation.msoScriptLocationInBody, [In] MsoScriptLanguage Language = MsoScriptLanguage.msoScriptLanguageVisualBasic, [MarshalAs(UnmanagedType.BStr)] [In] string Id = "", [MarshalAs(UnmanagedType.BStr)] [In] string Extended = "", [MarshalAs(UnmanagedType.BStr)] [In] string ScriptText = "");

		// Token: 0x0600030C RID: 780
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
