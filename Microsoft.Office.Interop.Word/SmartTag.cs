using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000234 RID: 564
	[DefaultMember("Name")]
	[Guid("000209ED-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface SmartTag
	{
		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06001CBB RID: 7355
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [TypeLibFunc(64)] [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06001CBC RID: 7356
		[DispId(2)]
		string XML { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06001CBD RID: 7357
		[DispId(3)]
		Range Range { [TypeLibFunc(64)] [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06001CBE RID: 7358
		[DispId(4)]
		string DownloadURL { [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06001CBF RID: 7359
		[DispId(5)]
		CustomProperties Properties { [TypeLibFunc(64)] [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06001CC0 RID: 7360
		[DispId(1000)]
		Application Application { [TypeLibFunc(64)] [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06001CC1 RID: 7361
		[DispId(1001)]
		int Creator { [DispId(1001)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06001CC2 RID: 7362
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001CC3 RID: 7363
		[DispId(65535)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06001CC4 RID: 7364
		[DispId(11)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06001CC5 RID: 7365
		[DispId(1003)]
		SmartTagActions SmartTagActions { [TypeLibFunc(64)] [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06001CC6 RID: 7366
		[DispId(1004)]
		XMLNode XMLNode { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
