using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C7 RID: 199
	[Guid("0002096C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Documents : IEnumerable
	{
		// Token: 0x0600015C RID: 348
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600015D RID: 349
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600015E RID: 350
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600015F RID: 351
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000160 RID: 352
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000CD RID: 205
		[DispId(0)]
		Document this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000162 RID: 354
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x06000163 RID: 355
		[TypeLibFunc(64)]
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document AddOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Template, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewTemplate);

		// Token: 0x06000164 RID: 356
		[DispId(12)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenOld([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x06000165 RID: 357
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoPrompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat);

		// Token: 0x06000166 RID: 358
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Template, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible);

		// Token: 0x06000167 RID: 359
		[TypeLibFunc(64)]
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open2000([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible);

		// Token: 0x06000168 RID: 360
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckOut([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000169 RID: 361
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckOut([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600016A RID: 362
		[TypeLibFunc(64)]
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open2002([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoEncodingDialog);

		// Token: 0x0600016B RID: 363
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoEncodingDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object XMLTransform);

		// Token: 0x0600016C RID: 364
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenNoRepairDialog([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoEncodingDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object XMLTransform);

		// Token: 0x0600016D RID: 365
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document AddBlogDocument([MarshalAs(UnmanagedType.BStr)] [In] string ProviderID, [MarshalAs(UnmanagedType.BStr)] [In] string PostURL, [MarshalAs(UnmanagedType.BStr)] [In] string BlogName, [MarshalAs(UnmanagedType.BStr)] [In] string PostID = "");
	}
}
