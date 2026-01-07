using System;
using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.ServiceModel;

namespace System.Web.Http.SelfHost.Channels
{
	/// <summary> A binding used with endpoints for web services that use strongly-type HTTP request  and response messages. </summary>
	// Token: 0x0200001F RID: 31
	public class HttpBinding : Binding, IBindingRuntimePreferences
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> class.</summary>
		// Token: 0x06000136 RID: 310 RVA: 0x00005CD2 File Offset: 0x00003ED2
		public HttpBinding()
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> class with a specified security mode.</summary>
		/// <param name="securityMode">An <see cref="T:System.Web.Http.SelfHost.Channels.HttpBindingSecurityMode" /> value that specifies the type of security used to configure a service endpoint using the <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> binding.</param>
		// Token: 0x06000137 RID: 311 RVA: 0x00005CE0 File Offset: 0x00003EE0
		public HttpBinding(HttpBindingSecurityMode securityMode) : this()
		{
			this._security.Mode = securityMode;
		}

		/// <summary>Gets the version of SOAP that is used for messages that are processed by this binding. </summary>
		/// <returns>The value of the  <see cref="T:System.ServiceModel.EnvelopeVersion" /> that is used with this binding. The value is always <see cref="F:System.ServiceModel.EnvelopeVersion.None" />..</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00005CF4 File Offset: 0x00003EF4
		public EnvelopeVersion EnvelopeVersion
		{
			get
			{
				return EnvelopeVersion.None;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the hostname is used to reach the service when matching the URI.</summary>
		/// <returns>The <see cref="T:System.ServiceModel.HostnameComparisonMode" /> value. </returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00005CFB File Offset: 0x00003EFB
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00005D08 File Offset: 0x00003F08
		[DefaultValue(HostNameComparisonMode.StrongWildcard)]
		public HostNameComparisonMode HostNameComparisonMode
		{
			get
			{
				return this._httpTransportBindingElement.HostNameComparisonMode;
			}
			set
			{
				this._httpTransportBindingElement.HostNameComparisonMode = value;
				this._httpsTransportBindingElement.HostNameComparisonMode = value;
			}
		}

		/// <summary>Gets or sets the maximum amount of memory allocated for the buffer manager that manages the buffers required by endpoints that use this binding.</summary>
		/// <returns>The maximum size, in bytes, for the pool of buffers used by an endpoint configured with this binding.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00005D22 File Offset: 0x00003F22
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00005D2F File Offset: 0x00003F2F
		[DefaultValue(524288L)]
		public long MaxBufferPoolSize
		{
			get
			{
				return this._httpTransportBindingElement.MaxBufferPoolSize;
			}
			set
			{
				this._httpTransportBindingElement.MaxBufferPoolSize = value;
				this._httpsTransportBindingElement.MaxBufferPoolSize = value;
			}
		}

		/// <summary>Gets or sets the maximum amount of memory that is allocated for use by the manager of the message buffers that receive messages from the channel.</summary>
		/// <returns>The maximum buffer size.</returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00005D49 File Offset: 0x00003F49
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00005D56 File Offset: 0x00003F56
		[DefaultValue(65536)]
		public int MaxBufferSize
		{
			get
			{
				return this._httpTransportBindingElement.MaxBufferSize;
			}
			set
			{
				this._httpTransportBindingElement.MaxBufferSize = value;
				this._httpsTransportBindingElement.MaxBufferSize = value;
			}
		}

		/// <summary>Gets or sets the maximum size for a message that can be processed by the binding.</summary>
		/// <returns>The maximum size, in bytes, for a message that is processed by the binding.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00005D70 File Offset: 0x00003F70
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00005D7D File Offset: 0x00003F7D
		[DefaultValue(65536L)]
		public long MaxReceivedMessageSize
		{
			get
			{
				return this._httpTransportBindingElement.MaxReceivedMessageSize;
			}
			set
			{
				this._httpTransportBindingElement.MaxReceivedMessageSize = value;
				this._httpsTransportBindingElement.MaxReceivedMessageSize = value;
			}
		}

		/// <summary> Gets or sets the delegate which configures the <see cref="T:System.ServiceModel.Channels.HttpTransportBindingElement" /> that this binding creates. </summary>
		/// <returns>A delegate to configure the <see cref="T:System.ServiceModel.Channels.HttpTransportBindingElement" />.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00005D97 File Offset: 0x00003F97
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00005D9F File Offset: 0x00003F9F
		public Action<HttpTransportBindingElement> ConfigureTransportBindingElement
		{
			get
			{
				return this._configureTransportBindingElement;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._configureTransportBindingElement = value;
			}
		}

		/// <summary>Gets the URI transport scheme for the channels and listeners that are configured with this binding.</summary>
		/// <returns>The transport scheme.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00005DB1 File Offset: 0x00003FB1
		public override string Scheme
		{
			get
			{
				return this.GetTransport().Scheme;
			}
		}

		/// <summary>Gets or sets the security settings used with this binding.</summary>
		/// <returns>The security settings..</returns>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005DBE File Offset: 0x00003FBE
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00005DC6 File Offset: 0x00003FC6
		public HttpBindingSecurity Security
		{
			get
			{
				return this._security;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("value");
				}
				this._security = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether messages are sent buffered or streamed.</summary>
		/// <returns>The <see cref="T:System.ServiceModel.TransferMode" /> value that indicates whether messages are sent buffered or streamed.</returns>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005DDD File Offset: 0x00003FDD
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00005DEA File Offset: 0x00003FEA
		[DefaultValue(TransferMode.Buffered)]
		public TransferMode TransferMode
		{
			get
			{
				return this._httpTransportBindingElement.TransferMode;
			}
			set
			{
				this._httpTransportBindingElement.TransferMode = value;
				this._httpsTransportBindingElement.TransferMode = value;
			}
		}

		/// <summary>Gets a value that indicates whether incoming requests are handled synchronously or asynchronously.</summary>
		/// <returns>true if requests are handled synchronously; false if handled asynchronously.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00005E04 File Offset: 0x00004004
		bool IBindingRuntimePreferences.ReceiveSynchronously
		{
			get
			{
				return false;
			}
		}

		/// <summary>Creates a collection that contains the binding elements that are part of the current binding.</summary>
		/// <returns>A collection that contains the binding elements from the current binding object in the correct order.</returns>
		// Token: 0x06000149 RID: 329 RVA: 0x00005E08 File Offset: 0x00004008
		public override BindingElementCollection CreateBindingElements()
		{
			return new BindingElementCollection
			{
				this._httpMessageEncodingBindingElement,
				this.GetTransport()
			}.Clone();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00005E3C File Offset: 0x0000403C
		private TransportBindingElement GetTransport()
		{
			HttpTransportBindingElement httpTransportBindingElement;
			if (this._security.Mode == HttpBindingSecurityMode.Transport)
			{
				this._security.Transport.ConfigureTransportProtectionAndAuthentication(this._httpsTransportBindingElement);
				httpTransportBindingElement = this._httpsTransportBindingElement;
			}
			else if (this._security.Mode == HttpBindingSecurityMode.TransportCredentialOnly)
			{
				this._security.Transport.ConfigureTransportAuthentication(this._httpTransportBindingElement);
				httpTransportBindingElement = this._httpTransportBindingElement;
			}
			else
			{
				this._security.Transport.DisableTransportAuthentication(this._httpTransportBindingElement);
				httpTransportBindingElement = this._httpTransportBindingElement;
			}
			if (this._configureTransportBindingElement != null)
			{
				this._configureTransportBindingElement(httpTransportBindingElement);
			}
			return httpTransportBindingElement;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005ED8 File Offset: 0x000040D8
		private void Initialize()
		{
			this._security = new HttpBindingSecurity();
			this._httpTransportBindingElement = new HttpTransportBindingElement();
			this._httpTransportBindingElement.ManualAddressing = true;
			this._httpsTransportBindingElement = new HttpsTransportBindingElement();
			this._httpsTransportBindingElement.ManualAddressing = true;
			this._httpMessageEncodingBindingElement = new HttpMessageEncodingBindingElement();
		}

		// Token: 0x0400003C RID: 60
		internal const string CollectionElementName = "httpBinding";

		// Token: 0x0400003D RID: 61
		internal const TransferMode DefaultTransferMode = TransferMode.Buffered;

		// Token: 0x0400003E RID: 62
		private HttpsTransportBindingElement _httpsTransportBindingElement;

		// Token: 0x0400003F RID: 63
		private HttpTransportBindingElement _httpTransportBindingElement;

		// Token: 0x04000040 RID: 64
		private HttpBindingSecurity _security;

		// Token: 0x04000041 RID: 65
		private HttpMessageEncodingBindingElement _httpMessageEncodingBindingElement;

		// Token: 0x04000042 RID: 66
		private Action<HttpTransportBindingElement> _configureTransportBindingElement;
	}
}
