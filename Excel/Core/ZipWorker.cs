using System;
using System.IO;
using Excel.Log;
using ICSharpCode.SharpZipLib.Zip;

namespace Excel.Core
{
	// Token: 0x02000039 RID: 57
	public class ZipWorker : IDisposable
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004984 File Offset: 0x00002B84
		public bool IsValid
		{
			get
			{
				return this._isValid;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000498C File Offset: 0x00002B8C
		public string TempPath
		{
			get
			{
				return this._tempPath;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004994 File Offset: 0x00002B94
		public string ExceptionMessage
		{
			get
			{
				return this._exceptionMessage;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000499C File Offset: 0x00002B9C
		public ZipWorker()
		{
			this._tempEnv = Path.GetTempPath();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000049BC File Offset: 0x00002BBC
		public bool Extract(Stream fileStream)
		{
			if (fileStream == null)
			{
				return false;
			}
			this.CleanFromTemp(false);
			this.NewTempPath();
			this._isValid = true;
			ZipFile zipFile = null;
			try
			{
				zipFile = new ZipFile(fileStream);
				foreach (object obj in zipFile)
				{
					ZipEntry entry = (ZipEntry)obj;
					this.ExtractZipEntry(zipFile, entry);
				}
			}
			catch (Exception ex)
			{
				this._isValid = false;
				this._exceptionMessage = ex.Message;
				this.CleanFromTemp(true);
			}
			finally
			{
				fileStream.Close();
				if (zipFile != null)
				{
					zipFile.Close();
				}
			}
			return this._isValid && this.CheckFolderTree();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00004A70 File Offset: 0x00002C70
		public Stream GetSharedStringsStream()
		{
			return ZipWorker.GetStream(Path.Combine(this._xlPath, string.Format("sharedStrings.{0}", this._format)));
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00004A92 File Offset: 0x00002C92
		public Stream GetStylesStream()
		{
			return ZipWorker.GetStream(Path.Combine(this._xlPath, string.Format("styles.{0}", this._format)));
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public Stream GetWorkbookStream()
		{
			return ZipWorker.GetStream(Path.Combine(this._xlPath, string.Format("workbook.{0}", this._format)));
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004AD6 File Offset: 0x00002CD6
		public Stream GetWorksheetStream(int sheetId)
		{
			return ZipWorker.GetStream(Path.Combine(Path.Combine(this._xlPath, "worksheets"), string.Format("sheet{0}.{1}", sheetId, this._format)));
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004B08 File Offset: 0x00002D08
		public Stream GetWorksheetStream(string sheetPath)
		{
			if (sheetPath.StartsWith("/xl/"))
			{
				sheetPath = sheetPath.Substring(4);
			}
			return ZipWorker.GetStream(Path.Combine(this._xlPath, sheetPath));
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004B31 File Offset: 0x00002D31
		public Stream GetWorkbookRelsStream()
		{
			return ZipWorker.GetStream(Path.Combine(this._xlPath, Path.Combine("_rels", string.Format("workbook.{0}.rels", this._format))));
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00004B60 File Offset: 0x00002D60
		private void CleanFromTemp(bool catchIoError)
		{
			if (string.IsNullOrEmpty(this._tempPath))
			{
				return;
			}
			this._isCleaned = true;
			try
			{
				if (Directory.Exists(this._tempPath))
				{
					Directory.Delete(this._tempPath, true);
				}
			}
			catch (IOException)
			{
				if (!catchIoError)
				{
					throw;
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004BB8 File Offset: 0x00002DB8
		private void ExtractZipEntry(ZipFile zipFile, ZipEntry entry)
		{
			if (!entry.IsCompressionMethodSupported() || string.IsNullOrEmpty(entry.Name))
			{
				return;
			}
			string text = Path.Combine(this._tempPath, entry.Name);
			string path = entry.IsDirectory ? text : Path.GetDirectoryName(Path.GetFullPath(text));
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			if (!entry.IsFile)
			{
				return;
			}
			using (FileStream fileStream = File.Create(text))
			{
				if (this.buffer == null)
				{
					this.buffer = new byte[4096];
				}
				using (Stream inputStream = zipFile.GetInputStream(entry))
				{
					int count;
					while ((count = inputStream.Read(this.buffer, 0, this.buffer.Length)) > 0)
					{
						fileStream.Write(this.buffer, 0, count);
					}
				}
				fileStream.Flush();
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004CAC File Offset: 0x00002EAC
		private void NewTempPath()
		{
			string str = Guid.NewGuid().ToString("N");
			this._tempPath = Path.Combine(this._tempEnv, "TMP_Z" + DateTime.Now.ToFileTimeUtc().ToString() + str);
			this._isCleaned = false;
			LogManager.Log<ZipWorker>(this).Debug("Using temp path {0}", new object[]
			{
				this._tempPath
			});
			Directory.CreateDirectory(this._tempPath);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004D34 File Offset: 0x00002F34
		private bool CheckFolderTree()
		{
			this._xlPath = Path.Combine(this._tempPath, "xl");
			return Directory.Exists(this._xlPath) && Directory.Exists(Path.Combine(this._xlPath, "worksheets")) && File.Exists(Path.Combine(this._xlPath, "workbook.{0}")) && File.Exists(Path.Combine(this._xlPath, "styles.{0}"));
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004DA9 File Offset: 0x00002FA9
		private static Stream GetStream(string filePath)
		{
			if (File.Exists(filePath))
			{
				return File.Open(filePath, FileMode.Open, FileAccess.Read);
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004DBD File Offset: 0x00002FBD
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00004DCC File Offset: 0x00002FCC
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing && !this._isCleaned)
				{
					this.CleanFromTemp(false);
				}
				this.buffer = null;
				this.disposed = true;
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00004DF8 File Offset: 0x00002FF8
		~ZipWorker()
		{
			this.Dispose(false);
		}

		// Token: 0x04000126 RID: 294
		private const string TMP = "TMP_Z";

		// Token: 0x04000127 RID: 295
		private const string FOLDER_xl = "xl";

		// Token: 0x04000128 RID: 296
		private const string FOLDER_worksheets = "worksheets";

		// Token: 0x04000129 RID: 297
		private const string FILE_sharedStrings = "sharedStrings.{0}";

		// Token: 0x0400012A RID: 298
		private const string FILE_styles = "styles.{0}";

		// Token: 0x0400012B RID: 299
		private const string FILE_workbook = "workbook.{0}";

		// Token: 0x0400012C RID: 300
		private const string FILE_sheet = "sheet{0}.{1}";

		// Token: 0x0400012D RID: 301
		private const string FOLDER_rels = "_rels";

		// Token: 0x0400012E RID: 302
		private const string FILE_rels = "workbook.{0}.rels";

		// Token: 0x0400012F RID: 303
		private byte[] buffer;

		// Token: 0x04000130 RID: 304
		private bool disposed;

		// Token: 0x04000131 RID: 305
		private bool _isCleaned;

		// Token: 0x04000132 RID: 306
		private string _tempPath;

		// Token: 0x04000133 RID: 307
		private string _tempEnv;

		// Token: 0x04000134 RID: 308
		private string _exceptionMessage;

		// Token: 0x04000135 RID: 309
		private string _xlPath;

		// Token: 0x04000136 RID: 310
		private string _format = "xml";

		// Token: 0x04000137 RID: 311
		private bool _isValid;
	}
}
