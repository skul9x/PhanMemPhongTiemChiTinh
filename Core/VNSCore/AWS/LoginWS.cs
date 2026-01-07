using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using VNSCore.Properties;

namespace VNSCore.AWS
{
	// Token: 0x02000019 RID: 25
	[WebServiceBinding(Name = "LoginWSSoap", Namespace = "http://tempuri.org/")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	public class LoginWS : SoapHttpClientProtocol
	{
		// Token: 0x060000EC RID: 236 RVA: 0x0000FB98 File Offset: 0x0000DD98
		public LoginWS()
		{
			this.Url = Settings.Default.Core_AWS_LoginWS;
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000FC08 File Offset: 0x0000DE08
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000FC50 File Offset: 0x0000DE50
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000FC68 File Offset: 0x0000DE68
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

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000F1 RID: 241 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		// (remove) Token: 0x060000F2 RID: 242 RVA: 0x0000FCB8 File Offset: 0x0000DEB8
		public event GetConnectionStringCompletedEventHandler GetConnectionStringCompleted;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000F3 RID: 243 RVA: 0x0000FCF4 File Offset: 0x0000DEF4
		// (remove) Token: 0x060000F4 RID: 244 RVA: 0x0000FD30 File Offset: 0x0000DF30
		public event IsValidLicenseCompletedEventHandler IsValidLicenseCompleted;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000F5 RID: 245 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		// (remove) Token: 0x060000F6 RID: 246 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
		public event IsValidLicenseTypeCompletedEventHandler IsValidLicenseTypeCompleted;

		// Token: 0x060000F7 RID: 247 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		[SoapDocumentMethod("http://tempuri.org/GetConnectionString", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetConnectionString(ref string dataBaseServer, ref string dataBaseName, ref string uid, ref string pwd, string ipAddress)
		{
			object[] array = base.Invoke("GetConnectionString", new object[]
			{
				dataBaseServer,
				dataBaseName,
				uid,
				pwd,
				ipAddress
			});
			dataBaseServer = (string)array[1];
			dataBaseName = (string)array[2];
			uid = (string)array[3];
			pwd = (string)array[4];
			return (string)array[0];
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000FE55 File Offset: 0x0000E055
		public void GetConnectionStringAsync(string dataBaseServer, string dataBaseName, string uid, string pwd, string ipAddress)
		{
			this.GetConnectionStringAsync(dataBaseServer, dataBaseName, uid, pwd, ipAddress, null);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000FE68 File Offset: 0x0000E068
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

		// Token: 0x060000FA RID: 250 RVA: 0x0000FECC File Offset: 0x0000E0CC
		private void OnGetConnectionStringOperationCompleted(object arg)
		{
			if (this.GetConnectionStringCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetConnectionStringCompleted(this, new GetConnectionStringCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000FF1C File Offset: 0x0000E11C
		[SoapDocumentMethod("http://tempuri.org/IsValidLicense", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool IsValidLicense()
		{
			object[] array = base.Invoke("IsValidLicense", new object[0]);
			return (bool)array[0];
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000FF48 File Offset: 0x0000E148
		public void IsValidLicenseAsync()
		{
			this.IsValidLicenseAsync(null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000FF54 File Offset: 0x0000E154
		public void IsValidLicenseAsync(object userState)
		{
			if (this.IsValidLicenseOperationCompleted == null)
			{
				this.IsValidLicenseOperationCompleted = new SendOrPostCallback(this.OnIsValidLicenseOperationCompleted);
			}
			base.InvokeAsync("IsValidLicense", new object[0], this.IsValidLicenseOperationCompleted, userState);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
		private void OnIsValidLicenseOperationCompleted(object arg)
		{
			if (this.IsValidLicenseCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.IsValidLicenseCompleted(this, new IsValidLicenseCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
		[SoapDocumentMethod("http://tempuri.org/IsValidLicenseType", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool IsValidLicenseType()
		{
			object[] array = base.Invoke("IsValidLicenseType", new object[0]);
			return (bool)array[0];
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0001001C File Offset: 0x0000E21C
		public void IsValidLicenseTypeAsync()
		{
			this.IsValidLicenseTypeAsync(null);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00010028 File Offset: 0x0000E228
		public void IsValidLicenseTypeAsync(object userState)
		{
			if (this.IsValidLicenseTypeOperationCompleted == null)
			{
				this.IsValidLicenseTypeOperationCompleted = new SendOrPostCallback(this.OnIsValidLicenseTypeOperationCompleted);
			}
			base.InvokeAsync("IsValidLicenseType", new object[0], this.IsValidLicenseTypeOperationCompleted, userState);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00010074 File Offset: 0x0000E274
		private void OnIsValidLicenseTypeOperationCompleted(object arg)
		{
			if (this.IsValidLicenseTypeCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.IsValidLicenseTypeCompleted(this, new IsValidLicenseTypeCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000100C2 File Offset: 0x0000E2C2
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000100D0 File Offset: 0x0000E2D0
		private bool IsLocalFileSystemWebService(string url)
		{
			bool result;
			if (url == null || url == string.Empty)
			{
				result = false;
			}
			else
			{
				Uri uri = new Uri(url);
				result = (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0);
			}
			return result;
		}

		// Token: 0x040000AC RID: 172
		private SendOrPostCallback GetConnectionStringOperationCompleted;

		// Token: 0x040000AD RID: 173
		private SendOrPostCallback IsValidLicenseOperationCompleted;

		// Token: 0x040000AE RID: 174
		private SendOrPostCallback IsValidLicenseTypeOperationCompleted;

		// Token: 0x040000AF RID: 175
		private bool useDefaultCredentialsSetExplicitly;
	}
}
