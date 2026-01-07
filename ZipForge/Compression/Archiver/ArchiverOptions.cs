using System;
using System.ComponentModel;
using System.IO;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x0200002D RID: 45
	[ToolboxItem(false)]
	public class ArchiverOptions : Component
	{
		// Token: 0x0600018D RID: 397 RVA: 0x0000989C File Offset: 0x0000889C
		public void Assign(object Source)
		{
			if (Source is ArchiverOptions)
			{
				ArchiverOptions archiverOptions = (ArchiverOptions)Source;
				this.a = archiverOptions.StorePath;
				this.b = archiverOptions.Recurse;
				this.d = archiverOptions.Overwrite;
				this.e = archiverOptions.CreateDirs;
				this.f = archiverOptions.ReplaceReadOnly;
				this.g = archiverOptions.SetAttributes;
				this.h = archiverOptions.SearchAttr;
				this.i = archiverOptions.FlushBuffers;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009918 File Offset: 0x00008918
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00009920 File Offset: 0x00008920
		[Description("Specifies if archive operation will search files recursively.")]
		public bool Recurse
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009929 File Offset: 0x00008929
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00009931 File Offset: 0x00008931
		[Description("Defines how path infromation will be stored for the file or directory within the archive file.")]
		public StorePathMode StorePath
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000993A File Offset: 0x0000893A
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00009942 File Offset: 0x00008942
		[Description("Specifies how the files being added to the archive will be opened for simulatenous access.")]
		public FileShare ShareMode
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000994B File Offset: 0x0000894B
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00009953 File Offset: 0x00008953
		[Description("Specifies whether extracted files will overwrite existing files.")]
		public OverwriteMode Overwrite
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000995C File Offset: 0x0000895C
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00009964 File Offset: 0x00008964
		[Description("Specifies whether to create folders when extracing an archive.")]
		public bool CreateDirs
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000996D File Offset: 0x0000896D
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00009975 File Offset: 0x00008975
		[Description("Specifies whether to replace read only files when extracting files from archive.")]
		public bool ReplaceReadOnly
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000997E File Offset: 0x0000897E
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009986 File Offset: 0x00008986
		[Description("Determines whether attributes stored within the archive will be applied to extracted files.")]
		public bool SetAttributes
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000998F File Offset: 0x0000898F
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009997 File Offset: 0x00008997
		[Description("Specifies the special files to include in addition to all normal files.")]
		public FileAttributes SearchAttr
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600019E RID: 414 RVA: 0x000099A0 File Offset: 0x000089A0
		// (set) Token: 0x0600019F RID: 415 RVA: 0x000099A8 File Offset: 0x000089A8
		[Description("Specifies whether the file buffers are flushed after archive file modification and after extracting files from archive.")]
		public bool FlushBuffers
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000099B4 File Offset: 0x000089B4
		public ArchiverOptions()
		{
			this.a = StorePathMode.RelativePath;
			this.b = true;
			this.d = OverwriteMode.Always;
			this.e = true;
			this.f = true;
			this.g = true;
			this.h = (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted);
			this.c = FileShare.ReadWrite;
			this.i = true;
		}

		// Token: 0x0400012A RID: 298
		private StorePathMode a;

		// Token: 0x0400012B RID: 299
		private bool b;

		// Token: 0x0400012C RID: 300
		private FileShare c;

		// Token: 0x0400012D RID: 301
		private OverwriteMode d;

		// Token: 0x0400012E RID: 302
		private bool e;

		// Token: 0x0400012F RID: 303
		private bool f;

		// Token: 0x04000130 RID: 304
		private bool g;

		// Token: 0x04000131 RID: 305
		private FileAttributes h;

		// Token: 0x04000132 RID: 306
		private bool i;
	}
}
