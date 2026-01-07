using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000072 RID: 114
	public abstract class BaseArchiveStorage : IArchiveStorage
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x000157BE File Offset: 0x000147BE
		protected BaseArchiveStorage(FileUpdateMode updateMode)
		{
			this.updateMode_ = updateMode;
		}

		// Token: 0x06000452 RID: 1106
		public abstract Stream GetTemporaryOutput();

		// Token: 0x06000453 RID: 1107
		public abstract Stream ConvertTemporaryToFinal();

		// Token: 0x06000454 RID: 1108
		public abstract Stream MakeTemporaryCopy(Stream stream);

		// Token: 0x06000455 RID: 1109
		public abstract Stream OpenForDirectUpdate(Stream stream);

		// Token: 0x06000456 RID: 1110
		public abstract void Dispose();

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x000157CD File Offset: 0x000147CD
		public FileUpdateMode UpdateMode
		{
			get
			{
				return this.updateMode_;
			}
		}

		// Token: 0x040002CB RID: 715
		private FileUpdateMode updateMode_;
	}
}
