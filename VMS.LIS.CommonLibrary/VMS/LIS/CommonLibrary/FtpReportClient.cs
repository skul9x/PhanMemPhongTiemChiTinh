using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000052 RID: 82
	public class FtpReportClient
	{
		// Token: 0x06000311 RID: 785 RVA: 0x0001A4D8 File Offset: 0x000186D8
		public FtpReportClient()
		{
			this.FTPAddress = string.Format("ftp://{0}", GlobalVariables.ServerName);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0001A540 File Offset: 0x00018740
		public void LoadReport(string filename)
		{
			this.downloadedData = new byte[0];
			try
			{
				Application.DoEvents();
				FtpWebRequest ftpWebRequest = WebRequest.Create(this.FTPAddress + "/" + filename) as FtpWebRequest;
				Application.DoEvents();
				ftpWebRequest.Method = "SIZE";
				ftpWebRequest.Credentials = new NetworkCredential(this.username, this.password);
				ftpWebRequest.UsePassive = true;
				ftpWebRequest.UseBinary = true;
				ftpWebRequest.KeepAlive = true;
				int num = (int)ftpWebRequest.GetResponse().ContentLength;
				Application.DoEvents();
				ftpWebRequest = (WebRequest.Create(this.FTPAddress + "/" + filename) as FtpWebRequest);
				ftpWebRequest.Method = "RETR";
				ftpWebRequest.Credentials = new NetworkCredential(this.username, this.password);
				ftpWebRequest.UsePassive = true;
				ftpWebRequest.UseBinary = true;
				ftpWebRequest.KeepAlive = false;
				FtpWebResponse ftpWebResponse = ftpWebRequest.GetResponse() as FtpWebResponse;
				Stream responseStream = ftpWebResponse.GetResponseStream();
				MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[1024];
				for (;;)
				{
					Application.DoEvents();
					int num2 = responseStream.Read(array, 0, array.Length);
					if (num2 == 0)
					{
						break;
					}
					memoryStream.Write(array, 0, num2);
				}
				Application.DoEvents();
				this.downloadedData = memoryStream.ToArray();
				Application.DoEvents();
				this.savepath = string.Format("{0}{1}", this.savepath, filename);
				FileStream fileStream = new FileStream(this.savepath, FileMode.Create);
				fileStream.Write(this.downloadedData, 0, this.downloadedData.Length);
				fileStream.Close();
				responseStream.Close();
				memoryStream.Close();
				ftpWebResponse.Close();
			}
			catch (Exception)
			{
				if (GlobalVariables.IsAdmin)
				{
					MessageBox.Show("There was an error connecting to the FTP Server.");
				}
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0001A744 File Offset: 0x00018944
		public List<string> getFileList()
		{
			List<string> list = new List<string>();
			try
			{
				Application.DoEvents();
				FtpWebRequest ftpWebRequest = WebRequest.Create(this.FTPAddress) as FtpWebRequest;
				ftpWebRequest.Method = "NLST";
				ftpWebRequest.Credentials = new NetworkCredential(this.username, this.password);
				ftpWebRequest.UsePassive = true;
				ftpWebRequest.UseBinary = true;
				ftpWebRequest.KeepAlive = false;
				Application.DoEvents();
				FtpWebResponse ftpWebResponse = ftpWebRequest.GetResponse() as FtpWebResponse;
				Stream responseStream = ftpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream);
				while (!streamReader.EndOfStream)
				{
					Application.DoEvents();
					list.Add(streamReader.ReadLine());
				}
				streamReader.Close();
				responseStream.Close();
				ftpWebResponse.Close();
			}
			catch (Exception)
			{
				MessageBox.Show("There was an error connecting to the FTP Server");
			}
			this.username = string.Empty;
			this.password = string.Empty;
			return list;
		}

		// Token: 0x0400015C RID: 348
		private byte[] downloadedData;

		// Token: 0x0400015D RID: 349
		private string sourceReport;

		// Token: 0x0400015E RID: 350
		private string FTPAddress = "ftp://127.0.0.1";

		// Token: 0x0400015F RID: 351
		private string username = "report";

		// Token: 0x04000160 RID: 352
		private string password = "report";

		// Token: 0x04000161 RID: 353
		public string savepath = AppDomain.CurrentDomain.BaseDirectory + "Report\\";
	}
}
