using System;
using System.Globalization;
using System.Text;
using Microsoft.Win32;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// A value from the Registry.
	/// </summary>
	// Token: 0x020000B8 RID: 184
	[LayoutRenderer("registry")]
	public class RegistryLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the registry value name.
		/// </summary>
		/// <docgen category="Registry Options" order="10" />
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0000C736 File Offset: 0x0000A936
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0000C73E File Offset: 0x0000A93E
		public string Value { get; set; }

		/// <summary>
		/// Gets or sets the value to be output when the specified registry key or value is not found.
		/// </summary>
		/// <docgen category="Registry Options" order="10" />
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0000C747 File Offset: 0x0000A947
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0000C74F File Offset: 0x0000A94F
		public string DefaultValue { get; set; }

		/// <summary>
		/// Gets or sets the registry key.
		/// </summary>
		/// <remarks>
		/// Must have one of the forms:
		/// <ul>
		/// <li>HKLM\Key\Full\Name</li>
		/// <li>HKEY_LOCAL_MACHINE\Key\Full\Name</li>
		/// <li>HKCU\Key\Full\Name</li>
		/// <li>HKEY_CURRENT_USER\Key\Full\Name</li>
		/// </ul>
		/// </remarks>
		/// <docgen category="Registry Options" order="10" />
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000C758 File Offset: 0x0000A958
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0000C760 File Offset: 0x0000A960
		[RequiredParameter]
		public string Key
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
				int num = this.key.IndexOfAny(new char[]
				{
					'\\',
					'/'
				});
				if (num >= 0)
				{
					string text = this.key.Substring(0, num);
					string a;
					if ((a = text.ToUpper(CultureInfo.InvariantCulture)) != null)
					{
						if (!(a == "HKEY_LOCAL_MACHINE") && !(a == "HKLM"))
						{
							if (!(a == "HKEY_CURRENT_USER") && !(a == "HKCU"))
							{
								goto IL_99;
							}
							this.rootKey = Registry.CurrentUser;
						}
						else
						{
							this.rootKey = Registry.LocalMachine;
						}
						this.subKey = this.key.Substring(num + 1).Replace('/', '\\');
						return;
					}
					IL_99:
					throw new ArgumentException("Key name is invalid. Root hive not recognized.");
				}
				throw new ArgumentException("Key name is invalid");
			}
		}

		/// <summary>
		/// Reads the specified registry key and value and appends it to
		/// the passed <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event. Ignored.</param>
		// Token: 0x0600044A RID: 1098 RVA: 0x0000C83C File Offset: 0x0000AA3C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string value;
			try
			{
				using (RegistryKey registryKey = this.rootKey.OpenSubKey(this.subKey))
				{
					value = Convert.ToString(registryKey.GetValue(this.Value, this.DefaultValue), CultureInfo.InvariantCulture);
				}
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				value = this.DefaultValue;
			}
			builder.Append(value);
		}

		// Token: 0x04000182 RID: 386
		private string key;

		// Token: 0x04000183 RID: 387
		private RegistryKey rootKey = Registry.LocalMachine;

		// Token: 0x04000184 RID: 388
		private string subKey;
	}
}
