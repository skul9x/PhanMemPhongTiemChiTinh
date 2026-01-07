using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace VNS.Libs
{
	// Token: 0x02000061 RID: 97
	public class FTPclient
	{
		// Token: 0x06000260 RID: 608 RVA: 0x000163C4 File Offset: 0x000145C4
		public FTPclient()
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00016404 File Offset: 0x00014604
		public FTPclient(string Hostname)
		{
			this._hostname = Hostname;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00016454 File Offset: 0x00014654
		public FTPclient(string Hostname, string Username, string Password)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000164B4 File Offset: 0x000146B4
		public FTPclient(string Hostname, string Username, string Password, bool KeepAlive)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
			this._keepAlive = KeepAlive;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001651C File Offset: 0x0001471C
		public List<string> ListDirectory(string directory)
		{
			string directory2 = this.GetDirectory(directory);
			FtpWebRequest request = this.GetRequest(directory2);
			request.Method = "NLST";
			string text = this.GetStringResponse(request);
			text = text.Replace("\r\n", "\r").TrimEnd(new char[]
			{
				'\r'
			});
			List<string> list = new List<string>();
			list.AddRange(text.Split(new char[]
			{
				'\r'
			}));
			return list;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x000165A0 File Offset: 0x000147A0
		public FTPdirectory ListDirectoryDetail()
		{
			return this.ListDirectoryDetail("", false);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000165C0 File Offset: 0x000147C0
		public FTPdirectory ListDirectoryDetail(string directory)
		{
			return this.ListDirectoryDetail(directory, false);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000165DC File Offset: 0x000147DC
		public FTPdirectory ListDirectoryDetail(string directory, bool doDateTimeStamp)
		{
			string directory2 = this.GetDirectory(directory);
			FtpWebRequest request = this.GetRequest(directory2);
			request.Method = "LIST";
			string text = this.GetStringResponse(request);
			text = text.Replace("\r\n", "\r").TrimEnd(new char[]
			{
				'\r'
			});
			FTPdirectory ftpdirectory = new FTPdirectory(text, this._lastDirectory);
			if (doDateTimeStamp)
			{
				foreach (FTPfileInfo ftpfileInfo in ftpdirectory)
				{
					ftpfileInfo.FileDateTime = this.GetDateTimestamp(ftpfileInfo);
				}
			}
			return ftpdirectory;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000166AC File Offset: 0x000148AC
		public bool Upload(string localFilename, string targetFilename)
		{
			if (!File.Exists(localFilename))
			{
				throw new ApplicationException("File " + localFilename + " not found");
			}
			FileInfo fi = new FileInfo(localFilename);
			return this.Upload(fi, targetFilename);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000166F0 File Offset: 0x000148F0
		public bool Upload(FileInfo fi, string targetFilename)
		{
			string targetFilename2;
			if (string.IsNullOrEmpty(targetFilename))
			{
				targetFilename2 = this.CurrentDirectory + fi.Name;
			}
			else
			{
				targetFilename2 = targetFilename;
			}
			bool result;
			using (FileStream fileStream = fi.OpenRead())
			{
				try
				{
					result = this.Upload(fileStream, targetFilename2);
				}
				catch (Exception ex)
				{
					throw;
				}
				finally
				{
					fileStream.Close();
				}
			}
			return result;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00016788 File Offset: 0x00014988
		public bool Upload(Stream sourceStream, string targetFilename)
		{
			if (string.IsNullOrEmpty(targetFilename))
			{
				throw new ApplicationException("Target filename must be specified");
			}
			string uri = this.CreateURI(targetFilename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "STOR";
			request.UseBinary = true;
			request.ContentLength = sourceStream.Length;
			byte[] buffer = new byte[2048];
			bool result;
			try
			{
				try
				{
					sourceStream.Position = 0L;
					using (Stream requestStream = request.GetRequestStream())
					{
						int num;
						do
						{
							num = sourceStream.Read(buffer, 0, 2048);
							requestStream.Write(buffer, 0, num);
						}
						while (num >= 2048);
						requestStream.Close();
					}
					result = true;
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					sourceStream.Close();
				}
			}
			finally
			{
				if (sourceStream != null)
				{
					((IDisposable)sourceStream).Dispose();
				}
			}
			return result;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000168B0 File Offset: 0x00014AB0
		public bool Download(string sourceFilename, string localFilename, bool PermitOverwrite)
		{
			FileInfo targetFI = new FileInfo(localFilename);
			return this.Download(sourceFilename, targetFI, PermitOverwrite);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x000168D4 File Offset: 0x00014AD4
		public bool Download(FTPfileInfo file, string localFilename, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFilename, PermitOverwrite);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000168F4 File Offset: 0x00014AF4
		public bool Download(FTPfileInfo file, FileInfo localFI, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFI, PermitOverwrite);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00016914 File Offset: 0x00014B14
		public bool Download(string sourceFilename, FileInfo targetFI, bool PermitOverwrite)
		{
			if (targetFI.Exists && !PermitOverwrite)
			{
				throw new ApplicationException("Target file already exists");
			}
			if (string.IsNullOrEmpty(sourceFilename))
			{
				throw new ApplicationException("File not specified");
			}
			string uri = this.CreateURI(sourceFilename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "RETR";
			request.UseBinary = true;
			using (FtpWebResponse ftpWebResponse = (FtpWebResponse)request.GetResponse())
			{
				using (Stream responseStream = ftpWebResponse.GetResponseStream())
				{
					using (FileStream fileStream = targetFI.OpenWrite())
					{
						try
						{
							byte[] array = new byte[2048];
							int num;
							do
							{
								num = responseStream.Read(array, 0, array.Length);
								fileStream.Write(array, 0, num);
							}
							while (num != 0);
							responseStream.Close();
							fileStream.Flush();
							fileStream.Close();
						}
						catch (Exception)
						{
							fileStream.Close();
							targetFI.Delete();
							throw;
						}
					}
					responseStream.Close();
				}
				ftpWebResponse.Close();
			}
			return true;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00016A94 File Offset: 0x00014C94
		public bool FtpDelete(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "DELE";
			try
			{
				string stringResponse = this.GetStringResponse(request);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00016AE8 File Offset: 0x00014CE8
		public bool FtpFileExists(string filename)
		{
			bool result;
			try
			{
				long fileSize = this.GetFileSize(filename);
				result = true;
			}
			catch (WebException ex)
			{
				if (!ex.Message.Contains("550"))
				{
					throw;
				}
				result = false;
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00016B44 File Offset: 0x00014D44
		public bool FtpDirectoryExists(string remoteDir)
		{
			bool result;
			try
			{
				List<string> list = this.ListDirectory(remoteDir);
				result = true;
			}
			catch (WebException ex)
			{
				if (!ex.Message.Contains("550"))
				{
					throw;
				}
				result = false;
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00016BA0 File Offset: 0x00014DA0
		public long GetFileSize(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "SIZE";
			string stringResponse = this.GetStringResponse(request);
			return this.GetSize(request);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00016BE0 File Offset: 0x00014DE0
		public bool FtpRename(string sourceFilename, string newName)
		{
			string fullPath = this.GetFullPath(sourceFilename);
			if (!this.FtpFileExists(fullPath))
			{
				throw new FileNotFoundException("File " + fullPath + " not found");
			}
			string fullPath2 = this.GetFullPath(newName);
			if (fullPath2 == fullPath)
			{
				throw new ApplicationException("Source and target are the same");
			}
			if (this.FtpFileExists(fullPath2))
			{
				throw new ApplicationException("Target file " + fullPath2 + " already exists");
			}
			string uri = this.CreateURI(fullPath);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "RENAME";
			request.RenameTo = fullPath2;
			try
			{
				string stringResponse = this.GetStringResponse(request);
			}
			catch (Exception)
			{
				throw;
			}
			return true;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00016CB4 File Offset: 0x00014EB4
		public bool FtpCreateDirectory(string dirpath)
		{
			string uri = this.CreateURI(dirpath);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "MKD";
			try
			{
				string stringResponse = this.GetStringResponse(request);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00016D08 File Offset: 0x00014F08
		public bool FtpDeleteDirectory(string dirpath)
		{
			string uri = this.CreateURI(dirpath);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "RMD";
			try
			{
				string stringResponse = this.GetStringResponse(request);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00016D5C File Offset: 0x00014F5C
		public DateTime GetDateTimestamp(FTPfileInfo file)
		{
			DateTime dateTimestamp = this.GetDateTimestamp(file.Filename);
			file.FileDateTime = dateTimestamp;
			return dateTimestamp;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00016D84 File Offset: 0x00014F84
		public DateTime GetDateTimestamp(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "MDTM";
			return this.GetLastModified(request);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00016DBC File Offset: 0x00014FBC
		private string CreateURI(string filename)
		{
			string path;
			if (filename.Contains("/"))
			{
				path = this.AdjustDir(filename);
			}
			else
			{
				path = this.CurrentDirectory + filename;
			}
			string escapedPath = this.GetEscapedPath(path);
			return this.Hostname + escapedPath;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00016E10 File Offset: 0x00015010
		private FtpWebRequest GetRequest(string URI)
		{
			FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(URI);
			ftpWebRequest.Credentials = this.GetCredentials();
			ftpWebRequest.EnableSsl = this.EnableSSL;
			ftpWebRequest.KeepAlive = this.KeepAlive;
			ftpWebRequest.UsePassive = this.UsePassive;
			ftpWebRequest.Proxy = this.Proxy;
			return ftpWebRequest;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00016E70 File Offset: 0x00015070
		private string GetEscapedPath(string path)
		{
			string[] array = path.Split(new char[]
			{
				'/'
			});
			string text = "";
			foreach (string text2 in array)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + "/" + Uri.EscapeDataString(text2);
				}
			}
			return text;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00016EE4 File Offset: 0x000150E4
		private ICredentials GetCredentials()
		{
			if (this._credentials == null)
			{
				this._credentials = new NetworkCredential(this.Username, this.Password);
			}
			return this._credentials;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00016F24 File Offset: 0x00015124
		private string GetFullPath(string file)
		{
			string result;
			if (file.Contains("/"))
			{
				result = this.AdjustDir(file);
			}
			else
			{
				result = this.CurrentDirectory + file;
			}
			return result;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00016F60 File Offset: 0x00015160
		private string AdjustDir(string path)
		{
			return (path.StartsWith("/") ? "" : "/").ToString() + path;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00016F98 File Offset: 0x00015198
		private string GetDirectory(string directory)
		{
			string result;
			if (directory == "")
			{
				result = this.Hostname + this.CurrentDirectory;
				this._lastDirectory = this.CurrentDirectory;
			}
			else
			{
				if (!directory.StartsWith("/"))
				{
					throw new ApplicationException("Directory should start with /");
				}
				result = this.Hostname + directory;
				this._lastDirectory = directory;
			}
			return result;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00017010 File Offset: 0x00015210
		private string GetStringResponse(FtpWebRequest ftp)
		{
			string result = "";
			using (FtpWebResponse ftpWebResponse = (FtpWebResponse)ftp.GetResponse())
			{
				long contentLength = ftpWebResponse.ContentLength;
				using (Stream responseStream = ftpWebResponse.GetResponseStream())
				{
					using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
					{
						result = streamReader.ReadToEnd();
						streamReader.Close();
					}
					responseStream.Close();
				}
				ftpWebResponse.Close();
			}
			return result;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x000170E0 File Offset: 0x000152E0
		private long GetSize(FtpWebRequest ftp)
		{
			long contentLength;
			using (FtpWebResponse ftpWebResponse = (FtpWebResponse)ftp.GetResponse())
			{
				contentLength = ftpWebResponse.ContentLength;
				ftpWebResponse.Close();
			}
			return contentLength;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00017134 File Offset: 0x00015334
		private DateTime GetLastModified(FtpWebRequest ftp)
		{
			DateTime lastModified;
			using (FtpWebResponse ftpWebResponse = (FtpWebResponse)ftp.GetResponse())
			{
				lastModified = ftpWebResponse.LastModified;
				ftpWebResponse.Close();
			}
			return lastModified;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00017188 File Offset: 0x00015388
		// (set) Token: 0x06000283 RID: 643 RVA: 0x000171CC File Offset: 0x000153CC
		public string Hostname
		{
			get
			{
				string result;
				if (this._hostname.StartsWith("ftp://"))
				{
					result = this._hostname;
				}
				else
				{
					result = "ftp://" + this._hostname;
				}
				return result;
			}
			set
			{
				this._hostname = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000284 RID: 644 RVA: 0x000171D8 File Offset: 0x000153D8
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00017209 File Offset: 0x00015409
		public string Username
		{
			get
			{
				return (this._username == "") ? "anonymous" : this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00017214 File Offset: 0x00015414
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0001722C File Offset: 0x0001542C
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this._password = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00017238 File Offset: 0x00015438
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00017278 File Offset: 0x00015478
		public string CurrentDirectory
		{
			get
			{
				return this._currentDirectory + (this._currentDirectory.EndsWith("/") ? "" : "/").ToString();
			}
			set
			{
				if (!value.StartsWith("/"))
				{
					throw new ApplicationException("Directory should start with /");
				}
				this._currentDirectory = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000172A8 File Offset: 0x000154A8
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000172C0 File Offset: 0x000154C0
		public bool EnableSSL
		{
			get
			{
				return this._enableSSL;
			}
			set
			{
				this._enableSSL = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000172CC File Offset: 0x000154CC
		// (set) Token: 0x0600028D RID: 653 RVA: 0x000172E4 File Offset: 0x000154E4
		public bool KeepAlive
		{
			get
			{
				return this._keepAlive;
			}
			set
			{
				this._keepAlive = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600028E RID: 654 RVA: 0x000172F0 File Offset: 0x000154F0
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00017308 File Offset: 0x00015508
		public bool UsePassive
		{
			get
			{
				return this._usePassive;
			}
			set
			{
				this._usePassive = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00017314 File Offset: 0x00015514
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001732C File Offset: 0x0001552C
		public IWebProxy Proxy
		{
			get
			{
				return this._proxy;
			}
			set
			{
				this._proxy = value;
			}
		}

		// Token: 0x04000137 RID: 311
		private NetworkCredential _credentials = null;

		// Token: 0x04000138 RID: 312
		private string _lastDirectory = "";

		// Token: 0x04000139 RID: 313
		private string _hostname;

		// Token: 0x0400013A RID: 314
		private string _username;

		// Token: 0x0400013B RID: 315
		private string _password;

		// Token: 0x0400013C RID: 316
		private string _currentDirectory = "/";

		// Token: 0x0400013D RID: 317
		private bool _enableSSL = false;

		// Token: 0x0400013E RID: 318
		private bool _keepAlive = false;

		// Token: 0x0400013F RID: 319
		private bool _usePassive;

		// Token: 0x04000140 RID: 320
		private IWebProxy _proxy = null;
	}
}
