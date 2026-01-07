using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FD RID: 253
	[TypeLibType(4288)]
	[Guid("000C0376-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Permission : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000881 RID: 2177
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000882 RID: 2178
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000495 RID: 1173
		[DispId(0)]
		UserPermission this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000884 RID: 2180
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000885 RID: 2181
		// (set) Token: 0x06000886 RID: 2182
		[DispId(2)]
		bool EnableTrustedBrowser { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000887 RID: 2183
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserPermission Add([MarshalAs(UnmanagedType.BStr)] [In] string UserId, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Permission, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExpirationDate);

		// Token: 0x06000888 RID: 2184
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyPolicy([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000889 RID: 2185
		[DispId(5)]
		object Parent { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600088A RID: 2186
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAll();

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x0600088B RID: 2187
		// (set) Token: 0x0600088C RID: 2188
		[DispId(7)]
		bool Enabled { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x0600088D RID: 2189
		// (set) Token: 0x0600088E RID: 2190
		[DispId(8)]
		string RequestPermissionURL { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x0600088F RID: 2191
		[DispId(9)]
		string PolicyName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000890 RID: 2192
		[DispId(10)]
		string PolicyDescription { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000891 RID: 2193
		// (set) Token: 0x06000892 RID: 2194
		[DispId(11)]
		bool StoreLicenses { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000893 RID: 2195
		// (set) Token: 0x06000894 RID: 2196
		[DispId(12)]
		string DocumentAuthor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000895 RID: 2197
		[DispId(13)]
		bool PermissionFromPolicy { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000896 RID: 2198
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
