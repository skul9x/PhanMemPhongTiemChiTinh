using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000260 RID: 608
	[TypeLibType(4304)]
	[DefaultMember("Name")]
	[Guid("5E9A888C-E5DC-4DCB-8308-3C91FB61E6F4")]
	[ComImport]
	public interface SmartTagType
	{
		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06001DBC RID: 7612
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [TypeLibFunc(64)] [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06001DBD RID: 7613
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06001DBE RID: 7614
		[DispId(1001)]
		int Creator { [TypeLibFunc(64)] [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06001DBF RID: 7615
		[DispId(1002)]
		object Parent { [DispId(1002)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06001DC0 RID: 7616
		[DispId(1003)]
		SmartTagActions SmartTagActions { [DispId(1003)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06001DC1 RID: 7617
		[DispId(1004)]
		SmartTagRecognizers SmartTagRecognizers { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06001DC2 RID: 7618
		[DispId(1005)]
		string FriendlyName { [DispId(1005)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
