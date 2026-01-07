using System;
using System.IdentityModel.Selectors;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Web.Http.SelfHost.Channels;
using System.Web.Http.SelfHost.Properties;
using System.Web.Http.SelfHost.ServiceModel;

namespace System.Web.Http.SelfHost
{
	/// <summary>Contains the configuration class for HTTP Services.</summary>
	// Token: 0x02000023 RID: 35
	public class HttpSelfHostConfiguration : HttpConfiguration
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.HttpSelfHostConfiguration" /> class.</summary>
		/// <param name="baseAddress">The base address in a form of string.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x00005FC8 File Offset: 0x000041C8
		public HttpSelfHostConfiguration(string baseAddress) : this(HttpSelfHostConfiguration.CreateBaseAddress(baseAddress))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.HttpSelfHostConfiguration" /> class.</summary>
		/// <param name="baseAddress">The base address in a URI form.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x00005FD8 File Offset: 0x000041D8
		public HttpSelfHostConfiguration(Uri baseAddress) : base(new HttpRouteCollection(HttpSelfHostConfiguration.ValidateBaseAddress(baseAddress).AbsolutePath))
		{
			this._baseAddress = HttpSelfHostConfiguration.ValidateBaseAddress(baseAddress);
			this._maxConcurrentRequests = HttpSelfHostConfiguration.MultiplyByProcessorCount(100);
			this._maxBufferSize = 65536;
			this._maxReceivedMessageSize = 65536L;
		}

		/// <summary>Gets the base HTTP address.</summary>
		/// <returns>The <see cref="T:System.Uri" /> object that represents the base HTTP address.</returns>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00006063 File Offset: 0x00004263
		public Uri BaseAddress
		{
			get
			{
				return this._baseAddress;
			}
		}

		/// <summary>Gets or sets the upper limit of concurrent <see cref="T:System.Net.Http.HttpRequestMessage" /> instances  that can be processed at any given time. The default is 100 times the number of CPU cores.</summary>
		/// <returns>The upper limit of concurrent <see cref="T:System.Net.Http.HttpRequestMessage" /> instances  that can be processed at any given time.</returns>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000606B File Offset: 0x0000426B
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00006073 File Offset: 0x00004273
		public int MaxConcurrentRequests
		{
			get
			{
				return this._maxConcurrentRequests;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._maxConcurrentRequests = value;
			}
		}

		/// <summary>Gets or sets the transfer mode.</summary>
		/// <returns>One of the enumeration values of the <see cref="T:System.ServiceModel.TransferMode" /> enumeration .</returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006097 File Offset: 0x00004297
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000609F File Offset: 0x0000429F
		public TransferMode TransferMode
		{
			get
			{
				return this._transferMode;
			}
			set
			{
				TransferModeHelper.Validate(value);
				this._transferMode = value;
			}
		}

		/// <summary>Gets a value that specifies how the host name should be used in URI comparisons when dispatching an incoming message. </summary>
		/// <returns>One of the values of the <see cref="T:System.ServiceModel.HostNameComparisonMode" /> enumeration.</returns>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000060AE File Offset: 0x000042AE
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000060B6 File Offset: 0x000042B6
		public HostNameComparisonMode HostNameComparisonMode
		{
			get
			{
				return this._hostNameComparisonMode;
			}
			set
			{
				HostNameComparisonModeHelper.Validate(value);
				this._hostNameComparisonMode = value;
			}
		}

		/// <summary>Gets or sets the maximum size of the buffer.</summary>
		/// <returns>The maximum size of the buffer.</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000060C8 File Offset: 0x000042C8
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00006104 File Offset: 0x00004304
		public int MaxBufferSize
		{
			get
			{
				if (this._maxBufferSizeIsInitialized || this.TransferMode != TransferMode.Buffered)
				{
					return this._maxBufferSize;
				}
				long maxReceivedMessageSize = this.MaxReceivedMessageSize;
				if (maxReceivedMessageSize > 2147483647L)
				{
					return int.MaxValue;
				}
				return (int)maxReceivedMessageSize;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._maxBufferSizeIsInitialized = true;
				this._maxBufferSize = value;
			}
		}

		/// <summary>Gets or sets the maximum size of the received message.</summary>
		/// <returns>The maximum size of the received message.</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000612F File Offset: 0x0000432F
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00006137 File Offset: 0x00004337
		public long MaxReceivedMessageSize
		{
			get
			{
				return this._maxReceivedMessageSize;
			}
			set
			{
				if (value < 1L)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._maxReceivedMessageSize = value;
			}
		}

		/// <summary>Gets or sets the receive timeout.</summary>
		/// <returns>The receive timeout.</returns>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000615C File Offset: 0x0000435C
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00006164 File Offset: 0x00004364
		public TimeSpan ReceiveTimeout
		{
			get
			{
				return this._receiveTimeout;
			}
			set
			{
				if (value < TimeSpan.Zero)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, TimeSpan.Zero);
				}
				this._receiveTimeout = value;
			}
		}

		/// <summary>Gets or sets the send timeout.</summary>
		/// <returns>The send timeout.</returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00006195 File Offset: 0x00004395
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000619D File Offset: 0x0000439D
		public TimeSpan SendTimeout
		{
			get
			{
				return this._sendTimeout;
			}
			set
			{
				if (value < TimeSpan.Zero)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, TimeSpan.Zero);
				}
				this._sendTimeout = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.IdentityModel.Selectors.UserNamePasswordValidator" /> that is used to validate the username and password sent over HTTP or HTTPS.</summary>
		/// <returns>The <see cref="T:System.IdentityModel.Selectors.UserNamePasswordValidator" /> that is used to validate the username and password sent over HTTP or HTTPS.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000061CE File Offset: 0x000043CE
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000061E0 File Offset: 0x000043E0
		public UserNamePasswordValidator UserNamePasswordValidator
		{
			get
			{
				return this._credentials.UserNameAuthentication.CustomUserNamePasswordValidator;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._clientCredentialType = HttpClientCredentialType.Basic;
				this._credentials.UserNameAuthentication.CustomUserNamePasswordValidator = value;
				this._credentials.UserNameAuthentication.UserNamePasswordValidationMode = UserNamePasswordValidationMode.Custom;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.IdentityModel.Selectors.X509CertificateValidator" />instance that will be used to validate the client certificate sent over HTTPS.</summary>
		/// <returns>The <see cref="T:System.IdentityModel.Selectors.X509CertificateValidator" />instance that will be used to validate the client certificate.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006214 File Offset: 0x00004414
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000622B File Offset: 0x0000442B
		public X509CertificateValidator X509CertificateValidator
		{
			get
			{
				return this._credentials.ClientCertificate.Authentication.CustomCertificateValidator;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._clientCredentialType = HttpClientCredentialType.Certificate;
				this._credentials.ClientCertificate.Authentication.CustomCertificateValidator = value;
				this._credentials.ClientCertificate.Authentication.CertificateValidationMode = X509CertificateValidationMode.Custom;
			}
		}

		/// <summary>Gets or sets the client credential type that the server expects.</summary>
		/// <returns>A <see cref="T:System.ServiceModel.HttpClientCredentialType" /> value that specifies the credential type.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006269 File Offset: 0x00004469
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00006271 File Offset: 0x00004471
		public HttpClientCredentialType ClientCredentialType
		{
			get
			{
				return this._clientCredentialType;
			}
			set
			{
				this._clientCredentialType = value;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000627A File Offset: 0x0000447A
		internal BindingParameterCollection ConfigureBinding(HttpBinding httpBinding)
		{
			return this.OnConfigureBinding(httpBinding);
		}

		/// <summary>Called to apply the configuration on the endpoint level.</summary>
		/// <returns>The <see cref="T:System.ServiceModel.Channels.BindingParameterCollection" /> to use when building the <see cref="T:System.ServiceModel.Channels.IChannelListener" /> or null if no binding parameters are present.</returns>
		/// <param name="httpBinding">The HTTP endpoint.</param>
		// Token: 0x0600016E RID: 366 RVA: 0x00006284 File Offset: 0x00004484
		protected virtual BindingParameterCollection OnConfigureBinding(HttpBinding httpBinding)
		{
			if (httpBinding == null)
			{
				throw Error.ArgumentNull("httpBinding");
			}
			if (this._clientCredentialType != HttpClientCredentialType.Basic && this._credentials.UserNameAuthentication.CustomUserNamePasswordValidator != null)
			{
				throw Error.InvalidOperation(SRResources.CannotUseOtherClientCredentialTypeWithUserNamePasswordValidator, new object[0]);
			}
			if (this._clientCredentialType != HttpClientCredentialType.Certificate && this._credentials.ClientCertificate.Authentication.CustomCertificateValidator != null)
			{
				throw Error.InvalidOperation(SRResources.CannotUseOtherClientCredentialTypeWithX509CertificateValidator, new object[0]);
			}
			httpBinding.MaxBufferSize = this.MaxBufferSize;
			httpBinding.MaxReceivedMessageSize = this.MaxReceivedMessageSize;
			httpBinding.TransferMode = this.TransferMode;
			httpBinding.HostNameComparisonMode = this.HostNameComparisonMode;
			httpBinding.ReceiveTimeout = this.ReceiveTimeout;
			httpBinding.SendTimeout = this.SendTimeout;
			if (this._baseAddress.Scheme == Uri.UriSchemeHttps)
			{
				httpBinding.Security = new HttpBindingSecurity
				{
					Mode = HttpBindingSecurityMode.Transport
				};
			}
			if (this._clientCredentialType != HttpClientCredentialType.None)
			{
				if (httpBinding.Security == null || httpBinding.Security.Mode == HttpBindingSecurityMode.None)
				{
					httpBinding.Security = new HttpBindingSecurity
					{
						Mode = HttpBindingSecurityMode.TransportCredentialOnly
					};
				}
				httpBinding.Security.Transport.ClientCredentialType = this._clientCredentialType;
			}
			if (this.UserNamePasswordValidator != null || this.X509CertificateValidator != null)
			{
				return this.AddCredentialsToBindingParameters();
			}
			return null;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000063D0 File Offset: 0x000045D0
		private BindingParameterCollection AddCredentialsToBindingParameters()
		{
			return new BindingParameterCollection
			{
				this._credentials
			};
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000063F0 File Offset: 0x000045F0
		private static Uri CreateBaseAddress(string baseAddress)
		{
			if (baseAddress == null)
			{
				throw Error.ArgumentNull("baseAddress");
			}
			return new Uri(baseAddress, UriKind.RelativeOrAbsolute);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006408 File Offset: 0x00004608
		private static Uri ValidateBaseAddress(Uri baseAddress)
		{
			if (baseAddress == null)
			{
				throw Error.ArgumentNull("baseAddress");
			}
			if (!baseAddress.IsAbsoluteUri)
			{
				throw Error.ArgumentUriNotAbsolute("baseAddress", baseAddress);
			}
			if (!string.IsNullOrEmpty(baseAddress.Query) || !string.IsNullOrEmpty(baseAddress.Fragment))
			{
				throw Error.ArgumentUriHasQueryOrFragment("baseAddress", baseAddress);
			}
			if (!object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttp) && !object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttps))
			{
				throw Error.ArgumentUriNotHttpOrHttpsScheme("baseAddress", baseAddress);
			}
			return baseAddress;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006494 File Offset: 0x00004694
		internal static int MultiplyByProcessorCount(int value)
		{
			int result;
			try
			{
				result = Math.Max(Environment.ProcessorCount * value, value);
			}
			catch
			{
				result = value;
			}
			return result;
		}

		// Token: 0x0400004C RID: 76
		private const int DefaultMaxConcurrentRequests = 100;

		// Token: 0x0400004D RID: 77
		private const int DefaultMaxBufferSize = 65536;

		// Token: 0x0400004E RID: 78
		private const int DefaultReceivedMessageSize = 65536;

		// Token: 0x0400004F RID: 79
		private const int MinConcurrentRequests = 1;

		// Token: 0x04000050 RID: 80
		private const int MinBufferSize = 1;

		// Token: 0x04000051 RID: 81
		private const int MinReceivedMessageSize = 1;

		// Token: 0x04000052 RID: 82
		private static readonly TimeSpan DefaultReceiveTimeout = new TimeSpan(0, 10, 0);

		// Token: 0x04000053 RID: 83
		private static readonly TimeSpan DefaultSendTimeout = new TimeSpan(0, 1, 0);

		// Token: 0x04000054 RID: 84
		private Uri _baseAddress;

		// Token: 0x04000055 RID: 85
		private int _maxConcurrentRequests;

		// Token: 0x04000056 RID: 86
		private ServiceCredentials _credentials = new ServiceCredentials();

		// Token: 0x04000057 RID: 87
		private HttpClientCredentialType _clientCredentialType;

		// Token: 0x04000058 RID: 88
		private TransferMode _transferMode;

		// Token: 0x04000059 RID: 89
		private int _maxBufferSize = 65536;

		// Token: 0x0400005A RID: 90
		private bool _maxBufferSizeIsInitialized;

		// Token: 0x0400005B RID: 91
		private long _maxReceivedMessageSize = 65536L;

		// Token: 0x0400005C RID: 92
		private TimeSpan _receiveTimeout = HttpSelfHostConfiguration.DefaultReceiveTimeout;

		// Token: 0x0400005D RID: 93
		private TimeSpan _sendTimeout = HttpSelfHostConfiguration.DefaultSendTimeout;

		// Token: 0x0400005E RID: 94
		private HostNameComparisonMode _hostNameComparisonMode;
	}
}
