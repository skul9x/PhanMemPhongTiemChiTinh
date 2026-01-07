using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200004E RID: 78
	public class FTPclient
	{
		// Token: 0x060002CB RID: 715 RVA: 0x00018FC1 File Offset: 0x000171C1
		public FTPclient()
		{
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00019000 File Offset: 0x00017200
		public FTPclient(string Hostname)
		{
			this._hostname = Hostname;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00019050 File Offset: 0x00017250
		public FTPclient(string Hostname, string Username, string Password)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000190B0 File Offset: 0x000172B0
		public FTPclient(string Hostname, string Username, string Password, bool KeepAlive)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
			this._keepAlive = KeepAlive;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00019118 File Offset: 0x00017318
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

		// Token: 0x060002D0 RID: 720 RVA: 0x0001919C File Offset: 0x0001739C
		public FTPdirectory ListDirectoryDetail()
		{
			return this.ListDirectoryDetail("", false);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000191BC File Offset: 0x000173BC
		public FTPdirectory ListDirectoryDetail(string directory)
		{
			return this.ListDirectoryDetail(directory, false);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000191D8 File Offset: 0x000173D8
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

		// Token: 0x060002D3 RID: 723 RVA: 0x000192A8 File Offset: 0x000174A8
		public bool Upload(string localFilename, string targetFilename)
		{
			if (!File.Exists(localFilename))
			{
				throw new ApplicationException("File " + localFilename + " not found");
			}
			FileInfo fi = new FileInfo(localFilename);
			return this.Upload(fi, targetFilename);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000192EC File Offset: 0x000174EC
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

		// Token: 0x060002D5 RID: 725 RVA: 0x00019384 File Offset: 0x00017584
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

		// Token: 0x060002D6 RID: 726 RVA: 0x000194AC File Offset: 0x000176AC
		public bool Download(string sourceFilename, string localFilename, bool PermitOverwrite)
		{
			FileInfo targetFI = new FileInfo(localFilename);
			return this.Download(sourceFilename, targetFI, PermitOverwrite);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000194D0 File Offset: 0x000176D0
		public bool Download(FTPfileInfo file, string localFilename, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFilename, PermitOverwrite);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000194F0 File Offset: 0x000176F0
		public bool Download(FTPfileInfo file, FileInfo localFI, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFI, PermitOverwrite);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00019510 File Offset: 0x00017710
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

		// Token: 0x060002DA RID: 730 RVA: 0x00019694 File Offset: 0x00017894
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

		// Token: 0x060002DB RID: 731 RVA: 0x000196E8 File Offset: 0x000178E8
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

		// Token: 0x060002DC RID: 732 RVA: 0x00019744 File Offset: 0x00017944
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

		// Token: 0x060002DD RID: 733 RVA: 0x000197A0 File Offset: 0x000179A0
		public long GetFileSize(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "SIZE";
			string stringResponse = this.GetStringResponse(request);
			return this.GetSize(request);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000197E0 File Offset: 0x000179E0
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

		// Token: 0x060002DF RID: 735 RVA: 0x000198B4 File Offset: 0x00017AB4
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

		// Token: 0x060002E0 RID: 736 RVA: 0x00019908 File Offset: 0x00017B08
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

		// Token: 0x060002E1 RID: 737 RVA: 0x0001995C File Offset: 0x00017B5C
		public DateTime GetDateTimestamp(FTPfileInfo file)
		{
			DateTime dateTimestamp = this.GetDateTimestamp(file.Filename);
			file.FileDateTime = dateTimestamp;
			return dateTimestamp;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00019984 File Offset: 0x00017B84
		public DateTime GetDateTimestamp(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "MDTM";
			return this.GetLastModified(request);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000199BC File Offset: 0x00017BBC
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

		// Token: 0x060002E4 RID: 740 RVA: 0x00019A10 File Offset: 0x00017C10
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

		// Token: 0x060002E5 RID: 741 RVA: 0x00019A70 File Offset: 0x00017C70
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

		// Token: 0x060002E6 RID: 742 RVA: 0x00019AE4 File Offset: 0x00017CE4
		private ICredentials GetCredentials()
		{
			if (this._credentials == null)
			{
				this._credentials = new NetworkCredential(this.Username, this.Password);
			}
			return this._credentials;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00019B24 File Offset: 0x00017D24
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

		// Token: 0x060002E8 RID: 744 RVA: 0x00019B60 File Offset: 0x00017D60
		private string AdjustDir(string path)
		{
			return (path.StartsWith("/") ? "" : "/").ToString() + path;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00019B98 File Offset: 0x00017D98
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

		// Token: 0x060002EA RID: 746 RVA: 0x00019C10 File Offset: 0x00017E10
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

		// Token: 0x060002EB RID: 747 RVA: 0x00019CE0 File Offset: 0x00017EE0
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

		// Token: 0x060002EC RID: 748 RVA: 0x00019D34 File Offset: 0x00017F34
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00019D88 File Offset: 0x00017F88
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00019DCC File Offset: 0x00017FCC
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00019DD8 File Offset: 0x00017FD8
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00019E0A File Offset: 0x0001800A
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00019E14 File Offset: 0x00018014
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00019E2C File Offset: 0x0001802C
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00019E38 File Offset: 0x00018038
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00019E7C File Offset: 0x0001807C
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00019EAC File Offset: 0x000180AC
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00019EC4 File Offset: 0x000180C4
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00019ED0 File Offset: 0x000180D0
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00019EE8 File Offset: 0x000180E8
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00019EF4 File Offset: 0x000180F4
		// (set) Token: 0x060002FA RID: 762 RVA: 0x00019F0C File Offset: 0x0001810C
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00019F18 File Offset: 0x00018118
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00019F30 File Offset: 0x00018130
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

		// Token: 0x04000147 RID: 327
		private NetworkCredential _credentials = null;

		// Token: 0x04000148 RID: 328
		private string _lastDirectory = "";

		// Token: 0x04000149 RID: 329
		private string _hostname;

		// Token: 0x0400014A RID: 330
		private string _username;

		// Token: 0x0400014B RID: 331
		private string _password;

		// Token: 0x0400014C RID: 332
		private string _currentDirectory = "/";

		// Token: 0x0400014D RID: 333
		private bool _enableSSL = false;

		// Token: 0x0400014E RID: 334
		private bool _keepAlive = false;

		// Token: 0x0400014F RID: 335
		private bool _usePassive;

		// Token: 0x04000150 RID: 336
		private IWebProxy _proxy = null;
	}
}
