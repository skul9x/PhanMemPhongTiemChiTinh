using System;

namespace Leadtools.Codecs
{
	// Token: 0x020001D3 RID: 467
	public class CodecsPstImageInfo
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPstImageInfo()
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000035C0 File Offset: 0x000029C0
		internal unsafe CodecsPstImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000035DC File Offset: 0x000029DC
		public unsafe int MessageCount
		{
			get
			{
				return *(int*)(this._fileInfo + 2280L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x0400061D RID: 1565
		private unsafe _FILEINFO* _fileInfo;
	}
}
