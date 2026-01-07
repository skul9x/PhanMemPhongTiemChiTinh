using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x020001D5 RID: 469
	public class CodecsVectorImageInfo
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsVectorImageInfo()
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000036A0 File Offset: 0x00002AA0
		internal unsafe CodecsVectorImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000036BC File Offset: 0x00002ABC
		public unsafe bool IsVectorFile
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._fileInfo + 2212L / (long)sizeof(_FILEINFO)) != 0;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000036E4 File Offset: 0x00002AE4
		public unsafe double ParallelogramMinX
		{
			get
			{
				return *(double*)(this._fileInfo + 2220L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00003704 File Offset: 0x00002B04
		public unsafe double ParallelogramMinY
		{
			get
			{
				return *(double*)(this._fileInfo + 2228L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00003724 File Offset: 0x00002B24
		public unsafe double ParallelogramMinZ
		{
			get
			{
				return *(double*)(this._fileInfo + 2236L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00003744 File Offset: 0x00002B44
		public unsafe double ParallelogramMaxX
		{
			get
			{
				return *(double*)(this._fileInfo + 2248L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00003764 File Offset: 0x00002B64
		public unsafe double ParallelogramMaxY
		{
			get
			{
				return *(double*)(this._fileInfo + 2256L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00003784 File Offset: 0x00002B84
		public unsafe double ParallelogramMaxZ
		{
			get
			{
				return *(double*)(this._fileInfo + 2264L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000037A4 File Offset: 0x00002BA4
		public unsafe CodecsVectorUnit Unit
		{
			get
			{
				return (CodecsVectorUnit)(*(int*)(this._fileInfo + 2276L / (long)sizeof(_FILEINFO)));
			}
		}

		// Token: 0x0400061F RID: 1567
		private unsafe _FILEINFO* _fileInfo;
	}
}
