using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000045 RID: 69
	public class FastZipEvents
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x0000FA88 File Offset: 0x0000EA88
		public bool OnDirectoryFailure(string directory, Exception e)
		{
			bool result = false;
			DirectoryFailureHandler directoryFailure = this.DirectoryFailure;
			if (directoryFailure != null)
			{
				ScanFailureEventArgs scanFailureEventArgs = new ScanFailureEventArgs(directory, e);
				directoryFailure(this, scanFailureEventArgs);
				result = scanFailureEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000FABC File Offset: 0x0000EABC
		public bool OnFileFailure(string file, Exception e)
		{
			FileFailureHandler fileFailure = this.FileFailure;
			bool flag = fileFailure != null;
			if (flag)
			{
				ScanFailureEventArgs scanFailureEventArgs = new ScanFailureEventArgs(file, e);
				fileFailure(this, scanFailureEventArgs);
				flag = scanFailureEventArgs.ContinueRunning;
			}
			return flag;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000FAF4 File Offset: 0x0000EAF4
		public bool OnProcessFile(string file)
		{
			bool result = true;
			ProcessFileHandler processFile = this.ProcessFile;
			if (processFile != null)
			{
				ScanEventArgs scanEventArgs = new ScanEventArgs(file);
				this.ProcessFile(this, scanEventArgs);
				result = scanEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000FB2C File Offset: 0x0000EB2C
		public bool OnCompletedFile(string file)
		{
			bool result = true;
			CompletedFileHandler completedFile = this.CompletedFile;
			if (completedFile != null)
			{
				ScanEventArgs scanEventArgs = new ScanEventArgs(file);
				completedFile(this, scanEventArgs);
				result = scanEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000FB5C File Offset: 0x0000EB5C
		public bool OnProcessDirectory(string directory, bool hasMatchingFiles)
		{
			bool result = true;
			ProcessDirectoryHandler processDirectory = this.ProcessDirectory;
			if (processDirectory != null)
			{
				DirectoryEventArgs directoryEventArgs = new DirectoryEventArgs(directory, hasMatchingFiles);
				processDirectory(this, directoryEventArgs);
				result = directoryEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000FB8D File Offset: 0x0000EB8D
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000FB95 File Offset: 0x0000EB95
		public TimeSpan ProgressInterval
		{
			get
			{
				return this.progressInterval_;
			}
			set
			{
				this.progressInterval_ = value;
			}
		}

		// Token: 0x040001C9 RID: 457
		public ProcessDirectoryHandler ProcessDirectory;

		// Token: 0x040001CA RID: 458
		public ProcessFileHandler ProcessFile;

		// Token: 0x040001CB RID: 459
		public ProgressHandler Progress;

		// Token: 0x040001CC RID: 460
		public CompletedFileHandler CompletedFile;

		// Token: 0x040001CD RID: 461
		public DirectoryFailureHandler DirectoryFailure;

		// Token: 0x040001CE RID: 462
		public FileFailureHandler FileFailure;

		// Token: 0x040001CF RID: 463
		private TimeSpan progressInterval_ = TimeSpan.FromSeconds(3.0);
	}
}
