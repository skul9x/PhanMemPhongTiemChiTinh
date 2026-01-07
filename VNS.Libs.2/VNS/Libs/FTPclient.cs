using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace VNS.Libs
{
	// Token: 0x0200009B RID: 155
	public class FTPclient
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x00022248 File Offset: 0x00020448
		public FTPclient()
		{
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00022288 File Offset: 0x00020488
		public FTPclient(string Hostname)
		{
			this._hostname = Hostname;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000222D8 File Offset: 0x000204D8
		public FTPclient(string Hostname, string Username, string Password)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00022338 File Offset: 0x00020538
		public FTPclient(string Hostname, string Username, string Password, bool KeepAlive)
		{
			this._hostname = Hostname;
			this._username = Username;
			this._password = Password;
			this._keepAlive = KeepAlive;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000223A0 File Offset: 0x000205A0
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

		// Token: 0x06000675 RID: 1653 RVA: 0x00022424 File Offset: 0x00020624
		public FTPdirectory ListDirectoryDetail()
		{
			return this.ListDirectoryDetail("", false);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00022444 File Offset: 0x00020644
		public FTPdirectory ListDirectoryDetail(string directory)
		{
			return this.ListDirectoryDetail(directory, false);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00022460 File Offset: 0x00020660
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

		// Token: 0x06000678 RID: 1656 RVA: 0x00022530 File Offset: 0x00020730
		public bool Upload(string localFilename, string targetFilename)
		{
			if (!File.Exists(localFilename))
			{
				throw new ApplicationException("File " + localFilename + " not found");
			}
			FileInfo fi = new FileInfo(localFilename);
			return this.Upload(fi, targetFilename);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00022574 File Offset: 0x00020774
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

		// Token: 0x0600067A RID: 1658 RVA: 0x0002260C File Offset: 0x0002080C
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

		// Token: 0x0600067B RID: 1659 RVA: 0x00022734 File Offset: 0x00020934
		public bool Download(string sourceFilename, string localFilename, bool PermitOverwrite)
		{
			FileInfo targetFI = new FileInfo(localFilename);
			return this.Download(sourceFilename, targetFI, PermitOverwrite);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00022758 File Offset: 0x00020958
		public bool Download(FTPfileInfo file, string localFilename, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFilename, PermitOverwrite);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00022778 File Offset: 0x00020978
		public bool Download(FTPfileInfo file, FileInfo localFI, bool PermitOverwrite)
		{
			return this.Download(file.FullName, localFI, PermitOverwrite);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00022798 File Offset: 0x00020998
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

		// Token: 0x0600067F RID: 1663 RVA: 0x0002291C File Offset: 0x00020B1C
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

		// Token: 0x06000680 RID: 1664 RVA: 0x00022970 File Offset: 0x00020B70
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

		// Token: 0x06000681 RID: 1665 RVA: 0x000229CC File Offset: 0x00020BCC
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

		// Token: 0x06000682 RID: 1666 RVA: 0x00022A28 File Offset: 0x00020C28
		public long GetFileSize(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "SIZE";
			string stringResponse = this.GetStringResponse(request);
			return this.GetSize(request);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00022A68 File Offset: 0x00020C68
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

		// Token: 0x06000684 RID: 1668 RVA: 0x00022B3C File Offset: 0x00020D3C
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

		// Token: 0x06000685 RID: 1669 RVA: 0x00022B90 File Offset: 0x00020D90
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

		// Token: 0x06000686 RID: 1670 RVA: 0x00022BE4 File Offset: 0x00020DE4
		public DateTime GetDateTimestamp(FTPfileInfo file)
		{
			DateTime dateTimestamp = this.GetDateTimestamp(file.Filename);
			file.FileDateTime = dateTimestamp;
			return dateTimestamp;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00022C0C File Offset: 0x00020E0C
		public DateTime GetDateTimestamp(string filename)
		{
			string uri = this.CreateURI(filename);
			FtpWebRequest request = this.GetRequest(uri);
			request.Method = "MDTM";
			return this.GetLastModified(request);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00022C44 File Offset: 0x00020E44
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

		// Token: 0x06000689 RID: 1673 RVA: 0x00022C98 File Offset: 0x00020E98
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

		// Token: 0x0600068A RID: 1674 RVA: 0x00022CF8 File Offset: 0x00020EF8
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

		// Token: 0x0600068B RID: 1675 RVA: 0x00022D6C File Offset: 0x00020F6C
		private ICredentials GetCredentials()
		{
			if (this._credentials == null)
			{
				this._credentials = new NetworkCredential(this.Username, this.Password);
			}
			return this._credentials;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00022DAC File Offset: 0x00020FAC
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

		// Token: 0x0600068D RID: 1677 RVA: 0x00022DE8 File Offset: 0x00020FE8
		private string AdjustDir(string path)
		{
			return (path.StartsWith("/") ? "" : "/").ToString() + path;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00022E20 File Offset: 0x00021020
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

		// Token: 0x0600068F RID: 1679 RVA: 0x00022E98 File Offset: 0x00021098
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

		// Token: 0x06000690 RID: 1680 RVA: 0x00022F68 File Offset: 0x00021168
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

		// Token: 0x06000691 RID: 1681 RVA: 0x00022FBC File Offset: 0x000211BC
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00023010 File Offset: 0x00021210
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x00023054 File Offset: 0x00021254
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00023060 File Offset: 0x00021260
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00023092 File Offset: 0x00021292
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0002309C File Offset: 0x0002129C
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x000230B4 File Offset: 0x000212B4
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

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000230C0 File Offset: 0x000212C0
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00023104 File Offset: 0x00021304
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

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00023134 File Offset: 0x00021334
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0002314C File Offset: 0x0002134C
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

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00023158 File Offset: 0x00021358
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00023170 File Offset: 0x00021370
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

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0002317C File Offset: 0x0002137C
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x00023194 File Offset: 0x00021394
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

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x000231A0 File Offset: 0x000213A0
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x000231B8 File Offset: 0x000213B8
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

		// Token: 0x04000374 RID: 884
		private NetworkCredential _credentials = null;

		// Token: 0x04000375 RID: 885
		private string _lastDirectory = "";

		// Token: 0x04000376 RID: 886
		private string _hostname;

		// Token: 0x04000377 RID: 887
		private string _username;

		// Token: 0x04000378 RID: 888
		private string _password;

		// Token: 0x04000379 RID: 889
		private string _currentDirectory = "/";

		// Token: 0x0400037A RID: 890
		private bool _enableSSL = false;

		// Token: 0x0400037B RID: 891
		private bool _keepAlive = false;

		// Token: 0x0400037C RID: 892
		private bool _usePassive;

		// Token: 0x0400037D RID: 893
		private IWebProxy _proxy = null;
	}
}
