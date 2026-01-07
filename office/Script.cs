using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000064 RID: 100
	[TypeLibType(4288)]
	[DefaultMember("ScriptText")]
	[Guid("000C0341-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Script : _IMsoDispObj
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060002F7 RID: 759
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060002F8 RID: 760
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060002F9 RID: 761
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060002FA RID: 762
		// (set) Token: 0x060002FB RID: 763
		[DispId(1610809345)]
		string Extended { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060002FC RID: 764
		// (set) Token: 0x060002FD RID: 765
		[DispId(1610809347)]
		string Id { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060002FE RID: 766
		// (set) Token: 0x060002FF RID: 767
		[DispId(1610809349)]
		MsoScriptLanguage Language { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000300 RID: 768
		[DispId(1610809351)]
		MsoScriptLocation Location { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000301 RID: 769
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000302 RID: 770
		[DispId(1610809353)]
		object Shape { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000303 RID: 771
		// (set) Token: 0x06000304 RID: 772
		[DispId(0)]
		[IndexerName("ScriptText")]
		string ScriptText { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
