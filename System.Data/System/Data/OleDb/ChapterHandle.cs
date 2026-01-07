using System;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;

namespace System.Data.OleDb
{
	// Token: 0x02000287 RID: 647
	internal sealed class ChapterHandle : WrappedIUnknown
	{
		// Token: 0x06002701 RID: 9985 RVA: 0x001083B8 File Offset: 0x001077B8
		internal static ChapterHandle CreateChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset)
		{
			if (chapteredRowset == null || IntPtr.Zero == binding.ReadIntPtr(valueOffset))
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapteredRowset, binding, valueOffset);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x001083EC File Offset: 0x001077EC
		internal static ChapterHandle CreateChapterHandle(IntPtr chapter)
		{
			if (IntPtr.Zero == chapter)
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapter);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x00108414 File Offset: 0x00107814
		private ChapterHandle(IntPtr chapter) : base(null)
		{
			this._chapterHandle = chapter;
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x00108430 File Offset: 0x00107830
		private ChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset) : base(chapteredRowset)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this._chapterHandle = binding.InterlockedExchangePointer(valueOffset);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x00108478 File Offset: 0x00107878
		internal IntPtr HChapter
		{
			get
			{
				return this._chapterHandle;
			}
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x0010848C File Offset: 0x0010788C
		protected override bool ReleaseHandle()
		{
			IntPtr chapterHandle = this._chapterHandle;
			this._chapterHandle = IntPtr.Zero;
			if (IntPtr.Zero != this.handle && IntPtr.Zero != chapterHandle)
			{
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB> Chapter=%Id\n", chapterHandle);
				OleDbHResult a = NativeOledbWrapper.IChapteredRowsetReleaseChapter(this.handle, chapterHandle);
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB|RET> %08X{HRESULT}\n", a);
			}
			return base.ReleaseHandle();
		}

		// Token: 0x040019E6 RID: 6630
		internal static readonly ChapterHandle DB_NULL_HCHAPTER = new ChapterHandle(IntPtr.Zero);

		// Token: 0x040019E7 RID: 6631
		private IntPtr _chapterHandle;
	}
}
