using System;
using System.ComponentModel;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Thread identity information (name and authentication information).
	/// </summary>
	// Token: 0x020000A3 RID: 163
	[LayoutRenderer("identity")]
	public class IdentityLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.IdentityLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003C4 RID: 964 RVA: 0x0000B59B File Offset: 0x0000979B
		public IdentityLayoutRenderer()
		{
			this.Name = true;
			this.AuthType = true;
			this.IsAuthenticated = true;
			this.Separator = ":";
		}

		/// <summary>
		/// Gets or sets the separator to be used when concatenating 
		/// parts of identity information.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000B5C3 File Offset: 0x000097C3
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000B5CB File Offset: 0x000097CB
		[DefaultValue(":")]
		public string Separator { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to render Thread.CurrentPrincipal.Identity.Name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000B5D4 File Offset: 0x000097D4
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000B5DC File Offset: 0x000097DC
		[DefaultValue(true)]
		public bool Name { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to render Thread.CurrentPrincipal.Identity.AuthenticationType.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000B5E5 File Offset: 0x000097E5
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0000B5ED File Offset: 0x000097ED
		[DefaultValue(true)]
		public bool AuthType { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to render Thread.CurrentPrincipal.Identity.IsAuthenticated.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000B5F6 File Offset: 0x000097F6
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0000B5FE File Offset: 0x000097FE
		[DefaultValue(true)]
		public bool IsAuthenticated { get; set; }

		/// <summary>
		/// Renders the specified identity information and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003CD RID: 973 RVA: 0x0000B608 File Offset: 0x00009808
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal != null)
			{
				IIdentity identity = currentPrincipal.Identity;
				if (identity != null)
				{
					string value = string.Empty;
					if (this.IsAuthenticated)
					{
						builder.Append(value);
						value = this.Separator;
						if (identity.IsAuthenticated)
						{
							builder.Append("auth");
						}
						else
						{
							builder.Append("notauth");
						}
					}
					if (this.AuthType)
					{
						builder.Append(value);
						value = this.Separator;
						builder.Append(identity.AuthenticationType);
					}
					if (this.Name)
					{
						builder.Append(value);
						builder.Append(identity.Name);
					}
				}
			}
		}
	}
}
