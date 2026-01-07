using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x02000002 RID: 2
	public class CreateRequest
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static string WebRequest(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
			httpWebRequest.ContentType = pzContentType;
			httpWebRequest.Method = pzMethod;
			httpWebRequest.Headers.Add("Authorization", "Basic " + pzAuthorization);
			httpWebRequest.Proxy = new WebProxy();
			if (!string.IsNullOrEmpty(pzData))
			{
				using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
				{
					streamWriter.Write(pzData);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			CreateRequest.InitiateSslTrust();
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string result = string.Empty;
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000216C File Offset: 0x0000036C
		public static void InitiateSslTrust()
		{
			try
			{
				ServicePointManager.ServerCertificateValidationCallback = ((object param0, X509Certificate param1, X509Chain param2, SslPolicyErrors param3) => true);
			}
			catch (Exception ex)
			{
			}
		}
	}
}
