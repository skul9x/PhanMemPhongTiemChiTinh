using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using UpdateVer.Properties;

namespace UpdateVer.WS
{
	// Token: 0x02000007 RID: 7
	[WebServiceBinding(Name = "LoginWSSoap", Namespace = "http://tempuri.org/")]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DebuggerStepThrough]
	public class LoginWS : SoapHttpClientProtocol
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000382C File Offset: 0x00001A2C
		public LoginWS()
		{
			this.Url = Settings.Default.UpdateVer_WS_LoginWS;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
			}
			else
			{
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003884 File Offset: 0x00001A84
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000389C File Offset: 0x00001A9C
		public new string Url
		{
			get
			{
				return base.Url;
			}
			set
			{
				if (this.IsLocalFileSystemWebService(base.Url) && !this.useDefaultCredentialsSetExplicitly && !this.IsLocalFileSystemWebService(value))
				{
					base.UseDefaultCredentials = false;
				}
				base.Url = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000038E4 File Offset: 0x00001AE4
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000038FC File Offset: 0x00001AFC
		public new bool UseDefaultCredentials
		{
			get
			{
				return base.UseDefaultCredentials;
			}
			set
			{
				base.UseDefaultCredentials = value;
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000040 RID: 64 RVA: 0x00003910 File Offset: 0x00001B10
		// (remove) Token: 0x06000041 RID: 65 RVA: 0x0000394C File Offset: 0x00001B4C
		public event GetConnectionStringCompletedEventHandler GetConnectionStringCompleted;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000042 RID: 66 RVA: 0x00003988 File Offset: 0x00001B88
		// (remove) Token: 0x06000043 RID: 67 RVA: 0x000039C4 File Offset: 0x00001BC4
		public event IsValidLicenseCompletedEventHandler IsValidLicenseCompleted;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000044 RID: 68 RVA: 0x00003A00 File Offset: 0x00001C00
		// (remove) Token: 0x06000045 RID: 69 RVA: 0x00003A3C File Offset: 0x00001C3C
		public event IsValidLicenseTypeCompletedEventHandler IsValidLicenseTypeCompleted;

		// Token: 0x06000046 RID: 70 RVA: 0x00003A78 File Offset: 0x00001C78
		[SoapDocumentMethod("http://tempuri.org/GetConnectionString", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetConnectionString(ref string dataBaseServer, ref string dataBaseName, ref string uid, ref string pwd, string ipAddress)
		{
			object[] results = base.Invoke("GetConnectionString", new object[]
			{
				dataBaseServer,
				dataBaseName,
				uid,
				pwd,
				ipAddress
			});
			dataBaseServer = (string)results[1];
			dataBaseName = (string)results[2];
			uid = (string)results[3];
			pwd = (string)results[4];
			return (string)results[0];
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003AE9 File Offset: 0x00001CE9
		public void GetConnectionStringAsync(string dataBaseServer, string dataBaseName, string uid, string pwd, string ipAddress)
		{
			this.GetConnectionStringAsync(dataBaseServer, dataBaseName, uid, pwd, ipAddress, null);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003AFC File Offset: 0x00001CFC
		public void GetConnectionStringAsync(string dataBaseServer, string dataBaseName, string uid, string pwd, string ipAddress, object userState)
		{
			if (this.GetConnectionStringOperationCompleted == null)
			{
				this.GetConnectionStringOperationCompleted = new SendOrPostCallback(this.OnGetConnectionStringOperationCompleted);
			}
			base.InvokeAsync("GetConnectionString", new object[]
			{
				dataBaseServer,
				dataBaseName,
				uid,
				pwd,
				ipAddress
			}, this.GetConnectionStringOperationCompleted, userState);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003B60 File Offset: 0x00001D60
		private void OnGetConnectionStringOperationCompleted(object arg)
		{
			if (this.GetConnectionStringCompleted != null)
			{
				InvokeCompletedEventArgs invokeArgs = (InvokeCompletedEventArgs)arg;
				this.GetConnectionStringCompleted(this, new GetConnectionStringCompletedEventArgs(invokeArgs.Results, invokeArgs.Error, invokeArgs.Cancelled, invokeArgs.UserState));
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003BB0 File Offset: 0x00001DB0
		[SoapDocumentMethod("http://tempuri.org/IsValidLicense", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool IsValidLicense()
		{
			object[] results = base.Invoke("IsValidLicense", new object[0]);
			return (bool)results[0];
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003BDC File Offset: 0x00001DDC
		public void IsValidLicenseAsync()
		{
			this.IsValidLicenseAsync(null);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003BE8 File Offset: 0x00001DE8
		public void IsValidLicenseAsync(object userState)
		{
			if (this.IsValidLicenseOperationCompleted == null)
			{
				this.IsValidLicenseOperationCompleted = new SendOrPostCallback(this.OnIsValidLicenseOperationCompleted);
			}
			base.InvokeAsync("IsValidLicense", new object[0], this.IsValidLicenseOperationCompleted, userState);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003C34 File Offset: 0x00001E34
		private void OnIsValidLicenseOperationCompleted(object arg)
		{
			if (this.IsValidLicenseCompleted != null)
			{
				InvokeCompletedEventArgs invokeArgs = (InvokeCompletedEventArgs)arg;
				this.IsValidLicenseCompleted(this, new IsValidLicenseCompletedEventArgs(invokeArgs.Results, invokeArgs.Error, invokeArgs.Cancelled, invokeArgs.UserState));
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003C84 File Offset: 0x00001E84
		[SoapDocumentMethod("http://tempuri.org/IsValidLicenseType", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool IsValidLicenseType()
		{
			object[] results = base.Invoke("IsValidLicenseType", new object[0]);
			return (bool)results[0];
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003CB0 File Offset: 0x00001EB0
		public void IsValidLicenseTypeAsync()
		{
			this.IsValidLicenseTypeAsync(null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003CBC File Offset: 0x00001EBC
		public void IsValidLicenseTypeAsync(object userState)
		{
			if (this.IsValidLicenseTypeOperationCompleted == null)
			{
				this.IsValidLicenseTypeOperationCompleted = new SendOrPostCallback(this.OnIsValidLicenseTypeOperationCompleted);
			}
			base.InvokeAsync("IsValidLicenseType", new object[0], this.IsValidLicenseTypeOperationCompleted, userState);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003D08 File Offset: 0x00001F08
		private void OnIsValidLicenseTypeOperationCompleted(object arg)
		{
			if (this.IsValidLicenseTypeCompleted != null)
			{
				InvokeCompletedEventArgs invokeArgs = (InvokeCompletedEventArgs)arg;
				this.IsValidLicenseTypeCompleted(this, new IsValidLicenseTypeCompletedEventArgs(invokeArgs.Results, invokeArgs.Error, invokeArgs.Cancelled, invokeArgs.UserState));
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003D56 File Offset: 0x00001F56
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003D64 File Offset: 0x00001F64
		private bool IsLocalFileSystemWebService(string url)
		{
			bool result;
			if (url == null || url == string.Empty)
			{
				result = false;
			}
			else
			{
				Uri wsUri = new Uri(url);
				result = (wsUri.Port >= 1024 && string.Compare(wsUri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0);
			}
			return result;
		}

		// Token: 0x04000019 RID: 25
		private SendOrPostCallback GetConnectionStringOperationCompleted;

		// Token: 0x0400001A RID: 26
		private SendOrPostCallback IsValidLicenseOperationCompleted;

		// Token: 0x0400001B RID: 27
		private SendOrPostCallback IsValidLicenseTypeOperationCompleted;

		// Token: 0x0400001C RID: 28
		private bool useDefaultCredentialsSetExplicitly;
	}
}
