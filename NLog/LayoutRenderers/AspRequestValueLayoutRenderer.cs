using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// ASP Request variable.
	/// </summary>
	// Token: 0x02000094 RID: 148
	[LayoutRenderer("asp-request")]
	public class AspRequestValueLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the item name. The QueryString, Form, Cookies, or ServerVariables collection variables having the specified name are rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000A958 File Offset: 0x00008B58
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000A960 File Offset: 0x00008B60
		[DefaultParameter]
		public string Item { get; set; }

		/// <summary>
		/// Gets or sets the QueryString variable to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000A969 File Offset: 0x00008B69
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000A971 File Offset: 0x00008B71
		public string QueryString { get; set; }

		/// <summary>
		/// Gets or sets the form variable to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000A97A File Offset: 0x00008B7A
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000A982 File Offset: 0x00008B82
		public string Form { get; set; }

		/// <summary>
		/// Gets or sets the cookie to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000A98B File Offset: 0x00008B8B
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000A993 File Offset: 0x00008B93
		public string Cookie { get; set; }

		/// <summary>
		/// Gets or sets the ServerVariables item to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000A99C File Offset: 0x00008B9C
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		public string ServerVariable { get; set; }

		/// <summary>
		/// Renders the specified ASP Request variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000368 RID: 872 RVA: 0x0000A9B0 File Offset: 0x00008BB0
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			AspHelper.IRequest requestObject = AspHelper.GetRequestObject();
			if (requestObject != null)
			{
				if (this.QueryString != null)
				{
					builder.Append(AspRequestValueLayoutRenderer.GetItem(requestObject.GetQueryString(), this.QueryString));
				}
				else if (this.Form != null)
				{
					builder.Append(AspRequestValueLayoutRenderer.GetItem(requestObject.GetForm(), this.Form));
				}
				else if (this.Cookie != null)
				{
					object item = requestObject.GetCookies().GetItem(this.Cookie);
					builder.Append(Convert.ToString(AspHelper.GetComDefaultProperty(item), CultureInfo.InvariantCulture));
				}
				else if (this.ServerVariable != null)
				{
					builder.Append(AspRequestValueLayoutRenderer.GetItem(requestObject.GetServerVariables(), this.ServerVariable));
				}
				else if (this.Item != null)
				{
					AspHelper.IDispatch item2 = requestObject.GetItem(this.Item);
					AspHelper.IStringList stringList = item2 as AspHelper.IStringList;
					if (stringList != null)
					{
						if (stringList.GetCount() > 0)
						{
							builder.Append(stringList.GetItem(1));
						}
						Marshal.ReleaseComObject(stringList);
					}
				}
				Marshal.ReleaseComObject(requestObject);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000AAB4 File Offset: 0x00008CB4
		private static string GetItem(AspHelper.IRequestDictionary dict, string key)
		{
			object value = null;
			object item = dict.GetItem(key);
			AspHelper.IStringList stringList = item as AspHelper.IStringList;
			if (stringList != null)
			{
				if (stringList.GetCount() > 0)
				{
					value = stringList.GetItem(1);
				}
				Marshal.ReleaseComObject(stringList);
				return Convert.ToString(value, CultureInfo.InvariantCulture);
			}
			return item.GetType().ToString();
		}
	}
}
