using System;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.Channels
{
	/// <summary> Specifies the types of security available to a service endpoint configured to use an <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> binding. </summary>
	// Token: 0x02000020 RID: 32
	public sealed class HttpBindingSecurity
	{
		/// <summary> Creates a new instance of the <see cref="T:System.Web.Http.SelfHost.Channels.HttpBindingSecurity" /> class. </summary>
		// Token: 0x0600014C RID: 332 RVA: 0x00005F29 File Offset: 0x00004129
		public HttpBindingSecurity()
		{
			this._mode = HttpBindingSecurityMode.None;
			this._transportSecurity = new HttpTransportSecurity();
		}

		/// <summary> Gets or sets the mode of security that is used by an endpoint configured to use an <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> binding. </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00005F43 File Offset: 0x00004143
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00005F4B File Offset: 0x0000414B
		public HttpBindingSecurityMode Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				HttpBindingSecurityModeHelper.Validate(value, "value");
				this.IsModeSet = true;
				this._mode = value;
			}
		}

		/// <summary> Gets or sets an object that contains the transport-level security settings for the  <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" /> binding. </summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00005F66 File Offset: 0x00004166
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00005F6E File Offset: 0x0000416E
		public HttpTransportSecurity Transport
		{
			get
			{
				return this._transportSecurity;
			}
			set
			{
				this._transportSecurity = (value ?? new HttpTransportSecurity());
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00005F80 File Offset: 0x00004180
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00005F88 File Offset: 0x00004188
		internal bool IsModeSet { get; private set; }

		// Token: 0x04000043 RID: 67
		internal const HttpBindingSecurityMode DefaultMode = HttpBindingSecurityMode.None;

		// Token: 0x04000044 RID: 68
		private HttpBindingSecurityMode _mode;

		// Token: 0x04000045 RID: 69
		private HttpTransportSecurity _transportSecurity;
	}
}
