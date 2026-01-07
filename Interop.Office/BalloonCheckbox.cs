using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200006F RID: 111
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0328-0000-0000-C000-000000000046")]
	[ComImport]
	public interface BalloonCheckbox : _IMsoDispObj
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060003FE RID: 1022
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060003FF RID: 1023
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000400 RID: 1024
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000401 RID: 1025
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000402 RID: 1026
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000404 RID: 1028
		// (set) Token: 0x06000403 RID: 1027
		[DispId(1610809347)]
		bool Checked { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000406 RID: 1030
		// (set) Token: 0x06000405 RID: 1029
		[DispId(1610809349)]
		string Text { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
