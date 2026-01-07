using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A7 RID: 679
	[TypeLibType(4288)]
	[DefaultMember("IsMapped")]
	[Guid("0C1FABE7-F737-406F-9CA3-B07661F9D1A2")]
	[ComImport]
	public interface XMLMapping
	{
		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600207D RID: 8317
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600207E RID: 8318
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600207F RID: 8319
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06002080 RID: 8320
		[DispId(0)]
		[IndexerName("IsMapped")]
		bool IsMapped { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06002081 RID: 8321
		[DispId(1)]
		CustomXMLPart CustomXMLPart { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06002082 RID: 8322
		[DispId(2)]
		CustomXMLNode CustomXMLNode { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002083 RID: 8323
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool SetMapping([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart Source = null);

		// Token: 0x06002084 RID: 8324
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002085 RID: 8325
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool SetMappingByNode([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Node);

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06002086 RID: 8326
		[DispId(6)]
		string XPath { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06002087 RID: 8327
		[DispId(7)]
		string PrefixMappings { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
