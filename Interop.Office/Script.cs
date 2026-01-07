using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000064 RID: 100
	[Guid("000C0341-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("ScriptText")]
	[ComImport]
	public interface Script : _IMsoDispObj
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060002E9 RID: 745
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060002EA RID: 746
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060002EB RID: 747
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060002EC RID: 748
		// (set) Token: 0x060002ED RID: 749
		[DispId(1610809345)]
		string Extended { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060002EE RID: 750
		// (set) Token: 0x060002EF RID: 751
		[DispId(1610809347)]
		string Id { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060002F0 RID: 752
		// (set) Token: 0x060002F1 RID: 753
		[DispId(1610809349)]
		MsoScriptLanguage Language { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060002F2 RID: 754
		[DispId(1610809351)]
		MsoScriptLocation Location { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002F3 RID: 755
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060002F4 RID: 756
		[DispId(1610809353)]
		object Shape { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060002F5 RID: 757
		// (set) Token: 0x060002F6 RID: 758
		[DispId(0)]
		[IndexerName("ScriptText")]
		string ScriptText { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
